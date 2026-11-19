// Cria o personagem da conta de um arquivo .env por protocolo, com os valores que passaram no
// F1Mundo (client/Assets/S6/F1Mundo.cs): SAVE_CHAR_NAME → CHAR_CREATE (camisa 18, calça 13,
// sapato 3) → SAVE_CHAR_TUTOR (tutorial feito). Depois faz um login novo e lê iCharCount.
// Não imprime login nem senha.
//   node tests/bench/2026-11-19-provas-visuais/scripts/cria-personagem.mjs <arquivo.env>
import { readFileSync } from "node:fs";
import { randomBytes } from "node:crypto";
import { CHAVE_PADRAO, empacota, Remontador, decifra, abre, pedidoLogin, nomeDoTipo, leLoginSucc, novaChave } from "../../../../robo/protocolo.js";

const env = readFileSync(process.argv[2], "utf8");
const login = env.match(/^FF_LOGIN=(.+)$/m)[1].trim(), senha = env.match(/^FF_SENHA=(.+)$/m)[1].trim();
const T = { SAVE_CHAR_NAME: 0x12000003, CHAR_CREATE: 0x12000004, SAVE_CHAR_TUTOR: 0x1200000a,
  LOGIN_SUCC: 0x21000001, LOGIN_FAIL: 0x21000002, NAME_SUCC: 0x21000007, CREATE_SUCC: 0x21000009 };
const wstr = (dv, off, s, n) => { for (let i = 0; i < Math.min(s.length, n - 1); i++) dv.setUint16(off + i * 2, s.charCodeAt(i), true); };
const nome1 = "Prova", nome2 = "Visual" + randomBytes(2).toString("hex").replace(/\d/g, (d) => "abcdefghij"[d]);

function sessao(passos) {
  return new Promise((ok, falha) => {
    const ws = new WebSocket("ws://127.0.0.1:23200/"); ws.binaryType = "arraybuffer";
    const rem = new Remontador(); let chave = CHAVE_PADRAO;
    const fim = setTimeout(() => { ws.close(); falha(new Error("sem resposta em 10 s")); }, 10000);
    const envia = (tipo, s) => ws.send(empacota(tipo, s, chave));
    const ctx = { envia, fecha: (v) => { clearTimeout(fim); ws.close(); ok(v); }, erro: (e) => { clearTimeout(fim); ws.close(); falha(e); } };
    ws.onopen = () => envia(0x12000001, pedidoLogin(login, senha));
    ws.onmessage = (ev) => {
      for (const corpo of rem.adiciona(new Uint8Array(ev.data))) {
        const { tipo, struct } = abre(decifra(corpo, chave));
        if (tipo === T.LOGIN_SUCC) {
          const r = leLoginSucc(struct);
          chave = novaChave(r.uiSvrTime, r.iCharCount + 1, r.iSlotNum + 1);   // setEKey do CNLoginServer::login
          passos.loginSucc(r, ctx);
        } else if (tipo === T.LOGIN_FAIL) ctx.erro(new Error("login recusado"));
        else if (passos[tipo]) passos[tipo](struct, ctx);
        else console.log("recebido " + nomeDoTipo(tipo) + " (" + struct.length + " bytes)");
      }
    };
    ws.onerror = (e) => ctx.erro(new Error("erro de conexão: " + e.message));
  });
}

let uid = 0n;
await sessao({
  loginSucc(r, c) {
    console.log("login aceito; personagens: " + r.iCharCount);
    if (r.iCharCount > 0) return c.fecha("já tem personagem");
    const s = new Uint8Array(68), dv = new DataView(s.buffer);
    dv.setInt8(0, 1); dv.setInt8(1, 1); wstr(dv, 16, nome1, 9); wstr(dv, 34, nome2, 17);
    c.envia(T.SAVE_CHAR_NAME, s);
  },
  [T.NAME_SUCC](st, c) {
    uid = new DataView(st.buffer, st.byteOffset).getBigInt64(0, true);
    console.log("SAVE_CHAR_NAME_SUCC");
    const s = new Uint8Array(100), dv = new DataView(s.buffer);
    dv.setBigInt64(0, uid, true); dv.setInt8(8, 1); wstr(dv, 10, nome1, 9); wstr(dv, 28, nome2, 17);
    // iGender, iFaceStyle, iHairStyle, iHairColor, iSkinColor, iEyeColor, iHeight, iBody (62 a 69); iClass em 72
    [1, 1, 1, 1, 1, 1, 0, 0].forEach((v, i) => dv.setInt8(62 + i, v));
    dv.setInt16(78, 18, true); dv.setInt16(80, 13, true); dv.setInt16(82, 3, true);   // sOnItem: UB, LB, Foot
    c.envia(T.CHAR_CREATE, s);
  },
  [T.CREATE_SUCC](st, c) {
    console.log("CHAR_CREATE_SUCC");
    const s = new Uint8Array(12), dv = new DataView(s.buffer);
    dv.setBigInt64(0, uid, true); dv.setInt8(8, 1);
    // --sem-tutorial (2026-11-19, item 6 da fila): o personagem fica no tutorial, sem SAVE_CHAR_TUTOR
    if (!process.argv.includes("--sem-tutorial")) c.envia(T.SAVE_CHAR_TUTOR, s);
    setTimeout(() => c.fecha("criado"), 1500);   // SAVE_CHAR_TUTOR não tem resposta
  },
}).then((v) => console.log("sessão 1: " + v));

// Prova: login novo lê iCharCount.
await sessao({ loginSucc(r, c) { console.log("login de conferência: personagens = " + r.iCharCount); c.fecha(); } });
