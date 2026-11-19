# Pipeline otimizado: bundle de shaders e fase incremental (2026-11-19)

Pedido do RM: cada correção de shader ou de conversor provada em minutos, não em 3,5 h.

## Critério (antes de rodar)

- D1 nos bundles: cada shader de `Assets/ShadersOriginais` uma vez só (no bundle `shaders`); 0 falta de `FOG_EXP2`; `WATER_SIMPLE` declarado.
- Auditoria `hash` e `cena` com 0 divergências.
- Fase `shaders,build` depois de mudar um shader: tempo medido.

## Resultado da rodada da zona livre (tests/bench/2026-11-19-rodada-163310)

- Fases: tiles 435 s, bundles 2.080 s, terreno 5 s, auditoria 19 s, hash 86 s, cena 42 s, amostra 11 s, build 45 s. Todas ok.
- Bundle `shaders`: 449 KB; 206 bundles, 565 MB.
- D1 (`d1-zl.md`, `d1-zl.json`): bundles com 178 de 178 nomes com a variante `FOG_EXP2` (antes: 65 sem); player com 230 de 230. 0 FALTA de névoa.
- Água: `WATER_SIMPLE` declarado. `WATER_REFLECTIVE` e `WATER_REFRACTIVE` sem shader, como no original (o `ffWater` do 2.5 só declara `WATER_SIMPLE`).
- Cópias repetidas: 12 nomes e 444 cópias extras (antes: 74 nomes e 6.073). As restantes são shaders internos do Unity fora de `Assets/ShadersOriginais`.

## Fase incremental (correção de shader)

- Mudança: uma linha no `ffWater.shader`; comando `FF_SAIDA=derived/webgl-trabalho scripts/migrar.sh zona-livre shaders,build`.
- 1ª tentativa (rodada 172007): `BuildAssetBundles` em 6 s, mas o portão acusou 183 dependências: a lista de permitidas só existia dentro da conversão.
- Correção: a lista de permitidas vai para `bundles-permitidas.tsv` na rodada completa; sem o arquivo, a fase calcula a lista só pelo índice original, sem converter.
- 2ª tentativa (rodada 172159): fase `shaders` 14 s (BuildAssetBundles 5 s), `build` 10 s, comando inteiro 32 s; 0 dependências fora do original; 206 bundles, 565 MB.
- Antes: corrigir um shader exigia a rodada inteira (zona livre ~45 min; completo ~3,5 h), porque cada bundle levava a sua cópia do shader.
