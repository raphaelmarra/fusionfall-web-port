#!/usr/bin/env python3
"""Auditoria D1 (docs/AUDITORIA.md, seção 4): variantes de shader nos bundles.

Uso:
  .venv/bin/python -I tools/auditoria/d1_variantes.py [pasta_bundles] [--data GLOB] [--json SAIDA.json] [--md SAIDA.md]

Lê cada objeto Shader de cada arquivo da pasta (padrão derived/webgl-mem/bundles)
e dos dados do player (padrão derived/webgl-ptr/Build/*.data), por UnityPy.
Para cada passe lista as palavras declaradas (m_SerializedKeywordStateMask) e os
conjuntos compilados (m_KeywordIndices de m_PlayerSubPrograms e m_SubPrograms).
Compara com as palavras que o jogo liga em execução e com o fonte .shader de client/Assets.
Sai com código 1 se houver FALTA. Só lê arquivos.
"""
import argparse, glob, json, os, re, sys
from collections import defaultdict

RAIZ = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
NEVOA = ("FOG_LINEAR", "FOG_EXP", "FOG_EXP2")
NEVOA_USADA = "FOG_EXP2"  # QualidadeOriginal.cs: RenderSettings.fogMode = ExponentialSquared; medido em tests/bench/2026-11-19-nevoa
LIGHTMAP = ("LIGHTMAP_ON", "DIRLIGHTMAP_COMBINED", "DYNAMICLIGHTMAP_ON", "LIGHTMAP_SHADOW_MIXING", "SHADOWS_SHADOWMASK")
IGNORAR = re.compile(r"^(STEREO_|UNITY_SINGLE_PASS_STEREO|INSTANCING_ON|PROCEDURAL_INSTANCING_ON)")


# ---------- fonte ----------
def le_fonte(pastas):
    fontes = {}
    for pasta in pastas:
        for cam in sorted(glob.glob(os.path.join(pasta, "**", "*.shader"), recursive=True)):
            txt = open(cam, encoding="utf-8", errors="replace").read()
            sem_coment = re.sub(r"//[^\n]*", "", re.sub(r"/\*.*?\*/", "", txt, flags=re.S))
            m = re.search(r'Shader\s+"([^"]+)"', sem_coment)
            if not m:
                continue
            kws = set()
            for linha in re.findall(r"#pragma\s+(?:multi_compile|shader_feature)(?:_local)?(?:_vertex|_fragment)?\s+([^\n]*)", sem_coment):
                kws |= {k for k in linha.split() if k and set(k) != {"_"}}
            # sintaxe do Unity 2.x: Keywords { "WATER_SIMPLE" } escolhe o subshader pela palavra
            for bloco in re.findall(r"\bKeywords\s*\{([^}]*)\}", sem_coment):
                kws |= set(re.findall(r'"([^"]+)"', bloco))
            n_pass = len(re.findall(r"\bPass\s*\{", sem_coment))
            n_prog = len(re.findall(r"\b(CGPROGRAM|HLSLPROGRAM|GLSLPROGRAM)\b", sem_coment))
            fontes.setdefault(m.group(1), []).append({
                "arquivo": os.path.relpath(cam, RAIZ),
                "multi_compile_fog": "multi_compile_fog" in sem_coment,
                "palavras": sorted(kws),
                "passes": n_pass,
                "programas": n_prog,
                "funcao_fixa": n_pass > n_prog,
                "fog_mode_off": bool(re.search(r"Fog\s*\{\s*Mode\s+Off", sem_coment, re.I)),
            })
    return fontes


def palavras_do_codigo(pasta):
    kws = set()
    for cam in glob.glob(os.path.join(pasta, "**", "*.cs"), recursive=True):
        if "/Editor/" in cam:
            continue
        txt = open(cam, encoding="utf-8", errors="replace").read()
        kws |= set(re.findall(r'(?:EnableKeyword|DisableKeyword)\(\s*"([^"]+)"', txt))
    return kws


