# Resultados — tradutor de shaders

## Spike (3 shaders)

| Critério | Resultado |
|---|---|
| 1. Compilam no Unity 6 | PASSOU: `normal`, `ToonShading` e o cinza traduzido, com 0 erros e suportados |
| 2. Cinza traduzido igual ao portado à mão | PASSOU: diferença máxima 0/255 |
| 3. Modelo sem rosa de erro | PASSOU: 0 pixels rosa com `normal` e com `ToonShading`. A captura do toon mostra a rampa e o contorno |

Defeitos achados no spike e corrigidos como regra:
- instruções com dígito (`DP3` e `DP4`);
- tipo de textura apagado pela limpeza de `RECT`;
- regra `SetTexture` comentada lida como estágio;
- variável `col` declarada duas vezes.

## Escala

- **Tradução:** 188 de 188 shaders traduzidos, sem erro. As aproximações ficam registradas no cabeçalho de cada arquivo: `TexGen` em 37, atenuação de luz em 8, primeira variante de terreno em 4.
- **Instalação:** 168 shaders em `Assets/ShadersOriginais`. Ficaram fora 2, já portados à mão (brilho e cinza), e 18 de terreno (`Hidden/TerrainEngine/*`), que substituiriam o terreno interno do Unity e são item próprio do M3.
- **Compilação:** a primeira rodada teve 164 ok e 4 erros de `_Time` redeclarado, corrigidos pela regra das variáveis embutidas. A segunda rodada teve **168 ok, 0 erros e 0 avisos**.
- **Conversor:** o material passa a usar o shader original pelo nome, com todas as propriedades salvas. Na amostra do tile 12_03, **219 de 219 materiais** apontam para shaders originais e 0 para aproximação do Unity.
- **Falta:** a prova no navegador, que vem no comando único com a reconversão dos 170 tiles e dos 351 arquivos.
