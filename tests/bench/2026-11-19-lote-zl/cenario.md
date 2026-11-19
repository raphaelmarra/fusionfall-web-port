# Prova do lote na zona livre (2026-11-19)

Build: `derived/webgl-trabalho` (rodada 163310 + fase incremental 172159), página 23310, conta local do autologin.

## Critérios (antes de rodar)

| Item da fila | Prova determinística |
|---|---|
| 1 e 24 | linha `[sistema]` no console com núcleos entregues ≥ 2 |
| 10 | depois do clique em SETTINGS: 0 `IndexOutOfRangeException` no console; captura com o painel |
| 9 | captura no ponto da água: média do azul na faixa do horizonte maior que a da rodada sem névoa (`tests/bench/2026-11-19-nevoa`: 97) |
| 7 | duas capturas com 2 s de intervalo, câmera parada: fração de pixels alterados na região da água ≥ 3 × a de uma região de controle |
| 4 | `grep -c Thread.Sleep` no código = 0 (já medido pelo `trocas.py`) |

## Resultados

- r1 (conta do autologin): não entrou no mundo. A conta estava salva fora da zona livre; 147 erros 404 de bundles da zona paga. Não serve para o critério.
- r2 (conta `fusionfall-teste3`): `[sistema] nucleos unity=1 entregue=18 memoriaVideo=512 memoria=251`. Com memória 251 MB a regra escolhe GoodQuality (450 m), não a melhor (600 m).
- r2: **regressão.** O shard abriu aos 107 s (antes do lote: 7 s, `tests/bench/2026-11-19-provas-visuais/r1.txt`). Depois do `LOADING_COMPLETE` o cliente não mandou mais nenhum pacote (nenhuma resposta a `LIVE_CHECK`); o servidor local fechou a conexão por tempo limite e o jogo mostrou «Network Close» (`r2/captura-03-settings.png`). 0 `IndexOutOfRangeException`.
- Hipótese principal: a qualidade maior (18 núcleos → 450 m) carrega muito mais mundo e trava a carga. A/B com 1 núcleo pela página (`?nucleos=1`, mesma build): r3-1nucleo.
