# Mundo em AssetBundles — Resultados parciais (2026-11-16)

**Critérios 1 a 3 passaram. Critérios 4 e 5 inconclusivos: a medição de quadros foi feita com o painel do navegador escondido.**

| Critério | Resultado | Evidência |
|---|---|---|
| 1. 170 tiles convertidos | Passou | `conversao.tsv`; nenhuma exceção; 1,4 GB de assets |
| 2. Sem duplicatas | Passou | 10.957 texturas usadas (soma por tile) → 4.114 assets únicos (`deduplicacao.txt`) |
| 3. AssetBundles | Passou | 443 bundles, 287 MB (LZ4 por blocos); build do jogo de 35 MB, sem o mundo dentro |
| 4. Carga e descarga | Funciona | O carregador abre os tiles em volta da câmera (50 a 180 ms por tile, 5 a 6 bundles cada) e descarrega os que ficam para trás, com contagem de referência por bundle |
| 5. Travadas ao cruzar tiles | Inconclusivo | Segundos de 0,1 a 19 FPS apareceram, mas o navegador informou o painel escondido: a página roda como aba em segundo plano e o navegador desacelera os quadros. O RM também clicou na página durante o teste |

## Correções feitas no caminho

- O build do jogo removia classes do motor usadas só nos bundles (`TerrainLayer`, ID 1953259897): erro "Could not produce class". Corrigido passando o manifesto dos bundles no build (`assetBundleManifestPath`).
- Diagnóstico deixado no teste: `?semterreno=1` desliga os terrenos; quadros acima de 100 ms são registrados com o número de tiles ativos.

## Próxima medição (limpa)

Painel do navegador visível, sem clique durante 90 s: `http://127.0.0.1:23303/index.html?de=Map_04_09&ate=Map_12_09`. Se ainda houver travada ao cruzar tiles, testar primeiro `?semterreno=1` (hipótese: primeira montagem do terreno de 12 camadas).

## Lição

Medida de desempenho no navegador só vale com a página visível e sem interação. Antes de medir, conferir a visibilidade do painel (`tabs_context`).
