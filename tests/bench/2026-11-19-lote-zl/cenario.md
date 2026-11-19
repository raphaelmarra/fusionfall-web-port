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
