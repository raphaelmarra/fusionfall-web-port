// Cria uma conta de teste no OpenFusion local por um login comum (iLoginType = 1) pela ponte
// WebSocket 23200; o servidor cria a conta sozinho (autocreateaccounts=true) e guarda o hash.
// A credencial gerada vai para ~/.credentials/fusionfall-teste.env (regra 9) e nunca é impressa.
//   node robo/cria-conta.mjs [--arquivo <caminho .env>]   (com --arquivo, o login também não é impresso)
import { writeFileSync, chmodSync } from "node:fs";
import { homedir } from "node:os";
import { randomBytes } from "node:crypto";
import { TIPO, CHAVE_PADRAO, empacota, Remontador, decifra, abre, pedidoLogin, nomeDoTipo, leLoginSucc } from "./protocolo.js";

const iArq = process.argv.indexOf("--arquivo");
const arqSaida = iArq > 0 ? process.argv[iArq + 1] : null;
const login = "ffteste" + randomBytes(3).toString("hex");
const senha = randomBytes(9).toString("hex");   // base64url gerava «-», que o OpenFusion recusa (login recusado, código 4)
const ws = new WebSocket("ws://127.0.0.1:23200/");
ws.binaryType = "arraybuffer";
const rem = new Remontador();
const fim = setTimeout(() => { console.log("sem resposta em 10 s"); process.exit(1); }, 10000);

ws.onopen = () => ws.send(empacota(TIPO.CL2LS_REQ_LOGIN, pedidoLogin(login, senha), CHAVE_PADRAO));
ws.onmessage = (ev) => {
  for (const corpo of rem.adiciona(new Uint8Array(ev.data))) {
    const { tipo, struct } = abre(decifra(corpo, CHAVE_PADRAO));
    const nome = nomeDoTipo(tipo);
    if (tipo === 0x21000001) {   // P_LS2CL_REP_LOGIN_SUCC
      const r = leLoginSucc(struct);
      const arq = arqSaida || homedir() + "/.credentials/fusionfall-teste.env";
      writeFileSync(arq, `FF_LOGIN=${login}\nFF_SENHA=${senha}\n`);
      chmodSync(arq, 0o600);
      console.log(`conta criada: ${arqSaida ? "[login no arquivo]" : login} (personagens: ${r.iCharCount}); credencial em ${arq}`);
      clearTimeout(fim); ws.close(); return;
    }
    if (tipo === 0x21000002) {   // P_LS2CL_REP_LOGIN_FAIL
      console.log("login recusado, código " + new DataView(struct.buffer, struct.byteOffset).getInt32(0, true));
      clearTimeout(fim); ws.close(); process.exitCode = 1; return;
    }
    console.log("recebido " + nome);
  }
};
ws.onerror = (e) => { console.log("erro de conexão: " + e.message); process.exit(1); };
