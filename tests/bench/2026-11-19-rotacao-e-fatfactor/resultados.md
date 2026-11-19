# Resultados — rotação de textura e `_FatFactor` (2026-11-19)

Veredito: **PASSOU** nos 6 critérios do `cenario.md` (C6, do skybox, entrou na segunda rodada). A saída completa está em `saida-spike.txt`, e o código do spike está em `spike/`.

## Critérios

| Critério | Resultado | Medida |
|---|---|---|
| C1 controle | PASSOU | Nos 10 shaders, a diferença máxima é 0 com θ = 0, com luz direcional e luz pontual. Com θ = 30, a diferença vai de 79 a 174, então o teste discrimina. |
| C2 estático | PASSOU | O erro máximo é de 0,5 texel nos casos θ = 320° com pivô (0,5; 0,5) e θ = 30° com pivô (0; 0) e offset (0,1; 0,2). Com o sentido contrário, o erro vai a 126 ou 128 texels. Com a ordem contrária, vai a 29,5. |
| C3 curva | PASSOU | A ligação é `Renderer material._MainTex_Rot`. O bloco tem θ = 90,0000, e a curva de Hermite dá 90,0000. O pivô do material fica intacto, e o pixel tem erro de 0,5 texel. |
| C4 `_FatFactor` | PASSOU | A ligação é `Renderer material._FatFactor`, e 9 curvas foram colapsadas. O bloco tem 0,0037688, e a Hermite dá 0,0037687. Os blocos por material estão vazios, então o valor vale para os 2 materiais. Com o índice 3 diferente, o conversor conta 1 perda. |
| C6 skybox | PASSOU | O `RenderFX/Skybox` traduzido tem 6 passes e roda no Unity 6. C6a: com θ = 0 e tint 0,5, as 6 direções dão as mesmas faces e os mesmos pixels do `Skybox/6 Sided` (diferença 0). C6b: `_UpTex` com 180° e 270°, pivô (0; 0) e Repeat bate com a fórmula, com erro de 1 texel. Com o sentido contrário em 270°, o erro vai a 125. C6c: o tint (0,5; 0,589; 0,5) do material original soma 23 no verde, e a conta dá 22,74. O vermelho e o azul ficam sem mudança. |
| C5 tradução | PASSOU | `_MainTex.rotation` → `material._MainTex_Rot`; `[3]._FatFactor` → `material._FatFactor`; `[x]._A` → null. |

Compilação: o código do editor com o patch dá o mesmo conjunto de erros que sem o patch. São 126 erros, todos de tipos do jogo que faltam no projeto descartável. A única diferença é o número das linhas. A cópia compilada tinha também o patch `holograma-e-padrao`.

Outras medidas:
- **Cobertura:** as 206 curvas (166 de rotação e 40 de `_FatFactor`) têm renderer resolvido. Os shaders das 166 curvas estão todos na lista GIRA ou DECLARA.
- **Offset estático:** é 0 nos 170 alvos de rotação e nos 10 materiais com rotação estática.
- **Curvas de rotação:** 159 variam, e 7 são constantes (4 com 0, 2 com 360 e 1 com 99).
- **Ordem com o patch irmão:** o `aplica.py` e o `holograma-e-padrao/aplica.py` dão arquivos iguais nas duas ordens, e cada um roda de novo sem mudança.
- **C4b, informativo:** com `height` e `shape` ligados juntos na camada 100, como no `Update` real, o Unity 6 divide o peso. O resultado é 0,0018844, a metade do valor do `shape` sozinho.

## Não rodou (só compilou)

- O trecho novo do `MaterialDe` e os dois trechos da `AuditoriaHash` não rodaram. Eles rodam na próxima conversão.
- Aceite depois da conversão:
  - «curva de material sem equivalente: _MainTex.rotation» e «[n]._FatFactor» somem.
  - Aparecem «curva por índice de material colapsada: material._FatFactor» e «rotação de textura gravada».
  - «rotação de textura sem propriedade no shader» não aparece.
  - A auditoria de hash não tem divergência nova de clipe.

## Provado

- O spike prova a fórmula declarada no Unity 6, e não que a fórmula é a do 2.5.
- O shader novo é o código que o próprio Unity 6 gera para a função fixa. A geração usa `ShaderUtil.OpenGeneratedFixedFunctionShader`. Com θ = 0, os pixels são iguais aos de hoje.
- Os dados do 2.5 provam que a rotação está em graus: as curvas vão de 0 a 360, 720 e −1440, e a inclinação 270°/s fecha 360° em 1,333 s. O motor do 2.5 não foi lido, porque o binário do player não existe na máquina.
- A ordem em relação à escala não muda nenhum asset: toda escala medida com rotação é 1.

## Hipótese (sem prova; precisa do gabarito visual do RM)

- **Sentido:** R(θ) segue o `glRotatef` sobre o UV.
- **Ordem com o offset:** o shader gira depois do offset. Só as 13 curvas com `offset.y` variável dependem dessa ordem.
- **Shader programável:** a rotação não tinha efeito no 2.5. O ARB do `Skin_FusionEffect` só lê `_MainTex_ST`. Esse shader tem 4 materiais estáticos e 5 alvos de curva.
- **`_FatFactor`:** a ligação é fiel se o renderer combinado tem no máximo 10 materiais. O número vem de `ActorWearSkinTable.skins` e não foi medido. A divisão de peso entre `height` e `shape` (C4b) vem do sistema de animação legado. A hipótese é que o 2.5 faz a mesma divisão.

O sentido e a ordem ficam num só ponto, `RotacaoUV25.cginc`, com `ROT25_SINAL` e `ROT25_DEPOIS_DO_ST`.

## Skybox (segunda rodada)

- O `RenderFX/Skybox` do 2.x é o recurso embutido 104, e o arquivo não existe no projeto. A fonte em `derived/shaders/internos25/RenderFX_Skybox.shader` é uma **reconstrução** do `Skybox.shader` do Unity 2.x. As propriedades conferem com as dos 2 materiais originais.
- O shader instalado (`ShadersOriginais/RenderFX_Skybox.shader`) sai do código que o Unity 6 gera para essa fonte. Ele gira as 6 texturas com `GiraUV25`. Com ele instalado, o `NomeNoUnity6` acha o shader traduzido antes de cair em `Skybox/6 Sided`.
- O gerador do Unity 6 escreve o combine `+-` como soma simples. O tradutor devolve a soma com sinal (A + B − 0,5), que é a definição do manual do ShaderLab.
- A `AuditoriaHash` não muda: o campo `.rot` já compara cada textura que o shader declara. Com o patch, o original dá [180; 0; 0] e [270; 0; 0], e o convertido grava o mesmo. A divergência prevista sai. Essa parte só compilou e roda na próxima auditoria.
- Mudança visível além da rotação: com o mapeamento antigo, o tint multiplicava a cor (verde × 1,18). Com o patch, o tint soma (verde + 0,089), como no 2.x. A escala (1; 2) das faces laterais agora vale, e o `Skybox/6 Sided` a ignorava.
- **Hipótese:** o texto reconstruído (combine `+-` e a ordem dos passes) é o do 2.5. O C6a prova que a ordem dos passes e o UV das faces são os do Unity 6, e não os do 2.5.
