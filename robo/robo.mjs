#!/usr/bin/env node
// Robô de navegador do portão P3 (pacote L01): Chrome do sistema em headless, protocolo DevTools
// pelo WebSocket nativo do Node 24, sem npm. Abre o build, espera um evento, lê o log do
// servidor OpenFusion, mede FPS e travadas, tira capturas e grava relatorio.json e resumo.txt.
//   node robo/robo.mjs --saida <pasta> --log-servidor <arquivo> [--ajuda para o resto]
import { readFileSync, writeFileSync, mkdirSync, existsSync, readdirSync, openSync, readSync, fstatSync, closeSync, unlinkSync } from "node:fs";
import { gzipSync, gunzipSync } from "node:zlib";
import { homedir, tmpdir } from "node:os";
import { join, resolve, basename } from "node:path";
import { abreChrome, abreAba, fechaChrome } from "./cdp.mjs";
import { montaRelatorio, resumoTexto, compara, lePng, estatisticaRegiao } from "./relatorio.mjs";

const AJUDA = `Uso:
  node robo/robo.mjs --saida <pasta> [opções]          rodada no navegador
  node robo/robo.mjs --comparar <rel.json> --base <base.json>   só compara dois relatórios
  node robo/robo.mjs --reagrupar <pasta> [--base <base.json>]   refaz o relatório do bruto.json.gz

Opções da rodada:
  --url <url>              página (padrão http://127.0.0.1:23305/?auto=1); também aceita a URL solta
  --saida <pasta>          onde gravar relatorio.json, resumo.txt, bruto.json.gz e as capturas
  --log-servidor <arq>     log de texto do OpenFusion; o robô lê só as linhas novas da rodada
  --ate <cond>             servidor:<texto> | console:<texto> | nada
                           (padrão servidor:P_CL2FE_REQ_PC_LOADING_COMPLETE)
  --tempo <s>              tempo-limite da rodada (padrão 240)
  --depois <s>             segundos medidos depois do evento: janela do FPS (padrão 20)
  --capturas <lista>       momentos: evento, fim e segundos desde a navegação (padrão evento,fim)
  --base <rel.json>        relatório-base: o relatório diz quais erros são novos
  --gpu <modo>             padrao | metal | swiftshader (padrão padrao: ANGLE Metal no Mac)
  --janela <LxA>           tamanho da janela (padrão 1020x638, o do jogo original)
  --rascunho <pasta>       pasta do perfil temporário do Chrome (padrão: pasta de rascunho da sessão ou o tmp do sistema)
  --forcar                 roda mesmo com jogador no servidor (derruba a sessão da mesma conta)
  --acoes <arq.json>       depois que a página fica estável no mundo, executa uma lista de ações e mede:
                           [{"espera":2},{"tecla":"w","ms":1500},{"aperta":"Enter"},{"texto":"/help"},
                            {"clique":[510,319]},{"move":{"de":[x,y],"para":[x,y],"botao":"right"}},{"roda":[x,y],"dy":120,"vezes":5},{"captura":"nome"},{"avalia":"<expressão JS>"}]; o fim da rodada é o fim das ações + --depois
                           "avalia" grava o valor da expressão no log e em relatorio.json → meta.acoes;
                           window.__roboAudio guarda cada AudioContext criado pela página (ex.: {"avalia":"window.__roboAudio.map(c=>c.state)"})
  --credencial <arq.env>   entra com outra conta (FF_LOGIN e FF_SENHA do arquivo): o robô responde ao pedido
                           de autologin.json pelo DevTools, sem mudar a pasta do build; a senha é apagada do que
                           for gravado; usa trava própria e não recusa a rodada por jogador de outra conta
  --fila <pasta>           sessão interativa: depois das --acoes (ou do evento), executa cada <pasta>/*.json novo
                           (lista de ações, em ordem de nome), grava <nome>.feito com o resultado; {"fim":true} encerra
  --perfil                 grava o perfil de CPU da página (perfil.cpuprofile.gz e perfil-topo.txt):
                           tempo próprio por função, para achar a causa de uma travada
Saída: código 0 quando a rodada termina; 3 quando o robô recusa (jogador no servidor ou outra rodada); 1 em falha do robô.
O veredito do P3 fica em relatorio.json → p3.`;

const RASCUNHO_PADRAO = "/private/tmp/claude-501/-Users-rm-Projects-fusionfall/8ec70699-31c5-4ea6-9638-dd214f02ab1f/scratchpad";

