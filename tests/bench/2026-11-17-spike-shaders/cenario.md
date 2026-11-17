# Spike — tradutor de shaders originais para o Unity 6

Escrito antes da execução. Componente determinístico, N = 1.

## Estudo (medido)

- 188 shaders originais com código-fonte guardado no asset (`derived/shaders/originais/`).
- **147 são só função fixa** (`SetTexture`, `combine`, `Lighting`), que o Unity 6 ainda compila. Precisam só de limpeza: cortar os bytes binários depois do último `}`, trocar `RECT` por `2D` e tratar os comandos removidos (`TexGen` em 37, `ColorMaterial` em 39, `!!ATIfs` em 9, `LightMode` antigos).
- **41 têm programa ARB** (terreno 18, pele 12, toon 12, água 2, brilho, cinza). São 16 instruções (MUL, MOV, ADD, MAD, TEX, RSQ, RCP, MAX, MIN, CMP, TXP, FRC, SLT, SGE e as versões _SAT). Os parâmetros de estado são matrizes MVP e modelview, luzes 0 a 3 e luz ambiente.
- Vários passes têm vértice ARB e fragmento de função fixa, mistura que o Unity 5 deixou de aceitar. O tradutor gera o fragmento a partir das regras `combine`.

## Amostra do spike

1. `normal`: função fixa, a família mais usada (108 shaders). Só limpeza.
2. `Hidden/Grayscale Effect`: ARB de vértice e de fragmento. A versão portada à mão é o gabarito.
3. `ToonShading`: vértice ARB, fragmento por `combine` e passe de contorno. É a família dos personagens.

## Passa quando

1. Os 3 shaders gerados compilam no Unity 6 sem erro (`ShaderUtil.ShaderHasError` falso, `isSupported` verdadeiro).
2. O cinza traduzido e o portado à mão produzem a mesma imagem sobre a mesma entrada: diferença máxima de 2/255 por canal.
3. `normal` e `ToonShading` renderizam um modelo convertido (o Dexter) sem a cor rosa de erro. A captura vai junto.

## Se passar

O tradutor roda nos 188 shaders, e o conversor passa a ligar cada material ao shader original traduzido pelo nome.
