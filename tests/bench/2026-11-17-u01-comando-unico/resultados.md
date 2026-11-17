# U01 — comando único com auditoria bloqueante (resultados)

Veredito: **PASSOU** nos 6 critérios do `cenario.md`. O portão P1 está ligado e bloqueia o estado atual, como esperado.

| # | Critério | Resultado | Prova |
|---|---|---|---|
| 1 | Recusa com outro Unity aberto (código 3) | PASSOU | Duas chamadas ao mesmo tempo: uma rodou, a outra saiu com "outro Unity está aberto; a rodada não começa (CONTRATO, regra 1)" e código 3 |
| 2 | A auditoria acha as divergências conhecidas e sai com código 1 | PASSOU | `rodada-145739` e `rodada-145839`: divergência total 232.211 nas duas (determinística); slots nulos 44.989; malhas nulas 44.651; MeshCollider 825 de 59.530; Animation 256 de 17.801; clipes 0 de 17.801; scripts 0 de 36.049; terreno 170 de 170 |
| 3 | O build não roda quando o portão falha | PASSOU | `rodada-145544/fases.tsv`: "build 0 pulada: portão P1 falhou" |
| 4 | O validador por amostragem roda sem exceção | PASSOU | `rodada-145544/amostra.txt`: "RESULTADO: 123 de 150"; as 27 divergências são o item novo A30 |
| 5 | Nenhuma outra bancada muda | PASSOU | As 3 bancadas antigas alteradas no git têm data entre 11:41 e 12:43, antes das rodadas (14:55 em diante). A cena inicial passou a gravar o relatório na pasta da rodada (B36) |
| 6 | `S5_TILES` faz a rodada falhar antes de converter | PASSOU | `rodada-145812`: código 2, "conversão parcial de tiles proibida (CONTRATO, regra 2)"; `Map_12_03.prefab` com a data antiga (11:41:07) |

## Achados

- **A30 (novo):** o nome da textura convertida segue o caminho do arquivo (minúsculas e sufixo `.asset`), não o nome original. Entrou no U05 pela emenda E1 do contrato.
- **Defeito do auditor corrigido na rodada:** o script de terreno do 2.x fica nos recursos internos do motor e não tem nome resolvível; a auditoria passou a reconhecer o terreno pelo campo `m_TerrainData` (170 = 170).
- **Risco do teste de recusa:** o `pgrep` do script também acha outro `pgrep` com o mesmo texto. O efeito é só recusar a mais (lado seguro).

## Tempos

Auditoria dos 170 tiles: 16 a 18 s. Amostragem: 12 s. Abertura do Unity: cerca de 1 min por rodada.

## Uso

```
scripts/migrar.sh [perfil] [fases]
```
Perfil padrão `zona-livre` (`scripts/migracao/zona-livre.env`); fases padrão `tiles,bundles,auditoria,amostra,build`. Relatório em `tests/bench/<data>-rodada-<hora>/`; log do Unity em `derived/logs/`.