function leArgs(argv) {
  const a = { url: "http://127.0.0.1:23305/?auto=1", ate: "servidor:P_CL2FE_REQ_PC_LOADING_COMPLETE", tempo: 240, depois: 20, capturas: "evento,fim", gpu: "padrao", janela: "1020x638" };
  for (let i = 0; i < argv.length; i++) {
    const k = argv[i];
    if (k === "--ajuda" || k === "-h" || k === "--help") a.ajuda = true;
    else if (k === "--forcar") a.forcar = true;
    else if (k.startsWith("--")) a[k.slice(2).replace(/-(\w)/g, (_, c) => c.toUpperCase())] = argv[++i];
    else if (/^https?:/.test(k)) a.url = k;
  }
  a.tempo = +a.tempo; a.depois = +a.depois;
  return a;
}

const args = leArgs(process.argv.slice(2));
if (args.ajuda) { console.log(AJUDA); process.exit(0); }

// ---------- modos sem navegador ----------
if (args.comparar) {
  const atual = JSON.parse(readFileSync(args.comparar, "utf8"));
  if (!args.base) { console.log("--comparar precisa de --base"); process.exit(1); }
  const base = JSON.parse(readFileSync(args.base, "utf8"));
  const c = compara(atual, base);
  console.log(`${c.erros_novos.length} erros novos, ${c.avisos_novos.length} avisos novos, ${c.erros_que_sumiram.length} erros que sumiram`);
  for (const g of c.erros_novos) console.log(`  NOVO ${g.n}x  ${g.mensagem}${g.pilha ? " ↳ " + g.pilha : ""}`);
  for (const g of c.erros_que_sumiram) console.log(`  SUMIU ${g.n_base}x  ${g.mensagem}${g.pilha ? " ↳ " + g.pilha : ""}`);
  process.exit(0);
}
if (args.reagrupar) {
  const bruto = JSON.parse(gunzipSync(readFileSync(join(args.reagrupar, "bruto.json.gz"))).toString());
  const base = args.base ? JSON.parse(readFileSync(args.base, "utf8")) : null;
  gravaRelatorio(args.reagrupar, bruto, base);
  process.exit(0);
}

if (!args.saida) { console.log("falta --saida <pasta>\n\n" + AJUDA); process.exit(1); }
if (args.ate.startsWith("servidor:") && !args.logServidor) { console.log("--ate servidor:... precisa de --log-servidor <arquivo>"); process.exit(1); }

// Tempo próprio por função (amostras × intervalo) e as 60 maiores, com o tempo inclusivo da cadeia.
function topoDoPerfil(p) {
  const porId = new Map(p.nodes.map((n) => [n.id, n]));
  const pai = new Map();
  for (const n of p.nodes) for (const f of n.children || []) pai.set(f, n.id);
  const proprio = new Map(), inclusivo = new Map();
  const nome = (n) => (n.callFrame.functionName || "(anônima)") + (n.callFrame.url ? " @" + n.callFrame.url.split("/").pop() : "");
  for (let i = 0; i < p.samples.length; i++) {
    const dt = (p.timeDeltas[i + 1] ?? p.timeDeltas[i] ?? 0) / 1000;
    let id = p.samples[i];
    const n0 = porId.get(id); proprio.set(nome(n0), (proprio.get(nome(n0)) || 0) + dt);
    const vistos = new Set();
    while (id !== undefined) { const n = porId.get(id); const k = nome(n); if (!vistos.has(k)) { vistos.add(k); inclusivo.set(k, (inclusivo.get(k) || 0) + dt); } id = pai.get(id); }
  }
  const total = [...proprio.values()].reduce((a, b) => a + b, 0);
  const linhas = [`perfil: ${p.samples.length} amostras, ${(total / 1000).toFixed(1)} s`, "", "TEMPO PRÓPRIO (ms, função):"];
  for (const [k, v] of [...proprio].sort((a, b) => b[1] - a[1]).slice(0, 60)) linhas.push(`${v.toFixed(0).padStart(9)}  ${k}`);
  linhas.push("", "TEMPO INCLUSIVO (ms, função):");
  for (const [k, v] of [...inclusivo].sort((a, b) => b[1] - a[1]).slice(0, 80)) linhas.push(`${v.toFixed(0).padStart(9)}  ${k}`);
  return linhas.join("\n") + "\n";
}

