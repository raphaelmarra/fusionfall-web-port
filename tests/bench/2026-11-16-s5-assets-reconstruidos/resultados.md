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

## 4. Tile Map_11_09 (em andamento, 2026-11-16)

`S5.Tile` montou o tile inteiro: 1.763 objetos, 739 malhas, 62 materiais, 51 texturas, terreno 129×129 com 12 camadas, 34 scripts e o script de cor da zona; nenhum arquivo externo faltando; 2 texturas não resolvidas. O print `prints/04-Map_11_09-geral.png` saiu só com a silhueta: a neblina cobriu tudo, porque o `fogDepth` da zona vale 0,76 e eu usei esse valor como distância. Próximo passo: descobrir no código original (`DongColorSetup`) a unidade do `fogDepth` e repetir o print.

### Correção da neblina e prévia A/B (2026-11-16)

- A unidade do `fogDepth` saiu do código original (`cnPlayerCamera.cs`): neblina exponencial com densidade `max(0,5; fogDepth) × 0,01`; cor da neblina = metade zona, metade branco; o céu recebe a cor da neblina; `lightColor` vai para o filtro do glow. Em `Map_11_09`: densidade 0,0076.
- Prints novos: `04-Map_11_09-geral-sem-neblina.png` (visão geral, neblina desligada só para enxergar o tile), `04-Map_11_09-medio.png` e `-perto.png` (com a neblina original).
- O tile aparece: relevo, penhascos, árvores mortas, rochas, cabos e neblina rosada (provável zona infectada).
- **Suspeita aberta:** o chão azul com padrão de "escamas" pode ser o chão real da zona ou camadas do terreno trocadas (ordem dos canais ou eixo transposto do alfa). Precisa de gabarito do RM ou de comparação com um tile de zona comum.
- **Prévia A/B** (`04-Map_11_09-AB-original.png` × `-AB-melhorado.png`): sombra suave, antialiasing 8x e filtro anisotrópico sobre materiais provisórios mudam pouco a imagem. Conclusão: o ganho visual da Fase 3 depende dos shaders portados, do URP (oclusão, bloom, correção de cor) e do terreno certo; esta prévia não representa o modo melhorado.
- Ainda não aplicados: lightmap do terreno, shaders originais (21 famílias), lightmaps de objetos.

### Chão do terreno: causa achada e corrigida (2026-11-16)

O chão azul era defeito meu, em duas partes:

1. **Mistura das camadas.** O Unity 2.5 pinta as camadas do terreno em ordem, cada uma sobre a anterior com o próprio alfa (alfas não somam 1), e camadas com a textura vazia 4×4 não pesam. A regra foi lida no `TerrainBuilder` do OpenFusion-Pocket e aplicada: `w_i = a_i × prod(1 − a_j, j > i)`, `w_0` = o que sobra.
2. **Resolução dupla da referência.** O importador resolvia a referência da camada no arquivo do terreno e depois a resolvia de novo a partir do arquivo de destino, o que pulava para o bundle `Effects`. Por isso as camadas eram texturas de golpe (`T_swan_sk2_shockwave`, `attack_hit_06`). Agora resolve uma vez, a partir do arquivo do terreno: `Map_11_09` usa `WD_WLDC_canyontile_*` e `Map_05_05` usa `Tile_grass_01`, `WD_natureTile_*`, `Tile_Road_Basic_02`.

Controle: a depuração listou o nome do objeto de cada camada em cada um dos 5 arquivos externos; só o externo 2 (`World_shared_part4`) tinha texturas de chão, e era o certo pela regra `FileID − 1`.

Prints: `04-Map_05_05-geral-sem-neblina.png` (parque com grama, morros, ruas), `04-Map_11_09-medio.png` (cânion de rocha clara).

Diferenças ainda abertas: lightmap do terreno não aplicado (chão claro demais); manchas brancas em caminhos de `Map_05_05` (camada a investigar).

### Terreno: shader difuso, lightmap e manchas brancas (2026-11-16)

- O shader padrão do terreno (Unity 6) lê o alfa da textura como brilho especular; trocado pelo `Nature/Terrain/Diffuse`, que ignora o alfa como o Unity 2.5. A grama e a rocha ganharam cor natural (prints `04-Map_05_05-*` e `04-Map_11_09-*` regenerados nesse modo).
- **Lightmap do terreno: pendente.** Aplicado pelo caminho de lightmap do Unity, estourou o tile em branco: o alvo WebGL usa codificação de alta faixa, e a API para forçar a codificação baixa não é pública. Vai para o shader de terreno próprio (Fase 1), que multiplica as camadas pelo lightmap — o OpenFusion-Pocket faz isso no `OpenFusion/TerrainBaked`.
- **Manchas brancas: pendente, com causa provável.** Não é decodificação (as 12 camadas são DXT1, mesmo caminho) nem textura branca (a mais clara tem média 151/255). As manchas têm a forma da máscara de uma camada: hipótese de falha nos passes adicionais do shader legado com mais de 4 camadas. Resolve no mesmo shader de terreno próprio.

# S5 — Fechamento (2026-11-16)

| # | Critério | Veredito | Evidência |
|---|---|---|---|
| 1 | Controle positivo (bind pose) | PASSOU | 12 malhas sólidas; vértices = arquivo nas 12 |
| 2 | Esqueleto e animação | PASSOU | 45/45 ossos ligados; clipe da mochila anima sem rasgar |
| 3 | Scripts ligados com campos | PASSOU | `Map_05_05`: 740 de 741 componentes ligados às classes recompiladas; 2.765 campos salvos = 2.369 preenchidos + 396 referências de cena (segundo passe pendente). O único sem classe é o `Terrain` interno do motor, montado à parte. `mainData`: 8 de 8 |
| 4 | Tile com terreno, objetos, texturas e cor da zona | PASSOU COM RESSALVAS | `Map_05_05` e `Map_11_09` montados; neblina pela fórmula do `cnPlayerCamera`. Ressalvas: lightmap do terreno e manchas brancas ficam para o shader de terreno próprio; shaders ainda provisórios |
| 5 | Tile sem descrição de tipos | ESTRUTURA PASSOU; CONTEÚDO AUSENTE | `Map_16_12` abre com tipos do motor emprestados de tiles doadores (71 objetos). Os 32 tiles sem descrição de tipos são exatamente os 32 que apontam para 36 bundles que não existem nos arquivos da beta-20100104 (ex.: `customassetbundle-13c673…` em 32 tiles). Pendência do RM |
| 6 | Cena inicial (`mainData` + `sharedassets0`) | PASSOU | 5 objetos, 8 scripts ligados (`GlobalManager`, `cnPlayerCamera`, `GlowEffect`…). A tela de login é OnGUI em tempo de execução: entra no Marco 1 |
| 7 | Hash contra implementação independente | PASSOU (texturas) | 40 texturas de `CharTexture` (DXT1/DXT5): SHA-256 dos pixels lidos de volta do Unity idêntico ao do `texture2ddecoder`, diferença 0 em todos os pixels. Malhas: contagem de vértices igual ao arquivo; sem segunda implementação para os vértices comprimidos (o UnityPy não decodifica `m_MeshCompression = 2`) |

## Decisão que sai daqui

Proposta em `docs/adr/0001-converter-assets-fora-do-jogo.md`: converter os assets fora do jogo, no editor, para assets nativos do Unity 6.
