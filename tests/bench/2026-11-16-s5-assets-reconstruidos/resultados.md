# S5 — Resultados parciais (2026-11-16)

**Critérios 1 e 2 passaram. Os critérios 3 a 7 ainda não rodaram.**

## Montagem

- Leitor: `client/Assets/Plugins/Leitor25/`, copiado sem alteração do OpenFusion-Pocket (commit `1941918`, MIT; origem em `ORIGEM.txt`). Antes de copiar, conferi que ele não faz chamada a arquivo, rede, processo ou carga dinâmica de código.
- Importador de teste: `client/Assets/Editor/S5/S5.cs`, rodado em modo batch com GPU (`-executeMethod S5.Controle` e `S5.Esqueleto`).
- O Unity 2.5 e o Unity 6 usam o mesmo sistema de coordenadas: nenhuma conversão de eixo foi necessária.

## 1. Controle positivo: malha em bind pose

`prints/01-controle-bind-pose.png` e `prints/01-controle-contagens.tsv`. Doze malhas de roupa do bundle `CharacterSelection` (formato comprimido, `m_MeshCompression = 2`). Todas saem sólidas, sem buracos nem triângulos esticados. Os vértices decodificados batem com o número declarado no arquivo nas 12 malhas (ex.: `m_shirt_steampunkcoat` 685 = 685). As malhas aparecem vistas de cima porque o espaço de bind pose do modelo tem o eixo Z para cima (exportação do 3ds Max/Biped).

## 2. Esqueleto e animação

`prints/02-esqueleto-animacao.png` e `prints/02-esqueleto-relatorio.tsv`. A hierarquia de objetos foi recriada a partir dos `Transform` do arquivo; ossos, pesos e bind poses ligados ao `SkinnedMeshRenderer`; clipe original convertido em `AnimationClip` legado e amostrado.

| Peça | Ossos ligados | Clipe | Curvas |
|---|---|---|---|
| `m_shirt_steampunkcoat` | 45 de 45 | `nif-default`, 0,03 s | 406 |
| `m_pants_skwidsquadpants` | 8 de 8 | `nif-default`, 0,03 s | 7 |
| `m_shoes_forestdwellerbooties` | 4 de 4 | `nif-default`, 0,03 s | 414 |
| `back_plumber` | 21 de 21 | `nif-default`, 1,99 s | 83 |

As peças ficam de pé com o esqueleto, sem rasgar a malha. A mochila `back_plumber` anima: os braços mecânicos mudam entre o instante 0 e o meio do clipe. As roupas só têm o clipe de pose (`nif-default`); as animações do avatar (andar, pular) ficam no esqueleto do ator, que junta as peças (`ActorCombiner`), e entram depois.

## Falta

- Texturas e materiais (as texturas das roupas estão em outro bundle, `CharTexture`).
- Critérios 3 a 7: scripts ligados, tile, tile sem descrição de tipos, cena de login, hash.