function gravaRelatorio(saida, bruto, base) {
  const rel = montaRelatorio(bruto, base);
  writeFileSync(join(saida, "relatorio.json"), JSON.stringify(rel, null, 1));
  const txt = resumoTexto(rel);
  writeFileSync(join(saida, "resumo.txt"), txt);
  console.log(txt);
  return rel;
}

// ---------- senha de teste: só para apagar do que for gravado; nunca é impressa ----------
let senha = null;
try {
  const env = readFileSync(join(homedir(), ".credentials/fusionfall-teste.env"), "utf8");
  const m = env.match(/^FF_SENHA=(.+)$/m); if (m && m[1].trim().length >= 4) senha = m[1].trim();
} catch {}
let credencial = null;
if (args.credencial) {
  const env = readFileSync(resolve(args.credencial), "utf8");
  const l = env.match(/^FF_LOGIN=(.+)$/m), sn = env.match(/^FF_SENHA=(.+)$/m);
  if (!l || !sn) { console.log("--credencial: o arquivo precisa de FF_LOGIN e FF_SENHA"); process.exit(1); }
  credencial = { login: l[1].trim(), senha: sn[1].trim() };
}
const segredos = [senha, credencial?.senha].filter((x) => x && x.length >= 4);
const limpa = (s) => segredos.reduce((t, x) => t.split(x).join("[senha]"), String(s));

// ---------- log do servidor: só linhas completas e novas ----------
class LeitorDeLog {
  constructor(arq) {
    this.arq = arq; this.fd = openSync(arq, "r"); this.offset = fstatSync(this.fd).size; this.inicio = this.offset; this.resto = ""; this.linhas = []; this.truncado = false;
  }
  le() {
    const tam = fstatSync(this.fd).size;
    if (tam < this.offset) { this.truncado = true; this.offset = 0; }
    if (tam === this.offset) return [];
    const buf = Buffer.alloc(tam - this.offset);
    readSync(this.fd, buf, 0, buf.length, this.offset);
    this.offset = tam;
    const partes = (this.resto + buf.toString("utf8")).split("\n");
    this.resto = partes.pop();
    const novas = partes.map(limpa);
    this.linhas.push(...novas);
    return novas;
  }
  fecha() { closeSync(this.fd); }
}

function jogadoresNoServidor(arq) {
  const linhas = readFileSync(arq, "utf8").split("\n");
  for (let i = linhas.length - 1; i >= 0; i--) { const m = linhas[i].match(/^(\d+) players$/); if (m) return +m[1]; }
  return 0;
}

// ---------- trava: uma rodada por vez (a conta de teste é uma só) ----------
const rascunho = resolve(args.rascunho || (existsSync(RASCUNHO_PADRAO) ? RASCUNHO_PADRAO : tmpdir()));
const trava = join(rascunho, credencial ? "robo-l01-" + basename(args.credencial).replace(/\W/g, "_") + ".trava" : "robo-l01.trava");
if (existsSync(trava)) {
  const pid = +readFileSync(trava, "utf8");
  let vivo = false; try { process.kill(pid, 0); vivo = true; } catch {}
  if (vivo) { console.log(`outra rodada do robô em andamento (pid ${pid}); rode uma por vez`); process.exit(3); }
}
if (args.logServidor && !args.forcar && !credencial) {
  const n = jogadoresNoServidor(args.logServidor);
  if (n > 0) { console.log(`o log do servidor diz "${n} players": há uma sessão aberta e o login automático a derrubaria. Use --forcar para rodar assim mesmo.`); process.exit(3); }
}
writeFileSync(trava, String(process.pid));

// ---------- rodada ----------
const saida = resolve(args.saida);
mkdirSync(saida, { recursive: true });
const [largura, altura] = args.janela.split("x").map(Number);
const momentos = args.capturas.split(",").map((s) => s.trim()).filter(Boolean);
const segundosCaptura = momentos.filter((m) => /^\d+(\.\d+)?$/.test(m)).map(Number).sort((a, b) => a - b);
// Eventos compactos [t, fonte, tipo, iTexto, iPilha]; cada texto distinto fica uma vez em `textos`.
// Uma rodada já teve 230 mil mensagens em 240 s; como objetos soltos, o JSON passou do limite do V8.
const eventos = [], capturas = [], textos = [], indice = new Map();
const LIMITE_TEXTOS = 40e6;   // caracteres guardados; acima disso, só a primeira linha de cada texto novo
let caracteres = 0, nErros = 0;
function interna(s) {
  let i = indice.get(s);
  if (i !== undefined) return i;
  const guardado = caracteres > LIMITE_TEXTOS ? s.split("\n")[0].slice(0, 300) + " [resto omitido: limite do bruto]" : s;
  i = textos.push(guardado) - 1; caracteres += guardado.length; indice.set(s, i);
  return i;
}
const meta = {
  url: args.url, ate: args.ate, tempo_s: args.tempo, depois_s: args.depois, gpu: args.gpu, saida: basename(saida),
  servidor_log: args.logServidor ?? null, robo_pid: process.pid,
};
let chrome = null, sid = null, leitor = null, parar = null, tEvento = null, nCaptura = 0;
const dorme = (ms) => new Promise((ok) => setTimeout(ok, ms));
const agora = () => Date.now();

