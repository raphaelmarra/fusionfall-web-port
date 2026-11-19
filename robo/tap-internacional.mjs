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

const TIPO_LOGIN = 0x12000001, TIPO_ENTER_SUCC = 0x31000002;
const nomes = new Map();
for (const l of fs.readFileSync(new URL("../vendor/OpenFusion/src/core/Defines.hpp", import.meta.url), "utf8").split("\n")) {
  const m = l.match(/^\s*(P_[A-Z0-9_]+)\s*=\s*(0x[0-9a-fA-F]+)/);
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
    c.outras.push(chaveE); c.chaveCS = chaveE;   // o cliente passa a cifrar com a chave E nova
    evento.chaves = "E do cliente derivada" + (c.versaoAchada ? `; versão do cliente achada: ${c.versaoAchada}` : "");
  }
  grava(evento);
}

function ponte(escuta, portaAlvo) {
  net.createServer((cli) => {
    const c = { id: ++seq, porta: portaAlvo, chaveCS: CHAVE_PADRAO, chaveSC: CHAVE_PADRAO, outras: [], feAchada: false, desconhecidos: 0, cs: new Remontador(), sc: new Remontador() };
    const up = net.connect(portaAlvo, ALVO);
    grava({ c: c.id, porta: portaAlvo, evento: "conexão aberta" });
    const fecha = (quem) => { grava({ c: c.id, porta: portaAlvo, evento: "conexão fechada", por: quem }); cli.destroy(); up.destroy(); };
    cli.on("data", (d) => { up.write(d); try { for (const p of c.cs.adiciona(d)) trata(c, "C>S", p); } catch (e) { grava({ c: c.id, erro: String(e) }); } });
    up.on("data", (d) => { cli.write(d); try { for (const p of c.sc.adiciona(d)) trata(c, "S>C", p); } catch (e) { grava({ c: c.id, erro: String(e) }); } });
    cli.on("close", () => fecha("cliente")); up.on("close", () => fecha("servidor"));
    cli.on("error", () => {}); up.on("error", (e) => grava({ c: c.id, erro: "upstream " + e.code }));
  }).listen(escuta, "127.0.0.1", () => console.log(`tap: 127.0.0.1:${escuta} -> ${ALVO}:${portaAlvo}`));
}
ponte(ESCUTA_LOGIN, PORTA_LOGIN);
ponte(ESCUTA_SHARD, PORTA_SHARD);
