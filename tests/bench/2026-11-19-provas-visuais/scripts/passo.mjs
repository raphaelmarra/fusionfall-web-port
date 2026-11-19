// Põe uma lista de ações na fila do robô e espera o .feito (até 300 s).
//   node passo.mjs <pasta-fila> <nome> '<json>'
import { writeFileSync, existsSync, readFileSync, renameSync } from "node:fs";
import { join } from "node:path";
const [pasta, nome, json] = process.argv.slice(2);
const pronto = join(pasta, "pronto.txt");
const t0 = Date.now();
while (!existsSync(pronto)) { if (Date.now() - t0 > 300000) { console.log("fila não ficou pronta"); process.exit(1); } await new Promise((r) => setTimeout(r, 1000)); }
JSON.parse(json);
writeFileSync(join(pasta, nome + ".tmp"), json); renameSync(join(pasta, nome + ".tmp"), join(pasta, nome + ".json"));
const feito = join(pasta, nome + ".json.feito");
while (!existsSync(feito)) { if (Date.now() - t0 > 600000) { console.log("sem .feito"); process.exit(1); } await new Promise((r) => setTimeout(r, 500)); }
console.log(readFileSync(feito, "utf8").slice(0, 3000));