process.on("SIGINT", () => { if (parar) process.exit(130); parar = "sinal SIGINT"; });
process.on("SIGTERM", () => { if (parar) process.exit(143); parar = "sinal SIGTERM"; });

function noCdp(m) {
  if (m.sessionId && m.sessionId !== sid) return;
  const p = m.params || {};
  const quadrosJs = (st) => (st?.callFrames || []).slice(0, 6).map((f) => `${f.functionName || "(anônima)"}@${basename(f.url || "?")}:${f.lineNumber}`);
  let ev = null;
  if (m.method === "Runtime.consoleAPICalled") {
    const texto = (p.args || []).map((a) => a.value ?? a.unserializableValue ?? a.description ?? `[${a.type}]`).join(" ");
    ev = { fonte: "console", tipo: p.type, texto, pilha: quadrosJs(p.stackTrace), t: p.timestamp || agora() };
  } else if (m.method === "Log.entryAdded") {
    const e = p.entry;
    ev = { fonte: "log:" + e.source, tipo: e.level, texto: e.text + (e.url ? ` (${e.url})` : ""), pilha: quadrosJs(e.stackTrace), t: e.timestamp || agora() };
  } else if (m.method === "Runtime.exceptionThrown") {
    const d = p.exceptionDetails;
    ev = { fonte: "excecao", tipo: "error", texto: d.exception?.description || d.text, pilha: quadrosJs(d.stackTrace), t: p.timestamp || agora() };
  } else if (m.method === "Page.javascriptDialogOpening") {
    ev = { fonte: "dialogo", tipo: "error", texto: `diálogo ${p.type}: ${p.message}`, pilha: [], t: agora() };
    chrome.cdp.envia("Page.handleJavaScriptDialog", { accept: true }, sid).catch(() => {});
  } else if (m.method === "Inspector.targetCrashed" || m.method === "Target.targetCrashed") {
    ev = { fonte: "queda", tipo: "error", texto: "a aba caiu (" + m.method + ")", pilha: [], t: agora() };
    parar = "aba caiu";
  }
  if (!ev) return;
  ev.texto = limpa(String(ev.texto ?? "")).slice(0, 4000);
  eventos.push([ev.t, ev.fonte, ev.tipo, interna(ev.texto), ev.pilha.length ? interna(ev.pilha.join("\n")) : -1]);
  if (ev.tipo === "error" || ev.fonte === "excecao") nErros++;
  if (!tEvento && args.ate.startsWith("console:") && ev.texto.includes(args.ate.slice(8))) tEvento = agora();
}

async function avalia(expr, limite = 10000) {
  const r = await chrome.cdp.envia("Runtime.evaluate", { expression: expr, returnByValue: true, awaitPromise: true }, sid, limite);
  if (r.exceptionDetails) throw new Error(r.exceptionDetails.text);
  return r.result.value;
}

