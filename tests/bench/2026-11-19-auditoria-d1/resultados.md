# Auditoria D1 — variantes de shader (2026-11-19)

Pedido: `docs/AUDITORIA.md`, seção 4, item D1. O script lê cada objeto `Shader` dos bundles e dos dados do player. Ele compara as palavras-chave compiladas com as palavras que o jogo liga em execução, com o fonte traduzido e com o fonte original 2.5.

- Script: `tools/auditoria/d1_variantes.py` (UnityPy 1.25, só leitura).
- Código de saída: 1 se há item da classe FALTA. A classe SUSPEITA não muda o código.
- Comando: `.venv/bin/python -I tools/auditoria/d1_variantes.py --json tests/bench/2026-11-19-auditoria-d1/webgl-mem.json --md tests/bench/2026-11-19-auditoria-d1/webgl-mem.md`
- Saídas: `webgl-mem.saida.txt` (resumo), `webgl-mem.md` (lista por grupo), `webgl-mem.json` (dado completo por passe).

## Classes

- **FALTA:** palavra que o jogo liga em execução sem variante compilada. Grupos F1, F3, F4, K, K2, W e P.
- **SUSPEITA:** palavra declarada cujo uso em execução não está provado, ou regra que depende de suposição. Grupos F2, F5, K3 e L.

## Resultado principal: bundles

- `derived/webgl-mem/bundles`: 964 arquivos sem `.manifest`, 964 lidos, 0 erros, 756 com shader.
- 6157 objetos `Shader`, 84 nomes únicos.
- **65 de 84 nomes declaram `FOG_EXP2`. 0 nomes têm variante com `FOG_EXP2`.** São 3848 objetos com FALTA de névoa.
- 74 nomes aparecem em mais de um bundle, com 6073 cópias extras. As cópias de um nome têm os mesmos conjuntos compilados (0 nomes com versões diferentes). Exemplos: `normal_blendSrcalphaInvsrcalpha` em 216 bundles, `Hidden/TerrainEngine/Details/Vertexlit` em 170.

## Player

- O UnityPy leu os dois `.data` de `derived/webgl-ptr/Build/` (`webgl-mem.data` e `webgl-ptr.data`), com 307 objetos e 303 nomes cada.
- 229 de 229 nomes que declaram `FOG_EXP2` têm a variante. O player foi gerado depois do patch de `m_FogStripping` (692e856).
- Quatro nomes têm dois objetos no mesmo player: o interno do Unity e o do projeto. São `Details/BillboardWavingDoublePass`, `Details/Vertexlit`, `Details/WavingDoublePass` e `Particles/Additive`. A assinatura de cada bundle bate com uma das cópias do player.
- Os totais gerais (6771 objetos, 314 nomes) contam o player duas vezes, um por arquivo `.data`.

## Tabela dos grupos

| Classe | Grupo | Nomes | Objetos | Onde |
|---|---|---|---|---|
| FALTA | F1 `FOG_EXP2` declarada sem variante | 65 | 3848 | só bundles |
| FALTA | K2 palavra ligada pelo código, presente no original, ausente no bundle | 1 (`ffWater`) | 171 | bundles e player |
| FALTA | W palavra ligada pelo código sem shader que a declare | 3 palavras | global | — |
| FALTA | F3, F4, K, P | 0 | 0 | — |
| SUSPEITA | F2 `FOG_LINEAR` e `FOG_EXP` sem variante | 65 | 3848 | só bundles |
| SUSPEITA | F5 fonte traduzido com programa e sem névoa | 1 (`shadow`) | 2 | player |
| SUSPEITA | K3 palavra de variante do 2.5 sem equivalente | 6 | 352 | bundles e player |
| SUSPEITA | L lightmap declarada sem variante | 39 | 78 | só player |

Total: 65 nomes e 3850 objetos com FALTA; 106 nomes e 3940 objetos com SUSPEITA.

### F1 — névoa ausente em todo shader dos bundles

- Famílias: `normal_*` (34), `particle_*` (15), `Hidden/TerrainEngine/*` (7), `Skin*` (3), `SkinnedToonShading*` (2), `MiniMapRender`, `ToonShading`, `ffWater` e `fusionStar`.
- O caso já provado sai na lista: `Hidden/TerrainEngine/Splatmap/Lightmap-FirstPass` tem FALTA em 162 bundles de `mundo/`.
- A regra exige `S + FOG_EXP2` para cada conjunto compilado `S`. Exemplo: `Details/Vertexlit` tem `[]`, `[POINT]` e `[SPOT]`, e falta a névoa nos três.
- Os shaders de função fixa declaram `FOG_*` no bundle (medido em `Details/Vertexlit`). Por isso F4 deu 0: a falta deles aparece em F1.
- Os 19 nomes de bundle sem F1 não declaram névoa. São utilitários internos do terreno e das árvores, `Skybox/Procedural` e os 8 `normal_blendOneOne*`. Os 8 têm `Fog {Mode Off}` no original 2.5.

