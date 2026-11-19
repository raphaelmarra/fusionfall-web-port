# Água (ffWater) e névoa nos shaders traduzidos — pendente

Preparado em 2026-11-19, com a rodada do Unity em andamento. Nada foi escrito em `client/`.
A compilação real no Unity 6 **não está provada**. Ela só se prova no próximo build.

## Como aplicar

1. Pare o Unity (fim da rodada).
2. Rode `python3 -I derived/pendente/shaders/aplica.py`.
3. Abra o editor ou rode o build. Leia o log de compilação dos 8 shaders da lista.

O script é idempotente. Ele confere o SHA-256 de cada arquivo do cliente:

- Se o arquivo é igual ao «antes», o script copia.
- Se o arquivo é igual ao «depois», o script pula.
- Em qualquer outro caso, o script para e não copia nada.

A lista está em `manifesto.json` e sai de `aplica.py --preparar`. A regra é esta: arquivo de `saida/` diferente de `base/` e presente no cliente, mais `manual/shadow.shader`.

## Pastas

| Pasta | Conteúdo |
|---|---|
| `base/` | saída do tradutor ANTES desta mudança (baseline congelado) |
| `saida/` | saída do tradutor DEPOIS desta mudança (`tools/shaders/traduz.py`) |
| `manual/shadow.shader` | shader `shadow` escrito à mão, com névoa |
| `teste-recusa/` | cópia do cliente com `ffWater` alterado: o script parou com «estado inesperado» e não copiou nada (provado) |
| `diff-saida-cliente-lista.txt` | `saida/` bruta contra o cliente (ver «Arquivos que não se copiam») |
| `teste-copia/` | cópia do cliente com `aplica.py` rodado duas vezes (prova de idempotência) |
| `diff-base.txt` | `base/` contra `saida/` |
| `diff-cliente.txt` | cliente atual contra `teste-copia/` (o efeito real da aplicação) |

## O que mudou no tradutor

1. **Névoa por escopo.** Antes, o tradutor lia o `Fog` só dentro do passe. Agora ele segue o estado do ShaderLab: Shader, Category, SubShader e Pass. O `Fog` mais interno vale.
2. **Cor da névoa.** No Unity 6 o comando `Fog { Color }` só vale para função fixa. Se o escopo tem `Fog { Color (r,g,b,a) }`, o programa usa `UNITY_APPLY_FOG_COLOR(i.fogCoord, col, fixed4(r,g,b,a))`.
3. **Fragmento ATIfs.** Um passe com um 2º bloco `Program` em `!!ATIfs1.0` agora vira HLSL. Antes, o bloco ficava no texto e o Unity comentava o subshader inteiro.
4. **Cabeçalho `SetTexture [X] { 2D }`.** A regex agora aceita espaços dentro das chaves.
5. **`Blend AppSrcAdd AppDstAdd`.** O tradutor comenta a linha com o mesmo texto que o atualizador do Unity grava. O arquivo do cliente já tinha esse comentário.

## Arquivos afetados (8)

| Arquivo | Mudança | Evidência no original (`derived/shaders/originais/`) |
|---|---|---|
| `ffWater.shader` | subshader «Radeon 9000» volta a compilar, com névoa e `#pragma multi_compile __ WATER_SIMPLE` | `Keywords { "WATER_SIMPLE" }` e o programa `!!ATIfs1.0` no 2º subshader |
| `Hidden_TerrainEngine_Splatmap_Lightmap-AddPass.shader` | névoa preta | `Fog { Color (0,0,0,0) }` no `Category` |
| `Hidden_TerrainEngine_Splatmap_Vertexlit-AddPass.shader` | névoa preta | `Fog { Color (0,0,0,0) }` no `Category` |
| `Hidden_TerrainEngine_Splatmap_Realtime-AddPass.shader` | névoa preta (3 passes) | `Fog { Color (0,0,0,0) }` no `SubShader` |
| `Hidden_TerrainEngine_Splatmap_Realtime-BlendPass.shader` | névoa preta (3 passes) | idem |
| `Hidden_TerrainEngine_Splatmap_Realtime-UnfilteredPass.shader` | névoa preta (3 passes) | idem |
| `Hidden_TerrainEngine_Splatmap_Realtime-FirstPass.shader` | só o comentário do aviso (`_AddFog`) | `Fog { Color [_AddFog] }` no `SubShader` |
| `shadow.shader` (manual) | `multi_compile_fog` e as 3 macros, cor da cena | o original é função fixa, sem `Fog { Mode Off }` |

O tradutor também muda `Hidden_Glow_Downsample` (agora sem névoa, como o `Fog { Mode Off }` do `Category` original). Esse arquivo não existe em `ShadersOriginais`; o jogo usa `Resources/ShadersPortados/GlowDownsample.shader`, que já está sem névoa. Por isso o `aplica.py` não o copia.

## Arquivos que não se copiam

O diff bruto de `saida/` contra o cliente mostra 3 arquivos que o `aplica.py` NÃO pode copiar:

