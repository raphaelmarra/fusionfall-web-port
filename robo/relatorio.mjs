// Funções puras do robô: agrupamento do console, contagem do log do servidor, FPS, PNG e
// comparação com um relatório-base. Rodam sobre os dados brutos gravados (bruto.json.gz),
// então o agrupamento pode mudar sem nova rodada no navegador.
import { inflateSync } from "node:zlib";

// ---------- console ----------

// Linhas da pilha que só repetem o caminho do log (Unity, framework, invólucro da página).
const PILHA_INUTIL = /UnityEngine\.(Debug|Logger|DebugLogHandler|StackTraceUtility)\b|UnityEngine\.Debug:|_JS_Log|printErr|^\s*\(Filename:|^\s*$/;
// Quadros da pilha nativa (wasm e framework.js) que são só o motor: log, chamada indireta, corrotina.
const QUADRO_DO_MOTOR = /^(PlatformStacktrace|Stacktrace::|DebugStringToFile|DebugLogHandler|Logger_|Debug_Log|dynCall_|invoke_|RuntimeInvoker|il2cpp::|SetupCoroutine|https?:|\$)/;
// Quadros do CDP ("função@arquivo:linha") que são o motor ou o invólucro da página.
const QUADRO_CDP_INUTIL = /\.(wasm|framework\.js|loader\.js):|autologin\.js:|^\$/;

export function primeiraLinha(texto) {
  for (const l of String(texto).split("\n")) { const t = l.trim(); if (t) return t.slice(0, 300); }
  return "";
}

// Uma linha da pilha → { util, texto }. Pilha nativa: "at Nome (url)"; gerenciada: "at Classe.Metodo () [0x0] in <...>:0"
// ou "Classe:Metodo(args)".
function quadro(l) {
  const t = l.trim();
  const m = t.match(/^at (.+?) \((?:https?:|wasm|blob:)[^)]*\)$/) || t.match(/^at (https?:\S+)$/);
  if (m) return QUADRO_DO_MOTOR.test(m[1]) ? { util: false } : { util: true, texto: m[1].replace(/_m[0-9A-F]{40}$/, "") };
  if (PILHA_INUTIL.test(l)) return { util: false };
  return { util: true, texto: t.replace(/\s*\[0x[0-9a-f]+\] in <[0-9a-f]+>:\d+\s*$/i, "") };
}

export function linhaUtilDaPilha(texto, quadros = []) {
  const linhas = String(texto).split("\n");
  let achouPrimeira = false;
  for (const l of linhas) {
    if (!achouPrimeira) { if (l.trim()) achouPrimeira = true; continue; }
    const q = quadro(l);
    if (q.util) return q.texto.slice(0, 200);
  }
  for (const q of quadros) if (!QUADRO_CDP_INUTIL.test(q)) return q.slice(0, 200);
  return "";
}

export function normaliza(s) {
  return String(s).replace(/0x[0-9a-f]+/gi, "0x#").replace(/\d+/g, "#");
}

export function classe(ev) {
  if (ev.fonte === "excecao" || ev.fonte === "dialogo" || ev.fonte === "queda") return "erro";
  if (ev.tipo === "error" || ev.tipo === "assert") return "erro";
  if (ev.tipo === "warning") return "aviso";
  if (ev.tipo === "verbose") return "detalhe";
  return "log";
}

// Eventos do bruto: forma compacta [t, fonte, tipo, iTexto, iPilha] com os textos distintos em
// `textos` (uma rodada pode ter centenas de milhares de mensagens repetidas), ou objetos
// {fonte, tipo, texto, pilha, t} (rodada 1).
export function* expandeEventos(eventos, textos = []) {
  for (const e of eventos) {
    if (!Array.isArray(e)) { yield e; continue; }
    const [t, fonte, tipo, i, p] = e;
    yield { t, fonte, tipo, texto: textos[i], pilha: p >= 0 ? textos[p].split("\n") : [], iTexto: i, iPilha: p };
  }
}

