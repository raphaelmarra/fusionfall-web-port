# S1 — Resultados (2026-11-16)

**Veredito: PASSOU, com desvio de porta.**

| Critério | Resultado | Evidência |
|---|---|---|
| 1. Mesmo commit | Passou | `git -C run/openfusion rev-parse --short HEAD` → `a83e331`; submódulo `tdata` em `fed031b` |
| 2. Build | Passou | `cmake --build build -j 12` em 5,6 s; gera `bin/fusion` (1,4 MB). Log: `OpenFusion v2.0-20-ga83e331`, `Protocol version: 104`, `libsqlite 3.54.0` |
| 3. Portas em escuta | Passou nas portas 23100 e 23101 | `lsof`: PID 54134, `cwd` = `run/openfusion`; log: `Starting login server at *:23100`, `Starting shard server at *:23101` |
| 4. `vendor/OpenFusion` intacto | Passou | `git status --porcelain --ignored` → 0 linhas antes e depois |

## Desvio

As portas 23000 e 23001 já estavam ocupadas por um servidor do projeto anterior: PID 49743, iniciado em 2026-11-10, rodando de `/Users/rm/Projects/OpenFusion`, pasta que já não existe. A primeira checagem de portas deu falso positivo, porque viu esse processo; o log do meu servidor mostrou `bind failed`. A cópia local passou a usar 23100 (login) e 23101 (shard) no `run/openfusion/config.ini`. O processo antigo não foi tocado; a decisão é do RM.

## Notas

- O submódulo `tdata` foi clonado do repositório local (`vendor/OpenFusion/.git/modules/tdata`) com `protocol.file.allow=always` só nesse comando.
- O servidor escuta em todas as interfaces (`*`). Para uso local isso basta; na VPS, a ponte fica na frente.
- Lição: porta em escuta não prova que o processo é o seu. Confira o dono da porta (`lsof -p <pid>`, `cwd`) e o log do processo.