# ---------- bundle ----------
def subprogramas(prog):
    for chave in ("m_PlayerSubPrograms", "m_SubPrograms"):
        lst = prog.get(chave) or []
        for item in lst:
            if isinstance(item, list):
                yield from item
            elif isinstance(item, dict):
                yield item


def le_shader(tt):
    pf = tt["m_ParsedForm"]
    nomes = pf.get("m_KeywordNames", [])
    nome_kw = lambda i: nomes[i] if isinstance(i, int) and 0 <= i < len(nomes) else f"#{i}"
    passes = []
    for si, ss in enumerate(pf.get("m_SubShaders", [])):
        for pi, p in enumerate(ss.get("m_Passes", [])):
            decl, conj, nsub = set(), set(), 0
            for chave in ("progVertex", "progFragment", "progGeometry", "progHull", "progDomain", "progRayTracing"):
                prog = p.get(chave) or {}
                decl |= {nome_kw(i) for i in prog.get("m_SerializedKeywordStateMask", []) or []}
                for sp in subprogramas(prog):
                    nsub += 1
                    idx = list(sp.get("m_KeywordIndices", [])) + list(sp.get("m_GlobalKeywordIndices", []) or []) + list(sp.get("m_LocalKeywordIndices", []) or [])
                    conj.add(tuple(sorted(k for k in map(nome_kw, idx) if not IGNORAR.match(k))))
            passes.append({
                "subshader": si, "passe": pi, "tipo": p.get("m_Type"), "nome": p.get("m_Name", ""),
                "declaradas": sorted(k for k in decl if not IGNORAR.match(k)),
                "compilados": sorted(conj), "subprogramas": nsub,
            })
    return {"nome": pf.get("m_Name", tt.get("m_Name", "")),
            "palavras": [k for k in nomes if not IGNORAR.match(k)],
            "passes": passes}


def le_arquivo(cam, rotulo):
    import UnityPy
    env = UnityPy.load(cam)
    achados = []
    for o in env.objects:
        if o.type.name != "Shader":
            continue
        s = le_shader(o.read_typetree())
        s["arquivo"] = rotulo
        achados.append(s)
    return achados


# ---------- regras ----------
CLASSE = {"F1": "FALTA", "F3": "FALTA", "F4": "FALTA", "K ": "FALTA", "K2": "FALTA", "W ": "FALTA", "P ": "FALTA", "K3": "SUSPEITA",
          "F2": "SUSPEITA", "F5": "SUSPEITA", "L ": "SUSPEITA"}
classe = lambda g: CLASSE[g[:2]]