- `saida/shadow.shader`: tradução automática antiga, sem TexGen (sombra em quadrado preto). A versão certa é `manual/shadow.shader`.
- `Hidden_TerrainEngine_Details_BillboardWavingDoublePass.shader`: perderia o `tangent` (grama some).
- `Hidden_TerrainEngine_Splatmap_Lightmap-FirstPass.shader`: perderia o `Dependency "AddPassShader"`.

## Aceite no próximo build

- O log do Unity não mostra erro nos 8 shaders.
- O `ffWater.shader` importado não tem `#warning Upgrade NOTE`.
- A D1 rodada de novo dá K2 = 0, W com 2 palavras (era 3) e F5 = 0.
- Se o Unity reescrever um arquivo na importação, uma 2ª execução do `aplica.py` para com «estado inesperado». Nesse caso, compare o arquivo e rode `--preparar` de novo.

## A lista de 7 da C1 não bate com o original

Só o `shadow` precisa de névoa. Os outros 6 desligam a névoa no original:

- `RenderFX_Skybox`: `Fog { Mode Off }` em `derived/shaders/internos25/RenderFX_Skybox.shader`, linha 18. Esse arquivo é a fonte reconstruída do shader interno do 2.x, não um original extraído.
- `normal_blendOneOne_zwriteOff`, `normal_blendOneOne_zwriteOff_cullOff` e `normal_blendOneOne_zwriteOff_cullOff_vertexColorAD`: `Fog {Mode Off}`.
- `GlowDownsample` e `GrayscaleEffect` (`Hidden_Glow_Downsample` e `Hidden_Grayscale_Effect` no original): `Fog { Mode Off }`.

A D1 (grupo F5) já apontava só o `shadow`. Acrescentar névoa nos 6 afastaria o jogo do original.

## A matemática da água (ATIfs → HLSL)

Os comentários do próprio fonte confirmam cada linha:

- `bump = bump1 + bump2 - 1`: `r1 = (r0 - 0.5) + (r1 - 0.5)`, com as duas leituras de `_BumpMap` (unidades 0 e 1).
- `fresnel: dot (bump, viewer-pos)`: `r2 = dot(r1.rgb, t2.rgb)`.
- Leitura de `_ReflectiveColor` (unidade 2) na coordenada `(d, d)`. O ARBfp do 1º subshader faz a mesma leitura.
- `fade in reflection`: `r0.rgb = lerp(r2, _HorizonColor, r2.a)` (`LERP d, a, b, c = a·b + (1 − a)·c`); `r0.a = _HorizonColor.a`.

As ondas ficam no programa de vértice já traduzido: `WaveSpeed × _Time.x + posição.xz`, vezes `_WaveScale`. A 1ª coordenada ainda multiplica por (0,4; 0,45); a 2ª usa os componentes `wz`. O original não tem `_WaveOffset`. Esse nome é da água do Unity 3.

## Riscos e limites

- **A água não muda na tela.** O Unity escolhe o 1º subshader que a placa suporta. O 1º subshader (ARBfp, já traduzido em f91bb9a) compila no WebGL 2, então o 2º não desenha. A correção deve fechar o K2 da D1 e tirar `WATER_SIMPLE` da W. Isso é esperado, não medido.
- **`WATER_REFLECTIVE` e `WATER_REFRACTIVE` continuam sem shader.** O original também não as declara (só `WATER_SIMPLE`, no subshader ATIfs). O `Water.cs` liga as duas sem efeito no 2.5 e no porte.
- **`multi_compile __ WATER_SIMPLE`** gera duas variantes com o mesmo código. No 2.5 havia uma variante só, usada com ou sem a palavra.
- **`_AddFog`.** O 2.5 definia esse uniforme internamente; o Unity 6 e o código do jogo não o definem. O `Realtime-FirstPass` continua com a cor da cena (comportamento anterior). Os shaders `Realtime-*` só aparecem no player (D1, K3).
- **Terreno com mais de 4 camadas.** O `Lightmap-AddPass` está em uso (`Dependency "AddPassShader"` no `Lightmap-FirstPass`). Antes, a névoa da cena entrava duas vezes na soma aditiva, e o terreno longe provavelmente ficava mais claro (não medido). Agora a passagem aditiva usa névoa preta, como no 2.5. É a única mudança visível esperada no terreno.
- **Edições manuais fora do tradutor.** O cliente tem `tangent` na `BillboardWavingDoublePass` e `Dependency` no `Lightmap-FirstPass`. O tradutor não gera essas linhas. Copiar `saida/` inteira apagaria as duas. O `aplica.py` só copia a lista do manifesto.
- **Compilação.** As provas sem Unity passaram nos 8 arquivos: chaves balanceadas, `CGPROGRAM`/`ENDCG` pareados, as 4 partes da névoa em cada programa, nenhum `Program "`, `!!ARB`, `!!ATI`, `#warning` ou subshader comentado. A compilação real só se prova no próximo build.
