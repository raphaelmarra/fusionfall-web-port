# Entrar no mundo pelo navegador — Resultados (2026-11-16)

**Veredito: PASSOU.**

| Critério | Resultado | Evidência |
|---|---|---|
| 1. Personagem criado | Passou | Console: `SAVE_CHAR_NAME_SUCC: iPC_UID 1, nome Testeqok Webzrbn`, `CHAR_CREATE_SUCC`. Servidor: `Character creation completed`, `Character [1] completed tutorial`, `Selected character [1]` |
| 2. Conexão no shard pela ponte | Passou | `SHARD_SELECT_SUCC: shard 127.0.0.1:23101`; `[FFWS] abrindo ws://127.0.0.1:23201/` |
| 3. `ENTER_SUCC` decifrado | Passou | `PC_ENTER_SUCC: iID 1, posição (632032, 187177, -5500), nome Testeqok Webzrbn`. Servidor: `received P_CL2FE_REQ_PC_ENTER`, `Testeqok Webzrbn [1] has joined!` |
| 4. 5 pacotes depois da chave nova | Passou | `P_FE2CL_REP_PC_TICK` decifrado em sequência |
| 5. `vendor/OpenFusion` intacto | Passou | 0 linhas |

Também fecha o critério 3 da cifra sem vazamento: todo o fluxo rodou com a cifra nova.

## Observação

Depois da entrada, o servidor só manda `PC_TICK`. NPCs, mobs e jogadores em volta chegam depois que o cliente avisa que terminou de carregar (fluxo do jogo original, Marco 1). Build: `S6Converte.MontaECompilaMundo` (35 MB).
