# Itens 2, 3 e 5 da fila (2026-11-19)

Build: `derived/webgl-trabalho` (zona livre, lote com runInBackground, executionOrder 1 e PlayerPrefs com Save). Página 23310. Conta `fusionfall-teste3`.

## Critérios (antes de rodar)

| Item | Prova determinística |
|---|---|
| 2 runInBackground | depois de `blur` na janela, o servidor local registra ≥ 1 `P_CL2FE_REP_LIVE_CHECK` deste jogador nos 90 s seguintes e não registra «has left» |
| 3 MY STUFF | captura com o MY STUFF aberto; as três áreas (roupas, inventário, equipados) visíveis; comparada com a captura antiga `tests/bench/2026-11-19-camada-azul/r2-inventario-sem-fundo/captura-02-inventario-antes.png` |
| 5 opções gravadas | `PlayerPrefs` no IndexedDB: depois de mudar Visibility para Near e salvar, `location.reload()`; SETTINGS mostra Near |