async function captura(momento) {
  const s = () => Math.round((agora() - meta.t_navegacao) / 100) / 10;
  const reg = { momento, aos_s: s() };   // aos_s: pedido; pronta_s: quando a imagem saiu
  // Durante uma travada a captura só sai quando a página volta. O limite é o tempo que resta da
  // rodada (mínimo 30 s), para a captura não se perder numa travada longa.
  const limite = Math.max(30000, args.tempo * 1000 - (agora() - meta.t_navegacao));
  try {
    const geo = await avalia(`(() => { const c = document.querySelector("#unity-canvas") || document.querySelector("canvas"); const r = c && c.getBoundingClientRect(); return { canvas: r ? { x: r.x, y: r.y, w: r.width, h: r.height } : null, iw: innerWidth, ih: innerHeight, dpr: devicePixelRatio }; })()`, limite).catch((e) => ({ erro: e.message }));
    const { data } = await chrome.cdp.envia("Page.captureScreenshot", { format: "png" }, sid, limite);
    reg.pronta_s = s();
    const buf = Buffer.from(data, "base64");
    const nome = `captura-${String(++nCaptura).padStart(2, "0")}-${momento}.png`;
    writeFileSync(join(saida, nome), buf);
    reg.arquivo = nome;
    const img = lePng(buf);
    const esc = geo?.iw ? img.w / geo.iw : 1;   // devicePixelRatio efetivo da imagem
    const r = geo?.canvas ? { x: geo.canvas.x * esc, y: geo.canvas.y * esc, w: geo.canvas.w * esc, h: geo.canvas.h * esc } : { x: 0, y: 0, w: img.w, h: img.h };
    reg.imagem = [img.w, img.h]; reg.canvas_css = geo?.canvas ?? null; reg.geometria_erro = geo?.erro;
    reg.estatistica = estatisticaRegiao(img, r);
  } catch (e) { reg.erro = e.message; }
  capturas.push(reg);
  console.log(`[${String(reg.pronta_s ?? s()).padStart(6)} s] captura ${momento} (pedida aos ${reg.aos_s} s): ${reg.arquivo ?? "falhou: " + reg.erro}${reg.estatistica ? ` (não preta=${reg.estatistica.nao_preta}, cores ${reg.estatistica.cores_distintas})` : ""}`);
}

// ---------- ações no jogo (teclado, texto, clique) pelo DevTools ----------
const CODIGOS = { Enter: [13, "Enter"], Escape: [27, "Escape"], Tab: [9, "Tab"], Backspace: [8, "Backspace"], " ": [32, "Space"],
  ArrowUp: [38, "ArrowUp"], ArrowDown: [40, "ArrowDown"], ArrowLeft: [37, "ArrowLeft"], ArrowRight: [39, "ArrowRight"] };
function tecla(k) {
  if (k === "Enter") return { key: "Enter", code: "Enter", windowsVirtualKeyCode: 13, text: "\r" };   // o IMGUI do Unity só envia o chat com o caractere \r
  if (CODIGOS[k]) return { key: k, code: CODIGOS[k][1], windowsVirtualKeyCode: CODIGOS[k][0] };
  const u = k.toUpperCase();
  return { key: k, code: /^[A-Z]$/.test(u) ? "Key" + u : /^[0-9]$/.test(k) ? "Digit" + k : k, windowsVirtualKeyCode: u.charCodeAt(0), text: k.length === 1 ? k : undefined };
}
async function executaAcoes(lista) {
  const reg = [];
  for (let a of lista) {
    const t0 = agora();
    if (a.espera) await dorme(a.espera * 1000);
    else if (a.tecla) {
      const k = tecla(a.tecla);
      await chrome.cdp.envia("Input.dispatchKeyEvent", { type: "keyDown", ...k }, sid);
      await dorme(a.ms ?? 100);
      await chrome.cdp.envia("Input.dispatchKeyEvent", { type: "keyUp", ...k, text: undefined }, sid);
    } else if (a.aperta) {
      const k = tecla(a.aperta);
      await chrome.cdp.envia("Input.dispatchKeyEvent", { type: "keyDown", ...k }, sid);
      await chrome.cdp.envia("Input.dispatchKeyEvent", { type: "keyUp", ...k, text: undefined }, sid);
    } else if (a.texto) {
      for (const ch of a.texto) {
        const k = tecla(ch);
        await chrome.cdp.envia("Input.dispatchKeyEvent", { type: "keyDown", ...k, text: ch }, sid);
        await chrome.cdp.envia("Input.dispatchKeyEvent", { type: "keyUp", ...k, text: undefined }, sid);
        await dorme(30);
      }
    } else if (a.clique) {
      const [x, y] = a.clique;
      for (const type of ["mouseMoved", "mousePressed", "mouseReleased"])
        await chrome.cdp.envia("Input.dispatchMouseEvent", { type, x, y, button: "left", clickCount: 1 }, sid);
    } else if (a.move) {
      // {"move":{"de":[x,y],"para":[x,y],"passos":20,"ms":15,"botao":"none|left|right"}}: mouse em passos (eixo Mouse X/Y)
      const { de, para, passos = 20, ms = 15, botao = "none" } = a.move;
      const ev = (type, x, y) => chrome.cdp.envia("Input.dispatchMouseEvent", { type, x, y, button: botao, buttons: botao === "left" ? 1 : botao === "right" ? 2 : 0, clickCount: botao === "none" ? 0 : 1 }, sid);
      await ev("mouseMoved", de[0], de[1]);
      if (botao !== "none") await ev("mousePressed", de[0], de[1]);
      for (let i = 1; i <= passos; i++) { await ev("mouseMoved", Math.round(de[0] + (para[0] - de[0]) * i / passos), Math.round(de[1] + (para[1] - de[1]) * i / passos)); await dorme(ms); }
      if (botao !== "none") await ev("mouseReleased", para[0], para[1]);
    } else if (a.roda) {
      // {"roda":[x,y],"dy":-120,"vezes":5,"ms":50}: roda do mouse (eixo Mouse ScrollWheel); dy < 0 = para cima
      const [x, y] = a.roda, { dy = -120, vezes = 1, ms = 50 } = a;
      await chrome.cdp.envia("Input.dispatchMouseEvent", { type: "mouseMoved", x, y }, sid);
      for (let i = 0; i < vezes; i++) { await chrome.cdp.envia("Input.dispatchMouseEvent", { type: "mouseWheel", x, y, deltaX: 0, deltaY: dy }, sid); await dorme(ms); }
    } else if (a.captura) await captura(a.captura);
    else if (a.avalia) a = { ...a, valor: await avalia(a.avalia).catch((e) => "erro: " + e.message) };
    reg.push({ ...a, aos_s: +((t0 - meta.t_navegacao) / 1000).toFixed(1) });
    console.log(`[${((agora() - meta.t_navegacao) / 1000).toFixed(1).padStart(6)} s] ação ${JSON.stringify(a)}`);
  }
  return reg;
}

