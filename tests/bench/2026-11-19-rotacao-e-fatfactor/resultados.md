# Resultados — rotação de textura e `_FatFactor` (2026-11-19)

Veredito: **PASSOU** nos 5 critérios do `cenario.md`. A saída completa está em `saida-spike.txt`, e o código do spike está em `spike/`.

## Critérios

| Critério | Resultado | Medida |
|---|---|---|
| C1 controle | PASSOU | Nos 10 shaders, a diferença máxima é 0 com θ = 0, com luz direcional e luz pontual. Com θ = 30, a diferença vai de 79 a 174, então o teste discrimina. |
| C2 estático | PASSOU | O erro máximo é de 0,5 texel nos casos θ = 320° com pivô (0,5; 0,5) e θ = 30° com pivô (0; 0) e offset (0,1; 0,2). Com o sentido contrário, o erro vai a 126 ou 128 texels. Com a ordem contrária, vai a 29,5. |
| C3 curva | PASSOU | A ligação é `Renderer material._MainTex_Rot`. O bloco tem θ = 90,0000, e a curva de Hermite dá 90,0000. O pivô do material fica intacto, e o pixel tem erro de 0,5 texel. |
| C4 `_FatFactor` | PASSOU | A ligação é `Renderer material._FatFactor`, e 9 curvas foram colapsadas. O bloco tem 0,0037688, e a Hermite dá 0,0037687. Os blocos por material estão vazios, então o valor vale para os 2 materiais. Com o índice 3 diferente, o conversor conta 1 perda. |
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
  - Aparece «rotação de textura sem propriedade no shader» só para os 2 Skybox.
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

## Fora deste patch

- Os 2 Skybox (`_UpTex` com 180° e 270°, pivô (0; 0)) usam `Skybox/6 Sided`, que não gira uma face. O conversor conta esse caso como «rotação de textura sem propriedade no shader». A previsão, ainda sem medida, é que a auditoria de hash mostre 2 divergências de material. Essas 2 divergências quebram o portão de material a 100%, e a decisão sobre elas é do RM.