export function agrupaConsole(eventos, t0, textos) {
  const grupos = { erro: new Map(), aviso: new Map(), log: new Map(), detalhe: new Map() };
  const memo = new Map();
  for (const ev of expandeEventos(eventos, textos)) {
    const c = classe(ev);
    const mk = ev.iTexto !== undefined ? ev.iTexto + "|" + ev.iPilha : null;
    let par = mk && memo.get(mk);
    if (!par) { par = [primeiraLinha(ev.texto), linhaUtilDaPilha(ev.texto, ev.pilha)]; if (mk) memo.set(mk, par); }
    const [mensagem, pilha] = par;
    const chave = mensagem + " | " + pilha;
    const g = grupos[c].get(chave);
    if (g) { g.n++; g.ultimo_s = seg(ev.t, t0); }
    else grupos[c].set(chave, { mensagem, pilha, chaveNorm: normaliza(chave), n: 1, primeiro_s: seg(ev.t, t0), ultimo_s: seg(ev.t, t0), fonte: ev.fonte });
  }
  const lista = (m) => [...m.values()].sort((a, b) => b.n - a.n || a.primeiro_s - b.primeiro_s);
  return { erros: lista(grupos.erro), avisos: lista(grupos.aviso), logs: lista(grupos.log), detalhes: lista(grupos.detalhe) };
}

const seg = (t, t0) => Math.round((t - t0) / 100) / 10;

// ---------- servidor ----------

export function analisaServidor(linhas) {
  const pacotes = { P_CL2LS: {}, P_CL2FE: {}, outros: {} };
  const eventos = {};
  let entradas = 0, playersFinal = null, loginFalhas = 0;
  for (const l of linhas) {
    const m = l.match(/received (P_[A-Z0-9_]+)/);
    if (m) {
      const fam = m[1].startsWith("P_CL2LS_") ? "P_CL2LS" : m[1].startsWith("P_CL2FE_") ? "P_CL2FE" : "outros";
      pacotes[fam][m[1]] = (pacotes[fam][m[1]] || 0) + 1;
      continue;
    }
    if (/^\s/.test(l) || /^P_[A-Z0-9_]+:\s*$/.test(l) || !l.trim()) continue;   // corpo de pacote impresso
    if (/has joined!/.test(l)) entradas++;
    if (/Login fail/.test(l)) loginFalhas++;
    const p = l.match(/^(\d+) players$/); if (p) playersFinal = +p[1];
    eventos[l.trim()] = (eventos[l.trim()] || 0) + 1;
  }
  const total = (o) => Object.values(o).reduce((a, b) => a + b, 0);
  return {
    pacotes, totais: { P_CL2LS: total(pacotes.P_CL2LS), P_CL2FE: total(pacotes.P_CL2FE), outros: total(pacotes.outros) },
    eventos, entradas, playersFinal, loginFalhas, pedidosDeLogin: pacotes.P_CL2LS.P_CL2LS_REQ_LOGIN || 0,
  };
}

// Suspeita de outro cliente com a mesma conta: mais de uma entrada, uma recusa de login, ou mais
// pedidos de login que os enviados pela página. É só aviso: o próprio jogo repete o login depois
// que o servidor derruba a sessão (rodada 4), então o log sozinho não separa os dois casos.
export function contaminacao(servidor, loginsDaPagina) {
  const motivos = [];
  if (servidor.entradas > 1) motivos.push(`${servidor.entradas} entradas no shard`);
  if (servidor.loginFalhas > 0) motivos.push(`${servidor.loginFalhas} "Login fail"`);
  if (servidor.pedidosDeLogin > loginsDaPagina) motivos.push(`${servidor.pedidosDeLogin} REQ_LOGIN no servidor e ${loginsDaPagina} logins enviados pela página`);
  return { suspeita: motivos.length > 0, motivos, loginsDaPagina };
}

// ---------- quadros ----------

// quadros: [[t_ms_desde_timeOrigin, dt_ms], ...]; janela em ms de época.
export function mede(quadros, timeOrigin, ini, fim) {
  const q = quadros.filter(([t]) => timeOrigin + t >= ini && timeOrigin + t <= fim);
  if (!q.length) return { quadros: 0 };
  const dts = q.map(([, d]) => d).sort((a, b) => a - b);
  const med = dts[Math.floor(dts.length / 2)];
  const dur = q.reduce((a, [, d]) => a + d, 0);
  const travadas = q.filter(([, d]) => d > 100);
  return {
    quadros: q.length, duracao_s: Math.round(dur / 100) / 10,
    fps_medio: Math.round((q.length / (dur / 1000)) * 10) / 10,
    fps_mediano: Math.round((1000 / med) * 10) / 10,
    quadro_p95_ms: dts[Math.floor(dts.length * 0.95)], quadro_max_ms: dts[dts.length - 1],
    travadas: travadas.length, tempo_travado_s: Math.round(travadas.reduce((a, [, d]) => a + d, 0) / 100) / 10,
  };
}

