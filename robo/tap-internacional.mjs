// Registrador de pacotes entre as pontes websockify e um servidor OpenFusion (2026-11-19).
// Só anota hora, sentido, tipo e tamanho de cada pacote. NUNCA grava conteúdo: do pacote de login só lê a versão do
// cliente (iClientVerC) para derivar a chave; usuário e senha nem são decodificados.
//
// Uso: node robo/tap-internacional.mjs [--alvo play.dexlabs.systems] [--login 23000] [--shard 23001]
//        [--escuta-login 23400] [--escuta-shard 23401] [--saida run/infra/tap-internacional.jsonl]
//   websockify 127.0.0.1:23300 127.0.0.1:23400   (ponte do login)
//   websockify 127.0.0.1:23301 127.0.0.1:23401   (ponte do shard)
//
// Chaves (vendor/OpenFusion/src/core/CNProtocol.cpp, PlayerManager.cpp:309-312, CNLoginServer.cpp:211-212):
//   cliente→servidor: chave padrão até o servidor mandar REP_PC_ENTER_SUCC; depois createNewKey(uiSvrTime, iID+1, iFusionMatter+1)
//   servidor→cliente: chave padrão até REP_PC_ENTER_SUCC (inclusive); depois createNewKey(padrão64, iClientVerC, 1)
// Deslocamentos na struct sP_FE2CL_REP_PC_ENTER_SUCC (versão 0104, medidos com offsetof): iID 0, iFusionMatter 112, uiSvrTime 2692.
// sP_CL2LS_REQ_LOGIN: iClientVerC em 140.
import net from "node:net";
import fs from "node:fs";
import { Remontador, decifra, abre, novaChave, CHAVE_PADRAO } from "./protocolo.js";

const arg = (k, d) => { const i = process.argv.indexOf("--" + k); return i > 0 ? process.argv[i + 1] : d; };
const ALVO = arg("alvo", "play.dexlabs.systems");
const PORTA_LOGIN = Number(arg("login", 23000)), PORTA_SHARD = Number(arg("shard", 23001));
const ESCUTA_LOGIN = Number(arg("escuta-login", 23400)), ESCUTA_SHARD = Number(arg("escuta-shard", 23401));
const SAIDA = arg("saida", "run/infra/tap-internacional.jsonl");

const TIPO_LOGIN = 0x12000001, TIPO_ENTER_SUCC = 0x31000002, TIPO_LOADING_COMPLETE = 0x1300008d, TIPO_ATTACK_NPCS = 0x13000006;
const ZERO = new Uint8Array(8);
const nomes = new Map();
for (const l of fs.readFileSync(new URL("../vendor/OpenFusion/src/core/Defines.hpp", import.meta.url), "utf8").split("\n")) {
  const m = l.match(/^\s*(P_[A-Za-z0-9_]+)\s*=\s*(0x[0-9a-fA-F]+)/);
  if (m) nomes.set(parseInt(m[2], 16) >>> 0, m[1]);
}
const padrao64 = Buffer.from(CHAVE_PADRAO).readBigUInt64LE(0);
let versaoC = null;   // iClientVerC visto no login (compartilhado com a conexão do shard)
let seq = 0;

const grava = (o) => { const l = JSON.stringify({ t: new Date().toISOString(), ...o }); fs.appendFileSync(SAIDA, l + "\n"); console.log(l); };

