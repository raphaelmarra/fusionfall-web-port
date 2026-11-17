# U02 — conversor dos tiles idempotente (resultados)

Veredito: **PASSOU** nos 5 critérios do `cenario.md`. A rodada ainda falha no portão P1 só pelos scripts dos tiles (35.879), que são o pacote U04.

| # | Critério | Resultado | Prova |
|---|---|---|---|
| 1 | Slots nulos, malhas nulas, malha de colisor nula e malha de pele nula = 0 | PASSOU | `rodada-150103/auditoria-resumo.txt`: 0, 0, 0, 0 (antes: 44.989, 44.651, 823, 28) |
| 2 | Componentes iguais ao original; clipes 17.801 | PASSOU | MeshCollider 59.530/59.530; SphereCollider 4.367/4.367; Rigidbody 1.533/1.533; Animation 17.801/17.801; SkinnedMeshRenderer 5.940/5.940; MeshFilter 211.172/211.172; clipes 17.801/17.801; terreno e TerrainCollider 170/170 |
| 3 | Duas rodadas seguidas dão a mesma auditoria | PASSOU | `diff` de `rodada-150103` e `rodada-150658`: auditorias iguais; `conversao.tsv` igual sem a coluna de tempo |
| 4 | Versão do conversor gravada e conferida | PASSOU | `versao_conversor bb187dccb8bc = bb187dccb8bc`, divergência 0 |
| 5 | O método antigo recusa `S5_TILES` | PASSOU | `ConverteMundo.Converte` com `S5_TILES=Map_12_03`: código 1, "conversão parcial de tiles proibida (CONTRATO, regra 2)"; `Map_12_03.prefab` manteve a data 15:10:32 |

## Números

- Divergência total da auditoria: 232.211 (U01) → **35.879**, todos scripts dos tiles.
- Conversão dos 170 tiles: 308 s e 321 s (antes, sem gravar colisores e clipes: 134 s).
- Prova no navegador: ainda não. Os bundles e o build não foram refeitos neste pacote; o portão P1 bloqueia o build até o U04.
