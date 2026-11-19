# Spike — rotação de textura e `_FatFactor` (2026-11-19)

Escrito antes de rodar. Projeto descartável: `scratchpad/spike-rotacao/proj` (Unity 6000.3.28f1, batch).

## Dado medido no original (antes do spike)

- Varredura: `scratchpad/spike-rotacao/varre.py` e `alvos.py` (leitor `tools/varredura/original/le25.py`).
- `UnityTexEnv` tem `m_Texture`, `m_Scale`, `m_Offset`, `m_Pivot`, `m_Rotation`.
- 10 materiais com rotação estática diferente de 0. Toda escala desses materiais é 1, e todo offset é 0.
- 166 curvas `_MainTex.rotation` (classe 21), todas no clipe `nif-default`. Valores 0→360, 0→720, 0→-1440: grau.
- As curvas caem em 170 renderers com 1 material cada, em 11 shaders. 10 desses shaders são de função fixa.
- 13 das curvas têm junto uma curva `_MainTex.offset.y` que varia. Nenhuma tem curva de escala.
- 40 curvas `[n]._FatFactor` (n de 0 a 9), caminho vazio, nos clipes `height` e `shape` de `m` e `w`. As 10 por índice são iguais.

## Fórmula declarada (hipótese sobre o 2.5, fixada num só ponto do shader)

`uv1 = uv * escala + offset` (o `_MainTex_ST` atual). Depois, `uv2 = pivô + R(θ) · (uv1 − pivô)`, com θ em graus e
`R(θ) = [[cos θ, −sin θ], [sin θ, cos θ]]` (sentido do `glRotatef` sobre a matriz de textura).

## Critérios

1. **C1 controle:** com θ = 0, o shader novo dá os mesmos pixels que o shader atual de função fixa, com luz direcional
   e luz pontual na cena, nos 10 shaders de função fixa. Tolerância: diferença máxima de 1/255 por canal.
2. **C2 estático:** material com textura que codifica o UV na cor (R = u, G = v, ponto, Repeat). Casos: θ = 320° com
   pivô (0,5; 0,5); θ = 30° com pivô (0; 0) e offset (0,1; 0,2). O UV lido do pixel bate com a fórmula calculada na CPU,
   com erro máximo de 2/255, fora das costuras da repetição.
3. **C3 curva:** clipe legado com a curva `_MainTex.rotation` (0→360 em 1,333 s) ligada pela tradução do conversor.
   Depois de `SampleAnimation` em t = 0,3333 s, o bloco de propriedades tem θ = 90 (±0,01). O pivô do material fica
   intacto, e o pixel bate com a fórmula para 90°.
4. **C4 `_FatFactor`:** renderer com pele e 2 materiais. As 10 curvas `[n]._FatFactor` viram uma ligação
   `material._FatFactor`. Na sequência do `ActorSkinCombiner` (estado ligado, `normalizedTime` = 0,25, camada 100,
   peso 1, `Sample()`, estado desligado), o bloco tem o valor da curva em 0,25 s.
5. **C5 leitura de volta do conversor:** a `PropriedadeDeMaterial` nova traduz `_MainTex.rotation` e `[3]._FatFactor`.

6. **C6 skybox** (acrescentado na segunda rodada, junto com o código do spike e antes de rodar): o `RenderFX/Skybox`
   traduzido dá, com θ = 0 e tint 0,5, os mesmos pixels do `Skybox/6 Sided` nas 6 direções. `_UpTex` com 180° e 270°,
   pivô (0; 0) e Repeat bate com a fórmula, com erro de até 2,5 texels. O tint do material original soma
   (tint − 0,5) em cada canal, com erro de até 1/255.

## Veredito

- PASSOU: os 5 critérios passam. O patch fica pronto para aplicar com o Unity fechado.
- FALHOU: algum critério falha. A falha vai para `resultados.md` com a causa medida.

## O que o spike NÃO prova

O spike prova a fórmula declarada no Unity 6. Ele não prova que a fórmula é a do 2.5: sinal, ordem com o offset e
efeito em shader programável ficam como hipótese até um gabarito visual do RM.