export function maioresTravadas(quadros, timeOrigin, t0, n = 10) {
  return quadros.filter(([, d]) => d > 100).sort((a, b) => b[1] - a[1]).slice(0, n)
    .map(([t, d]) => ({ aos_s: seg(timeOrigin + t, t0), duracao_ms: d }));
}

// ---------- PNG (8 bits, sem entrelaçamento: o formato do captureScreenshot) ----------

export function lePng(buf) {
  if (buf.readUInt32BE(0) !== 0x89504e47) throw new Error("não é PNG");
  let p = 8, w, h, tipoCor, idat = [];
  while (p < buf.length) {
    const len = buf.readUInt32BE(p), tipo = buf.toString("ascii", p + 4, p + 8), d = buf.subarray(p + 8, p + 8 + len);
    if (tipo === "IHDR") { w = d.readUInt32BE(0); h = d.readUInt32BE(4); if (d[8] !== 8 || d[12] !== 0) throw new Error("PNG fora do formato"); tipoCor = d[9]; }
    else if (tipo === "IDAT") idat.push(d);
    else if (tipo === "IEND") break;
    p += 12 + len;
  }
  const bpp = { 2: 3, 6: 4 }[tipoCor]; if (!bpp) throw new Error("tipo de cor " + tipoCor);
  const raw = inflateSync(Buffer.concat(idat)), linha = w * bpp, px = Buffer.alloc(linha * h);
  for (let y = 0; y < h; y++) {
    const f = raw[y * (linha + 1)], src = raw.subarray(y * (linha + 1) + 1, (y + 1) * (linha + 1)), o = y * linha;
    for (let x = 0; x < linha; x++) {
      const a = x >= bpp ? px[o + x - bpp] : 0, b = y ? px[o - linha + x] : 0, c = x >= bpp && y ? px[o - linha + x - bpp] : 0;
      let v = src[x];
      if (f === 1) v += a; else if (f === 2) v += b; else if (f === 3) v += (a + b) >> 1;
      else if (f === 4) { const pp = a + b - c, pa = Math.abs(pp - a), pb = Math.abs(pp - b), pc = Math.abs(pp - c); v += pa <= pb && pa <= pc ? a : pb <= pc ? b : c; }
      px[o + x] = v & 255;
    }
  }
  return { w, h, bpp, px };
}

// Estatística só no retângulo pedido (o canvas visível), cortado pela imagem.
export function estatisticaRegiao(img, r) {
  const x0 = Math.max(0, Math.floor(r.x)), y0 = Math.max(0, Math.floor(r.y));
  const x1 = Math.min(img.w, Math.ceil(r.x + r.w)), y1 = Math.min(img.h, Math.ceil(r.y + r.h));
  let n = 0, claros = 0, soma = 0; const cores = new Set();
  for (let y = y0; y < y1; y++) for (let x = x0; x < x1; x++) {
    const i = (y * img.w + x) * img.bpp, R = img.px[i], G = img.px[i + 1], B = img.px[i + 2];
    const lum = 0.2126 * R + 0.7152 * G + 0.0722 * B;
    n++; soma += lum; if (lum > 16) claros++;
    if (cores.size < 100000) cores.add((R << 16) | (G << 8) | B);
  }
  const fracaoClara = n ? claros / n : 0;
  return {
    regiao: { x: x0, y: y0, w: x1 - x0, h: y1 - y0 }, pixels: n,
    fracao_clara: Math.round(fracaoClara * 1000) / 1000, luminancia_media: n ? Math.round(soma / n) : 0,
    cores_distintas: cores.size, nao_preta: fracaoClara > 0.05 && cores.size > 50,
  };
}

// ---------- comparação com a base ----------

export function compara(atual, base) {
  const chaves = (lista) => new Set(lista.map((g) => g.chaveNorm));
  const be = chaves(base.console.erros), ba = chaves(base.console.avisos);
  const ae = chaves(atual.console.erros);
  return {
    base: base.meta?.saida ?? "?",
    erros_novos: atual.console.erros.filter((g) => !be.has(g.chaveNorm)),
    avisos_novos: atual.console.avisos.filter((g) => !ba.has(g.chaveNorm)),
    erros_que_sumiram: base.console.erros.filter((g) => !ae.has(g.chaveNorm)).map((g) => ({ mensagem: g.mensagem, pilha: g.pilha, n_base: g.n })),
  };
}

