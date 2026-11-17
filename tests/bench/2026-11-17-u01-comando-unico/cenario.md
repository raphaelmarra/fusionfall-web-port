# U01 — comando único com auditoria bloqueante (cenário)

Pacote U01 de `docs/CONTRATO.md`. Itens: B30, B34, B35, B36, B37. Tipo: determinístico. Portão: P1.

## O que muda

- `scripts/migrar.sh [perfil] [fases]` roda uma rodada no Unity (`Migracao.Rodada`) com as fases `tiles, bundles, auditoria, amostra, build`, nesta ordem.
- Cada rodada grava numa pasta própria `tests/bench/<data>-rodada-<hora>/`: `fases.tsv` (fase, segundos, resultado), `auditoria-tiles.tsv`, `auditoria-resumo.txt`, `amostra.txt`, `conversao-*.txt`. O log do Unity vai para `derived/logs/`.
- A auditoria compara original e convertido nos 170 tiles: renderizadores, slots de material nulos, malhas nulas, componentes por classe (colisores, Rigidbody, Animation, pele, áudio, luz), malhas de colisor e de pele nulas, clipes, scripts por nome de classe. Divergência acima de zero falha a rodada e pula o build.
- O build de trabalho sai em `derived/webgl-trabalho/`; o build do RM (`derived/webgl-login/`) não muda.
- A fase de tiles converte sempre os 170 tiles; `S5_TILES` faz a rodada falhar (regra 2 do contrato).

## Critérios de pronto

| # | Critério | Prova |
|---|---|---|
| 1 | O script recusa rodar com outro Unity aberto (código 3) | rodar com um Unity aberto, ou ler o teste no script |
| 2 | Uma rodada `auditoria,amostra,build` no estado atual: a auditoria acha as divergências conhecidas (slots nulos 44.989; scripts 0 de ~35.879; colisores de malha 825 de 59.530) e o código de saída é 1 | `fases.tsv` e `auditoria-resumo.txt` |
| 3 | O build não roda quando a auditoria falha | `fases.tsv`: build "pulada" |
| 4 | O validador por amostragem roda sem exceção | `amostra.txt` com RESULTADO |
| 5 | Nenhuma outra pasta de `tests/bench/` muda na rodada | `git status tests/bench` |
| 6 | A rodada com `S5_TILES` definido falha antes de converter | código de saída e mensagem |
