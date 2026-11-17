// Spike do conversor de partículas (tests/bench/2026-11-17-spike-particulas/cenario.md).
//   Unity -batchmode -projectPath client -executeMethod SpikeParticulas.Roda -quit
// FF_AMOSTRA (padrão 3): quantos efeitos com partículas do Effects.resourceFile entram.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using OpenFusion.Unity25;
using UnityEditor;
using UnityEngine;
using Dict = System.Collections.Generic.Dictionary<string, object>;

public static class SpikeParticulas
{
    static string Raiz => Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));
    static readonly StringBuilder rel = new StringBuilder();
    static void R(string s) { rel.AppendLine(s); Debug.Log("[spike-particulas] " + s); }

    public static void Roda()
    {
        int codigo = 0;
        try { Faz(); }
        catch (Exception e) { R("FALHOU: " + e); codigo = 1; }
        string pasta = Path.Combine(Raiz, "tests/bench/2026-11-17-spike-particulas");
        Directory.CreateDirectory(pasta);
        File.WriteAllText(Path.Combine(pasta, "resultado-unity.txt"), rel.ToString());
        EditorApplication.Exit(codigo);
    }

    static void Faz()
    {
        int amostra = int.TryParse(Environment.GetEnvironmentVariable("FF_AMOSTRA"), out int a) ? a : 3;
        string tsv = Path.Combine(Raiz, "derived/beta-20100104/indice-bundles.tsv");
        string interno = File.ReadAllLines(tsv).Select(l => l.Split('\t')).First(p => p.Length == 2 && p[1] == "Effects.resourceFile")[0];
        S5.Mundo.LimpaCaches();
        var loja = new S5.Loja(tsv);
        var mundo = new S5.Mundo(loja) { LigarScripts = true };
        var sf = loja.Arquivo(interno);
        var ab = loja.Objetos(sf).First(o => o.ClassId == 142);
        int feitos = 0, ok = 0, falhas = 0, simulados = 0, vivos = 0;
        // Os 675 emissores são raízes próprias (PS[n]), fora do índice do bundle: os efeitos ES[n] apontam
        // para eles por campos de script. A amostra parte direto dos objetos do emissor (classe 15).
        foreach (ObjectInfo emissor in loja.Objetos(sf).Where(o => o.ClassId == 15))
        {
            if (feitos >= amostra) break;
            object pptr = loja.Le(sf, emissor)["m_GameObject"];
            var (tsf, to) = loja.Resolve(sf, pptr);
            string caminho = to == null ? "?" : (string)loja.Le(tsf, to)["m_Name"];
            if (to == null || to.ClassId != 1) continue;
            var (emis, anims) = Originais(loja, tsf, to);
            if (emis.Count == 0) continue;
            feitos++;
            var go = mundo.ObjetoDoConteiner(sf, pptr, typeof(GameObject)) as GameObject;
            mundo.ResolvePendentes();
            while (go.transform.parent != null && go.transform.parent.name != "Prefabs (originais desativados)") go = go.transform.parent.gameObject;
            go.transform.SetParent(null, false);
            foreach (Transform t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.SetActive(true);
            var sistemas = go.GetComponentsInChildren<ParticleSystem>(true);
            var erros = new List<string>();
            if (sistemas.Length != emis.Count) erros.Add($"sistemas {sistemas.Length} contra {emis.Count} emissores no original");
            for (int i = 0; i < Math.Min(sistemas.Length, emis.Count); i++)
            {
                var ps = sistemas[i]; var e = emis[i];
                float F(string k) => Convert.ToSingle(e[k]);
                var m = ps.main;
                if (Math.Abs(m.startLifetime.constantMin - F("minEnergy")) > 1e-4 || Math.Abs(m.startLifetime.constantMax - F("maxEnergy")) > 1e-4)
                    erros.Add($"[{i}] vida {m.startLifetime.constantMin}-{m.startLifetime.constantMax} contra {F("minEnergy")}-{F("maxEnergy")}");
                bool disparo = Convert.ToBoolean(e["m_OneShot"]);
                if (!disparo && (Math.Abs(ps.emission.rateOverTime.constantMin - F("minEmission")) > 1e-4 || Math.Abs(ps.emission.rateOverTime.constantMax - F("maxEmission")) > 1e-4))
                    erros.Add($"[{i}] taxa {ps.emission.rateOverTime.constantMin}-{ps.emission.rateOverTime.constantMax} contra {F("minEmission")}-{F("maxEmission")}");
                var elip = e["m_Ellipsoid"] as Dict;
                var esc = new Vector3(Convert.ToSingle(elip["x"]), Convert.ToSingle(elip["y"]), Convert.ToSingle(elip["z"]));
                if (esc != Vector3.zero && (ps.shape.scale - esc).magnitude > 1e-4) erros.Add($"[{i}] forma {ps.shape.scale} contra {esc}");
                if (i < anims.Count && Convert.ToBoolean(anims[i]["Does Animate Color?"]))
                {
                    var g = ps.colorOverLifetime.color.gradient;
                    if (!ps.colorOverLifetime.enabled || g == null || g.colorKeys.Length != 5) erros.Add($"[{i}] gradiente ausente ou sem 5 cores");
                }
                // simulação: sistema com emissão ligada e sem disparo único precisa ter partículas vivas
                if (ps.emission.enabled && !disparo && F("maxEmission") > 0)
                {
                    simulados++;
                    ps.Simulate(1f, false, true);
                    if (ps.particleCount > 0) vivos++; else erros.Add($"[{i}] sem partículas após 1 s");
                }
                // Emit manual pela API antiga
                var shell = ps.GetComponent<ParticleEmitter>();
                if (shell == null) erros.Add($"[{i}] sem componente ParticleEmitter de compatibilidade");
                else
                {
                    int antes = ps.particleCount;
                    shell.Emit(ps.transform.position, Vector3.up, 0.5f, 2f, Color.red);
                    ps.Simulate(0.001f, false, false);   // fora do modo de jogo, a contagem só atualiza com um passo
                    if (ps.particleCount < antes + 1) erros.Add($"[{i}] Emit manual: {antes} → {ps.particleCount}");
                }
            }
            if (erros.Count == 0) ok++; else falhas++;
            R($"{caminho}: {emis.Count} emissores, {sistemas.Length} sistemas" + (erros.Count == 0 ? " — ok" : " — " + string.Join("; ", erros)));
            UnityEngine.Object.DestroyImmediate(go);
        }
        R($"RESUMO: {feitos} efeitos, {ok} ok, {falhas} com divergência; sistemas simulados {simulados}, com partículas vivas {vivos}");
        R("contadores: " + string.Join(", ", mundo.Contadores.Where(k => k.Key.StartsWith("partícula")).Select(k => $"{k.Key}={k.Value}")));
    }

    // Emissores (15) e animadores (12) da hierarquia original, na ordem de profundidade do conversor.
    static (List<Dict>, List<Dict>) Originais(S5.Loja loja, SerializedFile sf, ObjectInfo go)
    {
        var emis = new List<Dict>(); var anims = new List<Dict>();
        void Visita(SerializedFile gsf, ObjectInfo g)
        {
            Dict gd = loja.Le(gsf, g);
            ObjectInfo tr = null; SerializedFile trsf = gsf;
            foreach (object c in (object[])gd["m_Component"])
            {
                var p = (Dict)c; int cl = Convert.ToInt32(p["first"]);
                var (csf, co) = loja.Resolve(gsf, p["second"]);
                if (co == null) continue;
                if (cl == 15) emis.Add(loja.Le(csf, co));
                if (cl == 12) anims.Add(loja.Le(csf, co));
                if (cl == 4) { tr = co; trsf = csf; }
            }
            if (tr == null) return;
            foreach (object filho in (object[])loja.Le(trsf, tr)["m_Children"])
            {
                var (fsf, f) = loja.Resolve(trsf, filho);
                if (f == null) continue;
                var (gfsf, gf) = loja.Resolve(fsf, loja.Le(fsf, f)["m_GameObject"]);
                if (gf != null) Visita(gfsf, gf);
            }
        }
        Visita(sf, go);
        return (emis, anims);
    }
}