// ---------- relatório ----------

export function montaRelatorio(bruto, base) {
  const { meta, eventos, servidorLinhas, quadros, capturas } = bruto;
  const t0 = meta.t_navegacao;
  const console_ = agrupaConsole(eventos, t0, bruto.textos);
  const servidor = analisaServidor(servidorLinhas);
  let loginsDaPagina = 0;
  for (const ev of expandeEventos(eventos, bruto.textos)) if (String(ev.texto).includes("[pagina] login automático enviado")) loginsDaPagina++;
  servidor.contaminacao = contaminacao(servidor, loginsDaPagina);
  const tEvento = meta.t_evento ?? null;
  const janelaIni = meta.t_responde ?? tEvento ?? meta.t_fim - meta.depois_s * 1000;
  const referencia = meta.t_responde ? "depois que a página ficou estável após o evento (30 quadros seguidos abaixo de 100 ms)" : tEvento ? "depois do evento (a página não ficou estável)" : "últimos segundos (evento não alcançado)";
  const fps = {
    janela: { de_s: seg(janelaIni, t0), ate_s: seg(meta.t_fim, t0), referencia },
    travada_apos_evento_s: meta.t_responde && tEvento ? seg(meta.t_responde, tEvento) : null,
    na_janela: mede(quadros, meta.time_origin, janelaIni, meta.t_fim),
    rodada_inteira: mede(quadros, meta.time_origin, t0, meta.t_fim),
    maiores_travadas: maioresTravadas(quadros, meta.time_origin, t0),
  };
  const capturaOk = capturas.some((c) => c.arquivo && c.estatistica?.nao_preta);
  const rel = {
    meta: { ...meta, duracao_s: seg(meta.t_fim, t0), evento_aos_s: tEvento ? seg(tEvento, t0) : null },
    p3: { evento_alcancado: !!tEvento, captura_nao_preta: capturaOk, erros_novos: null, passou: null, aviso_conta: null },
    console: { totais: { erros: sum(console_.erros), avisos: sum(console_.avisos), logs: sum(console_.logs), detalhes: sum(console_.detalhes) }, ...console_ },
    ffLog: resumeFfLog(bruto.ffLog),
    servidor, fps, capturas,
  };
  rel.p3.aviso_conta = servidor.contaminacao.suspeita ? servidor.contaminacao.motivos : null;
  if (base) {
    rel.comparacao = compara(rel, base);
    rel.p3.erros_novos = rel.comparacao.erros_novos.length;
    rel.p3.passou = rel.p3.evento_alcancado && rel.p3.captura_nao_preta && rel.p3.erros_novos === 0;
  }
  return rel;
}

const sum = (l) => l.reduce((a, g) => a + g.n, 0);

// window.ffLog da página: contagem própria, independente do CDP (conferência cruzada).
function resumeFfLog(lista) {
  if (!Array.isArray(lista) || !lista.length) return null;
  const r = {};
  for (const v of lista) { const x = (r[v.tipo] ??= { chaves: 0, n: 0 }); x.chaves++; x.n += v.n; }
  return r;
}

