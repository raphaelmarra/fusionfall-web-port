// Abre a página do spike no Chrome sem janela, guarda o console e mede se a página responde durante a espera.
import { abreChrome, abreAba, fechaChrome } from "/Users/rm/Projects/fusionfall/robo/cdp.mjs";
const [url, rascunho] = process.argv.slice(2);
const c = await abreChrome({ rascunho });
const s = await abreAba(c.cdp, 960, 600);
const linhas = []; const t0 = Date.now();
c.cdp.ouve((m) => {
  if (m.method === "Runtime.consoleAPICalled") linhas.push(`${((Date.now() - t0) / 1000).toFixed(2)} ${m.params.type} ${m.params.args.map((a) => a.value ?? a.description).join(" ")}`);
  if (m.method === "Runtime.exceptionThrown") linhas.push("EXC " + JSON.stringify(m.params.exceptionDetails).slice(0, 300));
});
await c.cdp.envia("Runtime.enable", {}, s);
await c.cdp.envia("Page.navigate", { url }, s);
// sonda: avalia JS a cada 250 ms; o maior intervalo sem resposta mostra quanto a thread ficou presa
let ultimo = Date.now(), maior = 0;
const fim = Date.now() + 45000;
while (Date.now() < fim && !linhas.some((l) => l.includes("[spike] FIM"))) {
  try { await c.cdp.envia("Runtime.evaluate", { expression: "1" }, s, 20000); } catch {}
  const agora = Date.now(); maior = Math.max(maior, agora - ultimo); ultimo = agora;
  await new Promise((ok) => setTimeout(ok, 250));
}
for (const l of linhas) if (/spike|Could not|rror|xception/.test(l)) console.log(l);
console.log(`maior intervalo sem resposta da página: ${maior} ms`);
await fechaChrome(c, rascunho);