// Sessão interativa: cada <pasta>/*.json novo é uma lista de ações; o resultado vai para <nome>.feito.
async function sessaoInterativa(pasta) {
  mkdirSync(pasta, { recursive: true });
  const feitos = new Set();
  meta.fila = [];
  console.log(`[robô] sessão interativa: esperando ações em ${pasta}`);
  writeFileSync(join(pasta, "pronto.txt"), String(agora()));
  while (!parar && (agora() - meta.t_navegacao) / 1000 < args.tempo) {
    const novos = readdirSync(pasta).filter((n) => n.endsWith(".json") && !feitos.has(n)).sort();
    for (const n of novos) {
      feitos.add(n);
      let lista;
      try { lista = JSON.parse(readFileSync(join(pasta, n), "utf8")); } catch (e) { writeFileSync(join(pasta, n + ".feito"), "erro de JSON: " + e.message); continue; }
      if (!Array.isArray(lista)) lista = [lista];
      if (lista.some((a) => a.fim)) { writeFileSync(join(pasta, n + ".feito"), "fim"); return; }
      const r = await executaAcoes(lista).catch((e) => [{ erro: e.message }]);
      meta.fila.push({ arquivo: n, acoes: r });
      writeFileSync(join(pasta, n + ".feito"), limpa(JSON.stringify(r, null, 1)));
    }
    await dorme(300);
  }
}

