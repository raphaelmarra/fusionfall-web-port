// Núcleo do robô: abre o Chrome do sistema em headless e fala o protocolo DevTools (CDP)
// com o WebSocket nativo do Node 24. Sem npm.
import { spawn, execFileSync } from "node:child_process";
import { mkdtempSync, rmSync, existsSync } from "node:fs";
import { join, resolve } from "node:path";

export const CHROME = "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome";

// Flags de GPU testadas na sonda (uma variável por rodada).
export const MODOS_GPU = {
  padrao: [],
  metal: ["--use-angle=metal"],
  swiftshader: ["--enable-unsafe-swiftshader"],
};

export async function abreChrome({ rascunho, largura = 1020, altura = 638, gpu = "padrao", extra = [] }) {
  const perfil = mkdtempSync(join(rascunho, "robo-perfil-"));
  const args = [
    "--headless=new",
    "--remote-debugging-port=0",
    `--user-data-dir=${perfil}`,
    `--window-size=${largura},${altura}`,
    "--no-first-run", "--no-default-browser-check", "--mute-audio",
    "--disable-background-timer-throttling",
    "--disable-renderer-backgrounding",
    "--disable-backgrounding-occluded-windows",
    "--disable-extensions", "--disable-sync", "--disable-component-update",
    ...(MODOS_GPU[gpu] ?? []), ...extra,
    "about:blank",
  ];
  const proc = spawn(CHROME, args, { stdio: ["ignore", "ignore", "pipe"] });
  const stderr = [];
  const url = await new Promise((ok, falha) => {
    const t = setTimeout(() => falha(new Error("Chrome não abriu o DevTools em 20 s")), 20000);
    proc.stderr.on("data", (b) => {
      const s = b.toString();
      stderr.push(s);
      const m = s.match(/DevTools listening on (ws:\/\/\S+)/);
      if (m) { clearTimeout(t); ok(m[1]); }
    });
    proc.on("exit", (c) => { clearTimeout(t); falha(new Error("Chrome saiu com código " + c + ": " + stderr.join("").slice(-500))); });
  });
  const cdp = await Cdp.conecta(url);
  return { proc, perfil, cdp, args, stderr };
}

export class Cdp {
  static conecta(url) {
    return new Promise((ok, falha) => {
      const ws = new WebSocket(url);
      ws.onopen = () => ok(new Cdp(ws));
      ws.onerror = (e) => falha(new Error("WebSocket do CDP falhou: " + (e.message || e.type)));
    });
  }
  constructor(ws) {
    this.ws = ws; this.id = 0; this.pendentes = new Map(); this.ouvintes = [];
    ws.onmessage = (ev) => {
      const m = JSON.parse(ev.data);
      if (m.id !== undefined) {
        const p = this.pendentes.get(m.id);
        if (!p) return;
        this.pendentes.delete(m.id); clearTimeout(p.t);
        if (m.error) p.falha(new Error(p.metodo + ": " + m.error.message)); else p.ok(m.result);
      } else {
        for (const f of this.ouvintes) { try { f(m); } catch (e) { console.error("ouvinte:", e); } }
      }
    };
    ws.onclose = () => { for (const p of this.pendentes.values()) { clearTimeout(p.t); p.falha(new Error("CDP fechado")); } this.pendentes.clear(); };
  }
  // Toda chamada tem tempo-limite próprio: a thread do jogo trava dezenas de segundos.
  envia(metodo, params = {}, sessionId, limiteMs = 15000) {
    const id = ++this.id;
    return new Promise((ok, falha) => {
      const t = setTimeout(() => { this.pendentes.delete(id); falha(new Error(metodo + ": sem resposta em " + limiteMs + " ms")); }, limiteMs);
      this.pendentes.set(id, { ok, falha, t, metodo });
      const msg = { id, method: metodo, params };
      if (sessionId) msg.sessionId = sessionId;
      this.ws.send(JSON.stringify(msg));
    });
  }
  ouve(f) { this.ouvintes.push(f); }
  fecha() { try { this.ws.close(); } catch {} }
}

// Abre uma aba em about:blank e devolve o sessionId (sessões planas).
export async function abreAba(cdp, largura, altura) {
  const { targetInfos } = await cdp.envia("Target.getTargets");
  let alvo = targetInfos.find((t) => t.type === "page");
  if (!alvo) alvo = { targetId: (await cdp.envia("Target.createTarget", { url: "about:blank" })).targetId };
  const { sessionId } = await cdp.envia("Target.attachToTarget", { targetId: alvo.targetId, flatten: true });
  await cdp.envia("Emulation.setDeviceMetricsOverride", { width: largura, height: altura, deviceScaleFactor: 1, mobile: false }, sessionId);
  return sessionId;
}

// Fecha o Chrome que este robô abriu e apaga só o perfil dele.
export async function fechaChrome({ proc, perfil, cdp }, rascunho) {
  const saiu = new Promise((ok) => { if (proc.exitCode !== null) ok(); else proc.once("exit", ok); });
  try { await cdp.envia("Browser.close", {}, undefined, 5000); } catch {}
  cdp.fecha();
  const espera = (ms) => Promise.race([saiu.then(() => true), new Promise((ok) => setTimeout(() => ok(false), ms))]);
  if (!(await espera(8000))) { try { proc.kill("SIGTERM"); } catch {} }
  if (!(await espera(5000))) { try { proc.kill("SIGKILL"); } catch {} await espera(3000); }
  // Processos auxiliares do próprio perfil (filtro pelo caminho do perfil, nunca pelo nome).
  let restantes = "";
  try { restantes = execFileSync("pgrep", ["-f", perfil]).toString().trim(); } catch {}
  const base = resolve(rascunho) + "/";
  if (resolve(perfil).startsWith(base) && /robo-perfil-/.test(perfil) && existsSync(perfil)) {
    for (let i = 0; i < 5; i++) { try { rmSync(perfil, { recursive: true, force: true }); break; } catch { await new Promise((ok) => setTimeout(ok, 500)); } }
  }
  return { processosRestantes: restantes ? restantes.split("\n") : [], perfilApagado: !existsSync(perfil) };
}