### K2 e W — água

- `Water.cs` liga `WATER_SIMPLE`, `WATER_REFLECTIVE` e `WATER_REFRACTIVE` com `Shader.EnableKeyword`.
- O original `derived/shaders/originais/ffWater.shader` tem uma variante com `Keywords { "WATER_SIMPLE" }`. No fonte traduzido de `client/Assets`, esse subshader está dentro de `/* */`.
- Nenhum shader lido declara `WATER_*`. O efeito disso em execução não está medido.

### F5 — `shadow`

- O original 2.5 é de função fixa, sem `Fog {Mode Off}`. A tradução tem programa sem `multi_compile_fog`. O shader só existe no player.
- A regra lê o original: os `normal_blendOneOne*` e `RenderFX/Skybox` saem da regra, porque o original desliga a névoa.

### K3 — variantes do 2.5 sem equivalente

- `Details/BillboardWavingDoublePass` e `Details/WavingDoublePass`: `INTEL_GMA_X3100_WORKAROUND` (correção de placa de vídeo antiga).
- `Splatmap/Realtime-*` (4 nomes, só no player): variantes de luz do 2.5 (`DIRECTIONAL`, `POINT`, `POINT_COOKIE` e outras).

### L — lightmap

- Os 39 nomes são internos do Unity no player (`Legacy Shaders/*`, a cópia interna de `Details/*`, `Splatmap/Diffuse-*`, `Internal-DeferredShading`). É o descarte automático (`m_LightmapStripping: 0`).
- Nenhum `.cs` fora de `Editor/` usa `LightmapSettings` ou `lightmapIndex`. Os shaders do terreno usam a textura `_LightMap`, sem palavra. Nenhum shader de bundle declara `LIGHTMAP_*`.

## Medido versus suposto

**Medido (leitura dos arquivos):**
- Palavras declaradas por passe (`m_SerializedKeywordStateMask`) e conjuntos compilados (`m_KeywordIndices` de `m_PlayerSubPrograms` e `m_SubPrograms`, todos os estágios). No WebGL o `progFragment` vem vazio e o programa fica no `progVertex`.
- O modo de névoa em execução é `ExponentialSquared` (`QualidadeOriginal.cs:33` e o registro de `tests/bench/2026-11-19-nevoa`).
- Os bundles de `webgl-mem` têm 0 variantes de névoa. O player tem todas.
- `ffWater` não declara `WATER_*` no bundle nem no player.

**Suposto:**
- O uso de `FOG_LINEAR` e `FOG_EXP` em execução. O código só liga `ExponentialSquared`.
- O fonte atual de `client/Assets` é igual ao fonte dos bundles das 06:31.
- F5: o efeito visível da névoa ausente no `shadow`.
- K3 e L: a falta não causa diferença visível.
- A rodada nova corrige F1 e F2. A causa (`m_FogStripping`) está provada, mas o resultado só se mede nos bundles novos.
- A troca de modo da água não funciona no jogo. O D1 mede só a ausência da palavra.

## Limites

- Fonte traduzido: só `client/Assets`. Fonte original: `derived/shaders/originais` e `derived/shaders/internos25` (Skybox reconstruído). As outras pastas de `derived/shaders` e `research/` são cópias e ficam fora.
- 121 nomes lidos não têm fonte em `client/Assets` (internos do Unity). `Hidden/RealcePrevia` (shader de editor) tem fonte e não aparece nos lidos.
- Palavras de execução consideradas: névoa, lightmap, `#pragma multi_compile` do fonte (`POINT`, `SPOT`) e `EnableKeyword` do código (`WATER_*`). `POINT` e `SPOT` têm variante em todo passe que os declara (K = 0).

## Rodada nova (`derived/webgl-completo2/bundles`)

No fim desta auditoria a pasta não existia. Quando a rodada terminar, rode:

```
.venv/bin/python -I tools/auditoria/d1_variantes.py derived/webgl-completo2/bundles --json tests/bench/2026-11-19-auditoria-d1/webgl-completo2.json --md tests/bench/2026-11-19-auditoria-d1/webgl-completo2.md
```

Critério: F1 igual a 0. K2 e W continuam até haver correção da água. Se a pasta tiver menos de 964 arquivos, o resultado é parcial.