let codigo = 0;
try {
  chrome = await abreChrome({ rascunho, largura, altura, gpu: args.gpu });
  meta.chrome = (await chrome.cdp.envia("Browser.getVersion")).product;
  meta.chrome_args = chrome.args.filter((a) => !a.startsWith("--user-data-dir"));
  chrome.cdp.ouve(noCdp);
  sid = await abreAba(chrome.cdp, largura, altura);
  // Tudo registrado em about:blank, antes da navegação, para não perder o console da carga.
  await chrome.cdp.envia("Runtime.enable", {}, sid);
  await chrome.cdp.envia("Log.enable", {}, sid);
  await chrome.cdp.envia("Page.enable", {}, sid);
  await chrome.cdp.envia("Inspector.enable", {}, sid).catch(() => {});
  if (args.perfil) {
    await chrome.cdp.envia("Profiler.enable", {}, sid);
    await chrome.cdp.envia("Profiler.setSamplingInterval", { interval: 1000 }, sid);
    await chrome.cdp.envia("Profiler.start", {}, sid);
  }
  meta.webgl_renderer = await avalia(`(() => { const gl = document.createElement("canvas").getContext("webgl2"); if (!gl) return "sem webgl2"; const e = gl.getExtension("WEBGL_debug_renderer_info"); return e ? gl.getParameter(e.UNMASKED_RENDERER_WEBGL) : gl.getParameter(gl.RENDERER); })()`);
  await chrome.cdp.envia("Page.addScriptToEvaluateOnNewDocument", { source: `(() => { const q = window.__roboQuadros = []; let ant = 0; const f = (t) => { if (ant) q.push([Math.round(ant), Math.round((t - ant) * 10) / 10]); ant = t; requestAnimationFrame(f); }; requestAnimationFrame(f); })();` }, sid);
  // Guarda cada AudioContext criado, para a ação "avalia" ler o estado do som (running/suspended).
  await chrome.cdp.envia("Page.addScriptToEvaluateOnNewDocument", { source: `(() => { const l = window.__roboAudio = []; for (const n of ["AudioContext", "webkitAudioContext"]) { const O = window[n]; if (!O) continue; window[n] = new Proxy(O, { construct(t, args) { const c = Reflect.construct(t, args); l.push(c); return c; } }); } })();` }, sid);

  if (credencial) {
    // O build pede autologin.json; o DevTools responde com a outra conta, sem tocar no arquivo do build.
    await chrome.cdp.envia("Fetch.enable", { patterns: [{ urlPattern: "*autologin.json*", requestStage: "Request" }] }, sid);
    chrome.cdp.ouve((m) => {
      if (m.method !== "Fetch.requestPaused" || m.sessionId !== sid) return;
      const corpo = Buffer.from(JSON.stringify({ login: credencial.login, senha: credencial.senha })).toString("base64");
      chrome.cdp.envia("Fetch.fulfillRequest", { requestId: m.params.requestId, responseCode: 200, responseHeaders: [{ name: "Content-Type", value: "application/json" }, { name: "Cache-Control", value: "no-store" }], body: corpo }, sid)
        .then(() => console.log("[robô] autologin.json respondido com a credencial de " + basename(args.credencial)))
        .catch((e) => console.error("Fetch.fulfillRequest: " + e.message));
    });
    meta.credencial = basename(args.credencial);
  }
  if (args.logServidor) { leitor = new LeitorDeLog(args.logServidor); meta.servidor_offset = leitor.inicio; }
  meta.t_navegacao = agora();
  await chrome.cdp.envia("Page.navigate", { url: args.url }, sid, 30000);
  console.log(`[     0 s] navegando para ${args.url} (Chrome ${meta.chrome}, ${meta.webgl_renderer}); espera ${args.ate} até ${args.tempo} s`);

  const servidorAlvo = args.ate.startsWith("servidor:") ? args.ate.slice(9) : null;
  // Capturas numa fila, fora do laço: a página trava dezenas de segundos e o laço continua lendo o log.
  let fila = Promise.resolve();
  const enfileira = (m) => { fila = fila.then(() => captura(m)); };
  let proximoRelato = 10;
  while (!parar) {
    const dec = (agora() - meta.t_navegacao) / 1000;
    if (leitor) for (const l of leitor.le()) if (!tEvento && servidorAlvo && l.includes(servidorAlvo)) tEvento = agora();
    if (tEvento && !meta.t_evento) {
      meta.t_evento = tEvento;
      console.log(`[${dec.toFixed(1).padStart(6)} s] evento alcançado: ${args.ate}; esperando a página ficar estável`);
      // A janela de FPS e a captura "evento" começam quando a página fica estável: 30 quadros
      // seguidos abaixo de 100 ms. Um simples "responder" não basta: na rodada 1 houve um quadro
      // entre o evento e a travada de 41 s.
      const resta = Math.max(5000, args.tempo * 1000 - (agora() - meta.t_navegacao));
      avalia(`new Promise((ok) => { let n = 0, a = 0; const f = (t) => { n = a && t - a < 100 ? n + 1 : 0; a = t; if (n >= 30) ok(1); else requestAnimationFrame(f); }; requestAnimationFrame(f); })`, resta).then(() => {
        meta.t_responde = agora();
        console.log(`[${((meta.t_responde - meta.t_navegacao) / 1000).toFixed(1).padStart(6)} s] página estável ${((meta.t_responde - tEvento) / 1000).toFixed(1)} s depois do evento; medindo ${args.depois} s`);
        if (momentos.includes("evento")) enfileira("evento");
        if (args.acoes) {
          const lista = JSON.parse(readFileSync(args.acoes, "utf8"));
          // o clique no canvas dá o foco do teclado ao jogo
          fila = fila.then(() => executaAcoes([{ clique: [Math.round(largura / 2), Math.round(altura / 2)] }, ...lista]))
            .then((r) => { meta.acoes = r; meta.t_acoes_fim = agora(); });
        }
        if (args.fila) fila = fila.then(() => sessaoInterativa(resolve(args.fila))).then(() => { meta.t_acoes_fim = agora(); });
      }).catch((e) => { meta.responde_erro = e.message; if (momentos.includes("evento")) capturas.push({ momento: "evento", erro: "a página não ficou estável: " + e.message }); });
    }
    while (segundosCaptura.length && dec >= segundosCaptura[0]) enfileira(String(segundosCaptura.shift()));
    if (!args.acoes && !args.fila && meta.t_responde && agora() >= meta.t_responde + args.depois * 1000) { meta.motivo_fim = `página estável + ${args.depois} s`; break; }
    if ((args.acoes || args.fila) && meta.t_acoes_fim && agora() >= meta.t_acoes_fim + args.depois * 1000) { meta.motivo_fim = `ações + ${args.depois} s`; break; }
    if (dec >= args.tempo) { meta.motivo_fim = "tempo-limite"; break; }
    if (dec >= proximoRelato) {
      proximoRelato += 10;
      console.log(`[${dec.toFixed(1).padStart(6)} s] console: ${eventos.length} mensagens (${textos.length} textos distintos), ${nErros} erros; servidor: ${leitor ? leitor.linhas.length : "-"} linhas novas`);
    }
    await dorme(500);
  }
  if (parar) meta.motivo_fim = parar;
  meta.t_fim = agora();
  await fila;
  if (momentos.includes("fim")) await captura("fim");
  const fimPagina = await avalia(`({ timeOrigin: performance.timeOrigin, quadros: window.__roboQuadros || [], janela: [innerWidth, innerHeight, devicePixelRatio], ffLog: Object.values(window.ffLog || {}).map((v) => ({ tipo: v.tipo, n: v.n, t: v.t, texto: String(v.texto).slice(0, 300) })) })`, 30000)
    .catch((e) => ({ erro: e.message }));
  if (args.perfil) {
    try {
      const { profile } = await chrome.cdp.envia("Profiler.stop", {}, sid, 120000);
      writeFileSync(join(saida, "perfil.cpuprofile.gz"), gzipSync(JSON.stringify(profile)));
      writeFileSync(join(saida, "perfil-topo.txt"), topoDoPerfil(profile));
      console.log("perfil de CPU gravado: perfil-topo.txt");
    } catch (e) { console.error("perfil não gravado: " + e.message); }
  }
  meta.time_origin = fimPagina.timeOrigin ?? meta.t_navegacao;
  meta.janela = fimPagina.janela ?? null;
  if (fimPagina.erro) meta.fim_pagina_erro = fimPagina.erro;
  if (leitor) { leitor.le(); meta.servidor_linhas_novas = leitor.linhas.length; meta.servidor_truncado = leitor.truncado; }
  meta.textos_distintos = textos.length; meta.textos_caracteres = caracteres;
  const bruto = {
    meta, textos, eventos, capturas,
    servidorLinhas: leitor ? leitor.linhas : [],
    quadros: fimPagina.quadros ?? [],
    ffLog: (fimPagina.ffLog ?? []).map((v) => ({ ...v, texto: limpa(v.texto) })),
  };
  meta.fechamento = await fechaChrome(chrome, rascunho); chrome = null;
  // O relatório vem antes do bruto: uma falha ao gravar o bruto não apaga o resultado da rodada.
  const base = args.base ? JSON.parse(readFileSync(args.base, "utf8")) : null;
  gravaRelatorio(saida, bruto, base);
  try { writeFileSync(join(saida, "bruto.json.gz"), gzipSync(JSON.stringify(bruto))); }
  catch (e) { console.error("bruto.json.gz não gravado: " + e.message); }
  console.log(`Chrome fechado: processos restantes do perfil ${meta.fechamento.processosRestantes.length}, perfil apagado ${meta.fechamento.perfilApagado}`);
} catch (e) {
  console.error("falha do robô: " + (e.stack || e.message));
  codigo = 1;
} finally {
  if (chrome) { try { const f = await fechaChrome(chrome, rascunho); console.log("Chrome fechado depois da falha:", JSON.stringify(f)); } catch {} }
  if (leitor) leitor.fecha();
  try { unlinkSync(trava); } catch {}
}
process.exit(codigo);