export function resumoTexto(r, maxGrupos = 40) {
  const L = [];
  const m = r.meta;
  L.push(`Robô L01 — ${m.url}`);
  L.push(`Início ${new Date(m.t_navegacao).toISOString()}  duração ${m.duracao_s} s  GPU ${m.gpu} (${m.webgl_renderer})  janela ${m.janela?.join("x")}`);
  L.push(`Espera: ${m.ate}  →  ${m.evento_aos_s !== null ? "alcançado aos " + m.evento_aos_s + " s" : "NÃO alcançado (tempo-limite " + m.tempo_s + " s)"}${m.motivo_fim ? "  fim: " + m.motivo_fim : ""}`);
  L.push(`P3: evento=${r.p3.evento_alcancado} captura_nao_preta=${r.p3.captura_nao_preta} erros_novos=${r.p3.erros_novos ?? "sem base"} passou=${r.p3.passou ?? "sem base"}${r.servidor.contaminacao.suspeita ? "\nAVISO: suspeita de outro cliente ou nova tentativa de login do jogo: " + r.servidor.contaminacao.motivos.join("; ") : ""}`);
  L.push("");
  const f = r.fps;
  const linhaFps = (x) => x.quadros ? `${x.quadros} quadros em ${x.duracao_s} s, FPS mediano ${x.fps_mediano}, médio ${x.fps_medio}, p95 ${x.quadro_p95_ms} ms, máx ${x.quadro_max_ms} ms, travadas (>100 ms) ${x.travadas} somando ${x.tempo_travado_s} s` : "sem quadros";
  if (f.travada_apos_evento_s !== null && f.travada_apos_evento_s !== undefined) L.push(`A página levou ${f.travada_apos_evento_s} s para ficar estável depois do evento.`);
  L.push(`FPS na janela ${f.janela.de_s}–${f.janela.ate_s} s (${f.janela.referencia}): ${linhaFps(f.na_janela)}`);
  L.push(`FPS na rodada inteira: ${linhaFps(f.rodada_inteira)}`);
  L.push(`Maiores travadas: ${f.maiores_travadas.map((t) => `${t.duracao_ms} ms aos ${t.aos_s} s`).join("; ") || "nenhuma"}`);
  L.push("");
  if (!r.meta.servidor_log) L.push("Servidor: sem --log-servidor nesta rodada");
  else L.push(`Servidor (linhas novas: ${r.meta.servidor_linhas_novas}): P_CL2LS ${r.servidor.totais.P_CL2LS}, P_CL2FE ${r.servidor.totais.P_CL2FE}, entradas ${r.servidor.entradas}, pedidos de login ${r.servidor.pedidosDeLogin} (página enviou ${r.servidor.contaminacao.loginsDaPagina}), recusas de login ${r.servidor.loginFalhas}`);
  for (const fam of ["P_CL2LS", "P_CL2FE", "outros"]) for (const [k, v] of Object.entries(r.servidor.pacotes[fam]).sort((a, b) => b[1] - a[1])) L.push(`  ${String(v).padStart(6)}  ${k}`);
  L.push("  eventos:");
  for (const [k, v] of Object.entries(r.servidor.eventos).sort((a, b) => b[1] - a[1]).slice(0, 25)) L.push(`  ${String(v).padStart(6)}  ${k}`);
  L.push("");
  L.push(`Capturas:`);
  for (const c of r.capturas) L.push(`  ${c.momento} pedida aos ${c.aos_s} s${c.pronta_s !== undefined ? ", pronta aos " + c.pronta_s + " s" : ""}: ${c.arquivo ?? "FALHOU (" + c.erro + ")"}${c.estatistica ? `  canvas visível ${c.estatistica.regiao.w}x${c.estatistica.regiao.h}, claros ${c.estatistica.fracao_clara}, cores ${c.estatistica.cores_distintas}, não preta=${c.estatistica.nao_preta}` : ""}`);
  L.push("");
  const t = r.console.totais;
  L.push(`Console: ${t.erros} erros em ${r.console.erros.length} grupos, ${t.avisos} avisos em ${r.console.avisos.length} grupos, ${t.logs} logs em ${r.console.logs.length} grupos`);
  if (r.ffLog) L.push(`window.ffLog (contagem da página): ${Object.entries(r.ffLog).map(([k, v]) => `${k} ${v.n} em ${v.chaves} chaves`).join(", ")}`);
  const bloco = (titulo, lista) => {
    L.push(`${titulo} (${lista.length} grupos${lista.length > maxGrupos ? ", mostrando " + maxGrupos : ""}):`);
    for (const g of lista.slice(0, maxGrupos)) L.push(`  ${String(g.n).padStart(6)}  [${g.primeiro_s} s] ${g.mensagem}${g.pilha ? "\n          ↳ " + g.pilha : ""}`);
  };
  bloco("ERROS", r.console.erros);
  bloco("AVISOS", r.console.avisos);
  if (r.comparacao) {
    L.push("");
    L.push(`Comparação com a base ${r.comparacao.base}: ${r.comparacao.erros_novos.length} erros novos, ${r.comparacao.avisos_novos.length} avisos novos, ${r.comparacao.erros_que_sumiram.length} erros que sumiram`);
    for (const g of r.comparacao.erros_novos) L.push(`  NOVO ${g.n}x  ${g.mensagem}${g.pilha ? " ↳ " + g.pilha : ""}`);
    for (const g of r.comparacao.erros_que_sumiram) L.push(`  SUMIU ${g.n_base}x  ${g.mensagem}${g.pilha ? " ↳ " + g.pilha : ""}`);
  }
  return L.join("\n") + "\n";
}
