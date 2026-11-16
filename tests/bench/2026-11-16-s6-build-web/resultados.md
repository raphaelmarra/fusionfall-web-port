# S6a — Resultados (2026-11-16)

**Veredito: PASSOU** (aceito pelo RM em 2026-11-16).

## Montagem

- 9 tiles (`Map_04_04` a `Map_06_06`) convertidos em prefabs nativos por `S6Converte.Converte`: 24 s; 2.669 malhas, 2.276 materiais, 1.788 texturas (DXT), 9 terrenos; 216 MB de assets (`conversao.tsv`). Texturas compartilhadas entre tiles ficaram duplicadas (uma cópia por tile): a corrigir na etapa dos AssetBundles.
- Cena de teste com os 9 prefabs, neblina da zona e a câmera `S6Voo` num percurso fixo de 60 s; sem scripts do jogo.
- Build WebGL (IL2CPP) por `S6Converte.MontaECompila`: 1,0 min, 0 erros, 115 MB (91 MB de dados, 29 MB de WASM, sem compressão). O 1º build falhou por `UnityEditor.AssetDatabase` no código do jogo; corrigido por troca.
- Servido por HTTP local, aberto no navegador embutido (Chromium) no M5 Pro.

## Medições (rodadas com uma variável por vez)

| Rodada | Resolução | Cache | Média | Pior segundo | Pior quadro | Memória | 1º quadro |
|---|---|---|---|---|---|---|---|
| 1 (base) | 3200×1800 (Retina) | frio | 52,8 FPS | 9,0 FPS | 450 ms | 193 MB alocados / 215 reservados | 2,53 s |
| 2 | 1600×900 | quente | **60,0 FPS** | **60,0 FPS** | **25 ms** | 193 / 215 MB | 2,32 s |
| 3 | 3200×1800 (Retina) | quente | 48,6 FPS | 20,6 FPS | 51 ms | 193 / 215 MB | — |

Carga: 18.085 renderizadores e 9 terrenos, sem agrupamento de desenho. 60 FPS é o teto da sincronia de tela.

| Critério | Resultado |
|---|---|
| 1. Build e página sem erro | Passou (só avisos `getInternalformatParameter` do WebGL) |
| 2. ≥ 60 FPS em 1600×900 | Passou na rodada 2 |
| 3. Memória < 2 GB | Passou: 215 MB reservados |
| 4. Tempo até o 1º quadro | 2,3 a 2,5 s (servidor local) |
| 5. Tamanho do build | 115 MB sem compressão |

**Leitura das rodadas:** a rodada 3 separa as causas. As travadas longas da rodada 1 (pior quadro 450 ms) eram de primeira carga (compilação de shader e envio de textura) e caem para 51 ms com o cache quente. A resolução Retina sozinha custa cerca de 20% (4× mais pixels, sem agrupamento de desenho). Para 60 FPS em Retina e sem travada na primeira carga: agrupamento de desenho, aquecimento de shaders e AssetBundles sem texturas duplicadas — trabalho da Fase 1.