// Decifra com a chave atual da conexão; se o tipo não for conhecido, testa as outras candidatas e fixa a que acertar.
// Candidatas: chave padrão, a chave FE (derivada da versão do cliente, ou achada por busca no 1º pacote do servidor no shard)
// e a chave E derivada do REP_PC_ENTER_SUCC.
const reconhecido = (claro) => nomes.has(new DataView(claro.buffer, claro.byteOffset).getUint32(0, true) >>> 0);
function decifraComTeste(c, dir, corpo) {
  if (dir === "C>S" && c.esperaLC && corpo.length === 8) {
    // texto conhecido: tipo REQ_PC_LOADING_COMPLETE + iPC_ID (da entrada). chave = (bytes trocados do cifrado) XOR texto.
    const perm = decifra(corpo.slice(), ZERO);
    const claro = new Uint8Array(8), dv = new DataView(claro.buffer); dv.setUint32(0, TIPO_LOADING_COMPLETE, true); dv.setInt32(4, c.idPC, true);
    const k = new Uint8Array(8); for (let i = 0; i < 8; i++) k[i] = perm[i] ^ claro[i];
    c.chaveCS = k; c.esperaLC = false; c.chaveRecuperada = true;
    return claro;
  }
  const atual = dir === "C>S" ? c.chaveCS : c.chaveSC;
  let claro = decifra(corpo.slice(), atual);
  if (reconhecido(claro)) return claro;
  const cand = [CHAVE_PADRAO, ...c.outras];
  if (dir === "S>C" && c.porta === PORTA_SHARD && !c.feAchada) {
    if (versaoC != null) cand.push(novaChave(padrao64, versaoC - 1, 0));
    cand.push(null);   // null = busca por força bruta da versão do cliente (0..4096)
  }
  for (const k of cand) {
    if (k === null) {
      for (let v = 0; v <= 4096; v++) {
        const kk = novaChave(padrao64, v, 0);
        const t = decifra(corpo.slice(), kk);
        if (reconhecido(t)) { c.feAchada = true; c.versaoAchada = v + 1; c.outras.push(kk); if (dir === "C>S") c.chaveCS = kk; else c.chaveSC = kk; return t; }
      }
      continue;
    }
    const t = decifra(corpo.slice(), k);
    if (reconhecido(t)) { if (dir === "C>S") c.chaveCS = k; else c.chaveSC = k; if (k !== CHAVE_PADRAO) c.feAchada = c.feAchada || dir === "S>C"; return t; }
  }
  return claro;
}

function trata(c, dir, corpo) {
  const claro = decifraComTeste(c, dir, corpo);
  const { tipo, struct } = abre(claro);
  const nome = nomes.get(tipo >>> 0) || "?0x" + (tipo >>> 0).toString(16);
  const evento = { c: c.id, porta: c.porta, dir, tipo: nome, n: corpo.length };
  if (!nomes.has(tipo >>> 0)) { c.desconhecidos++; if (c.desconhecidos === 5) evento.aviso = "5 tipos desconhecidos seguidos: nenhuma chave candidata decifrou"; } else c.desconhecidos = 0;
  if (dir === "C>S" && (tipo >>> 0) === TIPO_LOGIN && struct.length > 144) versaoC = new DataView(struct.buffer, struct.byteOffset).getInt32(140, true);   // só a versão
  if (dir === "S>C" && (tipo >>> 0) === TIPO_ENTER_SUCC && struct.length >= 2700) {
    const dv = new DataView(struct.buffer, struct.byteOffset);
    const chaveE = novaChave(dv.getBigUint64(2692, true), dv.getInt32(0, true), dv.getInt32(112, true));
    c.outras.push(chaveE); c.chaveCS = chaveE; c.esperaLC = true; c.idPC = dv.getInt32(0, true);   // a chave do cliente sai do 1º pacote C>S (LOADING_COMPLETE)
    evento.chaves = "E do cliente a recuperar" + (c.versaoAchada ? `; versão do cliente achada: ${c.versaoAchada}` : "");
  }
  if (dir === "C>S" && (tipo >>> 0) === TIPO_ATTACK_NPCS && c.chaveRecuperada && struct.length >= 8) {
    const dv = new DataView(struct.buffer, struct.byteOffset); const n = dv.getInt32(0, true);
    evento.alvos = []; for (let i = 0; i < Math.min(n, 8) && 4 + 4 * i + 4 <= struct.length; i++) evento.alvos.push(dv.getInt32(4 + 4 * i, true));
  }
  // Dados de jogo (nada da conta): recompensa de abate (taros, Fusion Matter, nº de itens, NPC e tarefa) e movimento (hora do cliente, posição, velocidade).
  if (dir === "S>C" && nome === "P_FE2CL_REP_REWARD_ITEM" && struct.length >= 36) { const d = new DataView(struct.buffer, struct.byteOffset); evento.recompensa = { taros: d.getInt32(0, true), fm: d.getInt32(4, true), itens: d.getInt8(16), npc: d.getInt32(28, true), tarefa: d.getInt32(32, true) }; }
  if (dir === "C>S" && nome === "P_CL2FE_REQ_PC_MOVE" && c.chaveRecuperada && struct.length >= 44) { const d = new DataView(struct.buffer, struct.byteOffset); evento.mov = { cli: Number(d.getBigUint64(0, true)), x: d.getInt32(8, true), y: d.getInt32(12, true), z: d.getInt32(16, true), tecla: d.getUint8(36), vel: d.getInt32(40, true) }; }
  if (c.chaveRecuperada && dir === "C>S" && !c.confirmada && nomes.has(tipo >>> 0)) { c.confirmada = true; evento.chaves = "chave do cliente confirmada (tipo reconhecido)"; }
  grava(evento);
}

