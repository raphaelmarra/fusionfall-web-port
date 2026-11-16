// Protocolo do FusionFall (versão 104) para o navegador e para o Node.
// Fonte da regra: vendor/OpenFusion/src/core/CNProtocol.cpp e structs/0104 (ffproto).
// Pacote no fio: [u32 LE tamanho][cifrado: u32 LE tipo + struct]. Cifra: XOR com
// chave de 8 bytes e depois troca de bytes em blocos (Encrypt_byte_change_A).

export const TIPO = {
  CL2LS_REQ_LOGIN: 0x12000001,
  CL2LS_REP_LIVE_CHECK: 0x1200000c,
  LS2CL_REP_LOGIN_SUCC: 0x21000001,
  LS2CL_REP_LOGIN_FAIL: 0x21000002,
  LS2CL_REQ_LIVE_CHECK: 0x21000016,
};

const TAM_CHAVE = 8;
export const CHAVE_PADRAO = new TextEncoder().encode("m@rQn~W#");

const MASCARA64 = (1n << 64n) - 1n;

function chaveParaBigInt(bytes) {
  let v = 0n;
  for (let i = TAM_CHAVE - 1; i >= 0; i--) v = (v << 8n) | BigInt(bytes[i]);
  return v;
}

function bigIntParaChave(v) {
  const b = new Uint8Array(TAM_CHAVE);
  for (let i = 0; i < TAM_CHAVE; i++) { b[i] = Number(v & 0xffn); v >>= 8n; }
  return b;
}

// createNewKey(uTime, iv1, iv2) = defaultKey * (uTime * (iv1+1) * (iv2+1)), em uint64.
export function novaChave(uTime, iv1, iv2) {
  const k = chaveParaBigInt(CHAVE_PADRAO);
  return bigIntParaChave((k * ((BigInt(uTime) * BigInt(iv1 + 1) * BigInt(iv2 + 1)) & MASCARA64)) & MASCARA64);
}

function trocaBytes(eRSize, dados, tamanho) {
  let num = 0, num3 = 0;
  while (num + eRSize <= tamanho) {
    const a = num + num3, b = num + (eRSize - 1 - num3);
    const t = dados[a]; dados[a] = dados[b]; dados[b] = t;
    num += eRSize; num3++;
    if (num3 > eRSize / 2) num3 = 0;
  }
}

function xor(dados, chave) {
  for (let i = 0; i < dados.length; i++) dados[i] ^= chave[i % TAM_CHAVE];
}

const eRSize = (n) => (n % (TAM_CHAVE / 2 + 1)) * 2 + TAM_CHAVE;

export function cifra(corpo, chave) { xor(corpo, chave); trocaBytes(eRSize(corpo.length), corpo, corpo.length); return corpo; }
export function decifra(corpo, chave) { trocaBytes(eRSize(corpo.length), corpo, corpo.length); xor(corpo, chave); return corpo; }

// Monta um pacote completo pronto para o fio.
export function empacota(tipo, struct, chave) {
  const corpo = new Uint8Array(4 + struct.length);
  new DataView(corpo.buffer).setUint32(0, tipo, true);
  corpo.set(struct, 4);
  cifra(corpo, chave);
  const pacote = new Uint8Array(4 + corpo.length);
  new DataView(pacote.buffer).setUint32(0, corpo.length, true);
  pacote.set(corpo, 4);
  return pacote;
}

// Remonta pacotes de um fluxo que chega em pedaços (o WebSocket não respeita a borda do pacote).
export class Remontador {
  constructor() { this.buf = new Uint8Array(0); }
  adiciona(pedaco) {
    const novo = new Uint8Array(this.buf.length + pedaco.length);
    novo.set(this.buf); novo.set(pedaco, this.buf.length); this.buf = novo;
    const saida = [];
    while (this.buf.length >= 4) {
      const n = new DataView(this.buf.buffer, this.buf.byteOffset).getUint32(0, true);
      if (this.buf.length < 4 + n) break;
      saida.push(this.buf.slice(4, 4 + n));
      this.buf = this.buf.slice(4 + n);
    }
    return saida;
  }
}

// Lê tipo e struct de um corpo já decifrado.
export function abre(corpo) {
  const dv = new DataView(corpo.buffer, corpo.byteOffset, corpo.byteLength);
  return { tipo: dv.getUint32(0, true), struct: corpo.subarray(4) };
}

function escreveWstr(dv, off, texto, comprimento) {
  for (let i = 0; i < Math.min(texto.length, comprimento - 1); i++) dv.setUint16(off + i * 2, texto.charCodeAt(i), true);
}

export function leWstr(bytes, off, comprimento) {
  const dv = new DataView(bytes.buffer, bytes.byteOffset, bytes.byteLength);
  let s = "";
  for (let i = 0; i < comprimento; i++) { const c = dv.getUint16(off + i * 2, true); if (!c) break; s += String.fromCharCode(c); }
  return s;
}

// sP_CL2LS_REQ_LOGIN (468 bytes): szID[33], szPassword[33], iClientVerA/B/C, iLoginType, cookies.
export function pedidoLogin(login, senha, versaoC = 0) {
  const s = new Uint8Array(468), dv = new DataView(s.buffer);
  escreveWstr(dv, 0, login, 33);
  escreveWstr(dv, 66, senha, 33);
  dv.setInt32(140, versaoC, true);
  dv.setInt32(144, 1, true); // iLoginType: senha
  return s;
}

// sP_LS2CL_REP_LOGIN_SUCC (84 bytes).
export function leLoginSucc(s) {
  const dv = new DataView(s.buffer, s.byteOffset, s.byteLength);
  return { iCharCount: dv.getInt8(0), iSlotNum: dv.getInt8(1), uiSvrTime: dv.getBigUint64(4, true), szID: leWstr(s, 12, 33) };
}

export function nomeDoTipo(t) {
  return Object.keys(TIPO).find((k) => TIPO[k] === t) || "0x" + t.toString(16).padStart(8, "0");
}