def faltas(shader, fonte, ligadas_execucao, original=None, ligadas_codigo=frozenset()):
    """Devolve lista de (grupo, detalhe). fonte = client/Assets; original = fonte do 2.5."""
    out = []
    for p in shader["passes"]:
        rot = f"ss{p['subshader']}/p{p['passe']}"
        if p["tipo"] == 0 and p["subprogramas"] == 0:
            out.append(("P sem programa compilado", rot))
            continue
        decl = set(p["declaradas"])
        comp = {frozenset(c) for c in p["compilados"]}
        bases = {c - set(NEVOA) for c in comp}
        for k in NEVOA:
            if k not in decl:
                continue
            sem = sorted(sorted(b) for b in bases if (b | {k}) not in comp)
            if sem:
                grupo = "F1 FOG_EXP2 declarada sem variante (modo usado em execução)" if k == NEVOA_USADA else "F2 FOG_LINEAR/FOG_EXP declarada sem variante"
                out.append((grupo, f"{rot} {k} falta sobre {sem}"))
        for k in sorted((decl & ligadas_execucao) - set(NEVOA)):
            if not any(k in c for c in comp):
                grupo = "L lightmap declarada sem variante" if k in LIGHTMAP else "K palavra de execução declarada sem variante"
                out.append((grupo, f"{rot} {k}"))
    declara_nevoa = any(set(p["declaradas"]) & set(NEVOA) for p in shader["passes"])
    todas_decl = set(k for p in shader["passes"] for k in p["declaradas"])
    o = original[0] if original else None
    if o:
        # palavras de variante do 2.5 (blocos Keywords dos programas compilados): FALTA só se o código as liga
        for k in sorted(set(o["palavras"]) - todas_decl - set(NEVOA)):
            g = "K2 palavra do fonte ausente no bundle" if k in ligadas_codigo else "K3 palavra de variante do 2.5 sem equivalente no bundle"
            out.append((g, f"{k} ({o['arquivo']})"))
    if fonte:
        f = fonte[0]
        # o original 2.5 manda: se ele desliga a névoa, a tradução não precisa dela
        if not declara_nevoa and not f["fog_mode_off"] and not (o and o["fog_mode_off"]):
            if f["multi_compile_fog"]:
                out.append(("F3 fonte com multi_compile_fog, bundle sem FOG_*", f["arquivo"]))
            elif f["funcao_fixa"]:
                out.append(("F4 fonte de função fixa (gera névoa), bundle sem FOG_*", f["arquivo"]))
            elif f["programas"]:
                out.append(("F5 fonte com programa sem multi_compile_fog (no 2.5 a névoa era automática)", f["arquivo"]))
        ja = {d.split(" ")[0] for g, d in out if g.startswith(("K2", "K3"))}
        for k in sorted(set(f["palavras"]) - todas_decl - set(NEVOA) - ja):
            out.append(("K2 palavra do fonte ausente no bundle", f"{k} ({f['arquivo']})"))
    return out


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("pasta", nargs="?", default=os.path.join(RAIZ, "derived/webgl-mem/bundles"))
    ap.add_argument("--data", default=os.path.join(RAIZ, "derived/webgl-ptr/Build/*.data"))
    ap.add_argument("--fonte", default=os.path.join(RAIZ, "client/Assets"))
    ap.add_argument("--original", nargs="*", default=[os.path.join(RAIZ, "derived/shaders/originais"),
                                                        os.path.join(RAIZ, "derived/shaders/internos25")])
    ap.add_argument("--json")
    ap.add_argument("--md")
    a = ap.parse_args()

    fontes = le_fonte([a.fonte])
    originais = le_fonte(a.original)
    codigo = palavras_do_codigo(a.fonte)
    fonte_kws = {k for lst in fontes.values() for f in lst for k in f["palavras"]}
    ligadas = set(NEVOA) | set(LIGHTMAP) | fonte_kws | codigo

    arquivos = sorted(c for c in glob.glob(os.path.join(a.pasta, "**", "*"), recursive=True) if os.path.isfile(c) and not c.endswith(".manifest"))
    dados = sorted(glob.glob(a.data)) if a.data else []
    cobertura = {"pasta": os.path.relpath(a.pasta, RAIZ), "arquivos": len(arquivos), "lidos": 0, "com_shader": 0, "erros": [],
                 "dados_player": []}
    shaders = []
    for cam in arquivos:
        try:
            ach = le_arquivo(cam, os.path.relpath(cam, a.pasta))
            cobertura["lidos"] += 1
            if ach:
                cobertura["com_shader"] += 1
            for s in ach:
                s["origem"] = "bundle"
            shaders += ach
        except Exception as e:
            cobertura["erros"].append(f"{os.path.relpath(cam, a.pasta)}: {type(e).__name__}: {e}")
    for cam in dados:
        rot = "player:" + os.path.basename(cam)
        try:
            ach = le_arquivo(cam, rot)
            for s in ach:
                s["origem"] = "player"
            shaders += ach
            cobertura["dados_player"].append({"arquivo": os.path.relpath(cam, RAIZ), "lido": True, "shaders": len(ach)})
        except Exception as e:
            cobertura["dados_player"].append({"arquivo": os.path.relpath(cam, RAIZ), "lido": False, "erro": f"{type(e).__name__}: {e}"})

    grupos = defaultdict(lambda: defaultdict(list))  # grupo -> nome -> [(arquivo, detalhe)]
    for s in shaders:
        s["faltas"] = faltas(s, fontes.get(s["nome"]), ligadas, originais.get(s["nome"]), codigo)
        for g, d in s["faltas"]:
            grupos[g][s["nome"]].append((s["arquivo"], d))

    # duplicados entre bundles (só origem bundle)
    por_nome = defaultdict(list)
    for s in shaders:
        if s["origem"] == "bundle":
            por_nome[s["nome"]].append(s)
    assin = lambda s: json.dumps([(p["declaradas"], p["compilados"]) for p in s["passes"]])
    dup = {n: {"copias": len(v), "versoes": len({assin(s) for s in v})} for n, v in por_nome.items() if len(v) > 1}
    sem_fonte = sorted({s["nome"] for s in shaders if s["nome"] not in fontes})
    nomes_lidos = {s["nome"] for s in shaders}
    fonte_fora = sorted(n for n in fontes if n not in nomes_lidos)
    assin_decl = lambda s: json.dumps([p["declaradas"] for p in s["passes"]])
    pl = defaultdict(set)
    for s in shaders:
        if s["origem"] == "player":
            pl[s["nome"]].add(assin_decl(s))
    nomes_diferentes = sorted({s["nome"] for s in shaders if s["origem"] == "bundle" and s["nome"] in pl and assin_decl(s) not in pl[s["nome"]]})
    um_player = [s for s in shaders if s["origem"] == "player" and s["arquivo"] == min(x["arquivo"] for x in shaders if x["origem"] == "player")]
    cont = defaultdict(int)
    for s in um_player:
        cont[s["nome"]] += 1
    nomes_repetidos_no_player = sorted(n for n, c in cont.items() if c > 1)
    decl_lightmap = sorted({s["nome"] for s in shaders if set(s["palavras"]) & set(LIGHTMAP)})
    codigo_sem_decl = sorted(k for k in codigo if not any(k in s["palavras"] for s in shaders))
    codigo_sem_fonte = sorted(k for k in codigo if k not in fonte_kws)
    for k in codigo_sem_decl:
        grupos["W palavra ligada pelo código (EnableKeyword) sem shader lido que a declare"][k].append(("(global)", "nenhum shader lido declara"))

    def por_origem(orig):
        ss = [s for s in shaders if s["origem"] == orig]
        dec = {s["nome"] for s in ss for p in s["passes"] if NEVOA_USADA in p["declaradas"]}
        ok = {s["nome"] for s in ss for p in s["passes"] if any(NEVOA_USADA in c for c in p["compilados"])}
        g = defaultdict(set)
        for s in ss:
            for gg, _ in s["faltas"]:
                g[gg].add(s["nome"])
        return {"objetos": len(ss), "nomes": len({s["nome"] for s in ss}),
                "nomes_que_declaram_FOG_EXP2": len(dec), "nomes_com_variante_FOG_EXP2": len(ok),
                "objetos_com_FALTA": sum(1 for s in ss if any(classe(g) == "FALTA" for g, _ in s["faltas"])),
                "nomes_com_FALTA": len({s["nome"] for s in ss if any(classe(g) == "FALTA" for g, _ in s["faltas"])}),
                "objetos_com_SUSPEITA": sum(1 for s in ss if any(classe(g) == "SUSPEITA" for g, _ in s["faltas"])),
                "nomes_com_SUSPEITA": len({s["nome"] for s in ss if any(classe(g) == "SUSPEITA" for g, _ in s["faltas"])}),
                "nomes_por_grupo": {k: len(v) for k, v in sorted(g.items())}}

    resumo = {
        "cobertura": cobertura,
        "objetos_shader": len(shaders),
        "objetos_bundle": sum(1 for s in shaders if s["origem"] == "bundle"),
        "objetos_player": sum(1 for s in shaders if s["origem"] == "player"),
        "nomes_unicos": len(nomes_lidos),
        "nomes_unicos_bundle": len(por_nome),
        "objetos_com_FALTA": sum(1 for s in shaders if any(classe(g) == "FALTA" for g, _ in s["faltas"])),
        "nomes_com_FALTA": len({s["nome"] for s in shaders if any(classe(g) == "FALTA" for g, _ in s["faltas"])}),
        "objetos_com_SUSPEITA": sum(1 for s in shaders if any(classe(g) == "SUSPEITA" for g, _ in s["faltas"])),
        "nomes_com_SUSPEITA": len({s["nome"] for s in shaders if any(classe(g) == "SUSPEITA" for g, _ in s["faltas"])}),
        "nomes_com_conteudo_diferente_bundle_vs_player": nomes_diferentes,
        "nomes_com_dois_objetos_no_mesmo_player": nomes_repetidos_no_player,
        "por_origem": {"bundle": por_origem("bundle"), "player": por_origem("player")},
        "grupos": {g: {"classe": classe(g), "nomes": len(v), "objetos": sum(len({y[0] for y in x}) for x in v.values())} for g, v in sorted(grupos.items())},
        "duplicados": {"nomes": len(dup), "copias_extras": sum(d["copias"] - 1 for d in dup.values()),
                       "nomes_com_versoes_diferentes": sorted(n for n, d in dup.items() if d["versoes"] > 1)},
        "palavras_ligadas_consideradas": sorted(ligadas),
        "palavras_do_codigo": sorted(codigo),
        "palavras_do_codigo_sem_shader_que_declare": codigo_sem_decl,
        "palavras_do_codigo_sem_pragma_no_fonte": codigo_sem_fonte,
        "shaders_que_declaram_lightmap": decl_lightmap,
        "lidos_sem_fonte_em_client": sem_fonte,
        "fonte_nao_encontrado_nos_lidos": fonte_fora,
    }
    if a.json:
        json.dump({"resumo": resumo, "shaders": shaders,
                   "grupos": {g: v for g, v in grupos.items()}}, open(a.json, "w"), indent=1, ensure_ascii=False, default=list)
    if a.md:
        with open(a.md, "w") as f:
            f.write(f"# D1 — {resumo['cobertura']['pasta']}\n\n")
            f.write("```json\n" + json.dumps({k: v for k, v in resumo.items() if k not in ("lidos_sem_fonte_em_client", "fonte_nao_encontrado_nos_lidos", "palavras_ligadas_consideradas")}, indent=1, ensure_ascii=False) + "\n```\n\n")
            for g, v in sorted(grupos.items()):
                f.write(f"## {classe(g)} {g} — {len(v)} nomes, {sum(len({y[0] for y in x}) for x in v.values())} objetos\n\n")
                for n in sorted(v):
                    arqs = sorted({x[0] for x in v[n]})
                    det = sorted({x[1] for x in v[n]})
                    f.write(f"- `{n}` em {len(arqs)} arquivo(s) ({', '.join(arqs[:3])}{'…' if len(arqs) > 3 else ''}): {'; '.join(det[:4])}{' …' if len(det) > 4 else ''}\n")
                f.write("\n")
            f.write("## Lidos sem fonte em client/Assets\n\n" + "\n".join(f"- `{n}`" for n in sem_fonte) + "\n\n")
            f.write("## Fonte em client/Assets sem objeto lido\n\n" + "\n".join(f"- `{n}`" for n in fonte_fora) + "\n")
    print(json.dumps({k: resumo[k] for k in ("objetos_shader", "objetos_bundle", "objetos_player", "nomes_unicos", "objetos_com_FALTA", "nomes_com_FALTA", "objetos_com_SUSPEITA", "nomes_com_SUSPEITA", "nomes_com_conteudo_diferente_bundle_vs_player", "por_origem", "grupos", "duplicados")}, indent=1, ensure_ascii=False))
    print("cobertura:", {k: (v if k != "erros" else len(v)) for k, v in cobertura.items()})
    return 1 if any(classe(g) == "FALTA" for g in grupos) else 0


if __name__ == "__main__":
    sys.exit(main())
