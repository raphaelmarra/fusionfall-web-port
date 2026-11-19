// Marca o tutorial como concluído para um personagem, com o mesmo pacote que o ExitTutorial do
// cliente original envia (P_CL2LS_REQ_SAVE_CHAR_TUTOR, iTutorialFlag = 1), pela ponte WebSocket 23200.
// O servidor grava a mudança no banco pelo caminho normal dele; o robô não toca no banco.
// Serve quando o robô não consegue passar o tutorial (mouse sem trava do ponteiro no headless).
//   node robo/termina-tutorial.mjs --credencial <arq.env> --pc <iPC_UID>
import { readFileSync } from "node:fs";
import { CHAVE_PADRAO, empacota, Remontador, decifra, abre, pedidoLogin, leLoginSucc, novaChave } from "./protocolo.js";

const arg = (k) => { const i = process.argv.indexOf(k); return i > 0 ? process.argv[i + 1] : null; };
const env = readFileSync(arg("--credencial"), "utf8");
const login = env.match(/^FF_LOGIN=(.+)$/m)[1].trim(), senha = env.match(/^FF_SENHA=(.+)$/m)[1].trim();
const pc = BigInt(arg("--pc"));
const SAVE_CHAR_TUTOR = 301989898;

const ws = new WebSocket("ws://127.0.0.1:23200/");
ws.binaryType = "arraybuffer";
const rem = new Remontador();
let chave = CHAVE_PADRAO;
const fim = setTimeout(() => { console.log("sem resposta em 10 s"); process.exit(1); }, 10000);
ws.onopen = () => ws.send(empacota(0x12000001, pedidoLogin(login, senha), CHAVE_PADRAO));
ws.onmessage = (ev) => {
  for (const corpo of rem.adiciona(new Uint8Array(ev.data))) {
    const { tipo, struct } = abre(decifra(corpo, chave));
    if (tipo === 0x21000001) {
      const r = leLoginSucc(struct);
      const dv = new DataView(struct.buffer, struct.byteOffset);
      chave = novaChave(r.uiSvrTime, r.iCharCount + 1, r.iSlotNum + 1);
      console.log(`login aceito (personagens: ${r.iCharCount}); enviando SAVE_CHAR_TUTOR para o PC ${pc}`);
      const s = new Uint8Array(12); const d = new DataView(s.buffer);
      d.setBigInt64(0, pc, true); d.setInt8(8, 1);
      ws.send(empacota(SAVE_CHAR_TUTOR, s, chave));
      setTimeout(() => { clearTimeout(fim); ws.close(); console.log("enviado; confira 'completed tutorial' no log do servidor"); process.exit(0); }, 1500);
    } else if (tipo === 0x21000002) { console.log("login recusado"); process.exit(1); }
  }
};
ws.onerror = (e) => { console.log("erro de conexão: " + e.message); process.exit(1); };