// Depois que o SERVIDOR derruba o shard: sonda as portas por 30 s para saber se o servidor caiu e reiniciou (conexão recusada)
// ou se só fechou esta conexão. Também lê o número de jogadores da API pública.
async function sonda(c) {
  const t0 = Date.now(); let ant = null;
  const jogadores = async () => { try { const r = await fetch("https://api.dexlabs.systems/status", { signal: AbortSignal.timeout(4000) }); return (await r.json()).player_count; } catch { return "erro"; } };
  grava({ c: c.id, sonda: "início", jogadores: await jogadores() });
  while (Date.now() - t0 < 30000) {
    for (const porta of [PORTA_LOGIN, PORTA_SHARD]) {
      const ok = await new Promise((res) => { const s = net.connect({ port: porta, host: ALVO }); const f = (v) => { s.destroy(); res(v); }; s.setTimeout(1500, () => f("tempo")); s.on("connect", () => f("ok")); s.on("error", (e) => f(e.code || "erro")); });
      const chave = porta + ":" + ok;
      if (ant === null || ant[porta] !== ok) { grava({ c: c.id, sonda: "mudança", porta, estado: ok, apos_ms: Date.now() - t0 }); }
      (ant = ant || {})[porta] = ok;
    }
    await new Promise((r) => setTimeout(r, 400));
  }
  grava({ c: c.id, sonda: "fim", jogadores: await jogadores() });
}

function ponte(escuta, portaAlvo) {
  net.createServer((cli) => {
    const c = { id: ++seq, porta: portaAlvo, chaveCS: CHAVE_PADRAO, chaveSC: CHAVE_PADRAO, outras: [], feAchada: false, desconhecidos: 0, cs: new Remontador(), sc: new Remontador() };
    const up = net.connect(portaAlvo, ALVO);
    grava({ c: c.id, porta: portaAlvo, evento: "conexão aberta" });
    // Pedaços brutos (2026-11-19, diagnóstico do reset): os últimos 40 de cada sentido, com hora, tamanho e os 8 primeiros
    // bytes (cifrados). No fechamento, mostra o que ficou sem formar pacote: um tamanho declarado acima de 8192 faz o
    // OpenFusion matar a conexão sem log (CNProtocol.cpp, step) e, com o corpo não lido, o fechamento vira RST.
    const brutos = { "C>S": [], "S>C": [] };
    const anota = (dir, d) => { const l = brutos[dir]; l.push({ t: Date.now(), n: d.length, ini: Buffer.from(d.subarray(0, 8)).toString("hex") }); if (l.length > 40) l.shift(); };
    const pendente = (r) => { const b = r.buf; return { bytes: b.length, tamanho_declarado: b.length >= 4 ? new DataView(b.buffer, b.byteOffset).getUint32(0, true) : null }; };
    const fecha = (quem) => {
      if (c.fechada) return; c.fechada = true;
      grava({ c: c.id, porta: portaAlvo, evento: "conexão fechada", por: quem, fin_do_servidor: !!c.fin, pendente_cs: pendente(c.cs), pendente_sc: pendente(c.sc) });
      if (portaAlvo === PORTA_SHARD && c.idPC != null) { const agora = Date.now(); for (const dir of ["C>S", "S>C"]) grava({ c: c.id, brutos: dir, ultimos: brutos[dir].map((x) => ({ ms_antes: agora - x.t, n: x.n, ini: x.ini })) }); }
      cli.destroy(); up.destroy(); if (quem === "servidor" && portaAlvo === PORTA_SHARD && c.idPC != null) sonda(c);
    };
    cli.on("data", (d) => { up.write(d); anota("C>S", d); try { for (const p of c.cs.adiciona(d)) trata(c, "C>S", p); } catch (e) { grava({ c: c.id, erro: String(e) }); } });
    up.on("data", (d) => { cli.write(d); anota("S>C", d); try { for (const p of c.sc.adiciona(d)) trata(c, "S>C", p); } catch (e) { grava({ c: c.id, erro: String(e) }); } });
    up.on("end", () => { c.fin = true; grava({ c: c.id, porta: portaAlvo, evento: "servidor mandou FIN" }); });
    cli.on("close", () => fecha("cliente")); up.on("close", () => fecha("servidor"));
    cli.on("error", () => {}); up.on("error", (e) => grava({ c: c.id, erro: "upstream " + e.code }));
  }).listen(escuta, "127.0.0.1", () => console.log(`tap: 127.0.0.1:${escuta} -> ${ALVO}:${portaAlvo}`));
}
ponte(ESCUTA_LOGIN, PORTA_LOGIN);
ponte(ESCUTA_SHARD, PORTA_SHARD);
