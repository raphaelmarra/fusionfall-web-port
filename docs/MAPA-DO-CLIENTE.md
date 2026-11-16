# Mapa do cliente original e plano do passo 4

Estudo só de leitura, feito em 2026-11-16, antes de retomar a Fase 1. Objetivo: entender como o cliente beta-20100104 inicia, carrega assets e vai do login ao mundo, e planejar o passo 4 (o jogo real no navegador) com dados medidos.

## Termos

- **Bundle original:** um dos 384 arquivos de `game-assets/beta-20100104/` (`.resourceFile` ou `.unity3d`).
- **Caminho original:** a chave do índice `m_Container` de um bundle original, por exemplo `actor/m.kfm`. O código pede assets por esse caminho.
- **Bundle convertido:** AssetBundle do Unity 6 gerado no editor (ADR-0001).
- **Manifesto:** o `CachingManifest` original. Ele lista os bundles originais por grupo e versão.
- **Modo:** cada tela do jogo (`eGameMode`): 1 Login, 2 Seleção, 3 Criação, 4 Nome, 5 Jogo, 21 Cena do Dexter.

## Origem de cada afirmação

- **[medido]:** saída de um comando nesta sessão.
- **[agente]:** relatório de um agente de leitura, com arquivo e linha. Não foi conferido linha a linha.
- **[não lido]:** ninguém leu. Fica como risco.

## 1. Inicialização

A cena inicial é a de `mainData`. A conversão está em `client/Assets/Convertido/Inicio.unity`.

1. O `GlobalManager.Awake` instancia os gerenciadores em ordem fixa [agente, GlobalManager.cs:73-231]:
   1. AssetLoader, DongLoader e TableContainer (este faz `Resources.Load("guixdtdatas")`);
   2. rede, mundo e música;
   3. os contêineres de NPC, usuário, inventário e missão;
   4. o GameFrame, que instancia os 30 prefabs de modo e chama `Thread.Sleep(1000)` [medido, GameFrame.cs:1034].
2. O evento `(2,0)` cria o modo 1, porque a cena define `iStartGameMode: 1` [agente].
3. O `AssetLoader.Start` espera `HasBaseUrl` e baixa os grupos do manifesto, nesta ordem [agente, AssetLoader.cs:888-1008]:
   1. CharacterCreation;
   2. CharacterSelection;
   3. Tutorial;
   4. FreeZone e FreeZoneComplete, depois que `DongLoader.LoadPosition` liga a zona livre;
   5. PaidZone e PaidZoneComplete, quando a zona paga é ligada.
4. O `CnLoginMode.Start` lê `loginInfo.php` e `rankurl.txt`, e depois `assetInfo.php` [agente]. Só a leitura de `assetInfo.php` libera o AssetLoader.
5. O formulário de login aparece quando `IsReadyFor(CharacterSelection)` e `bLogInput` são verdadeiros. Fora do editor, `bLogInput` liga 3 s depois do início [agente, CnGuiLogin.cs:131-149].

O sistema de eventos funciona assim: `cnEvent(gerente, função, elemento)` vai ao objeto com a tag `GlobalManager`, que repassa ao gerente pelo número [agente, cnEvent.cs:73]. As tabelas `xdtdatas` só carregam depois de `LOGIN_SUCC` [agente].

Não lidos: os `Awake` dos 30 modos (só o de login foi lido); `EffectController.PreloadEffect(832)`; `AssetLoader.PreloadShaders`; as corrotinas `Start` dos contêineres de NPC e de usuário.

## 2. Carregamento de assets

### Três caminhos de carga

| Caminho | API do original | Origem | O que a conversão entrega |
|---|---|---|---|
| Asset por caminho | `AssetLoader.Load`, `RequestLoad`, `RequestImmediateLoad`, `RequestPreload` (cerca de 260 chamadas) [agente] | Bundle original escolhido por `ResourceLocator.LocateWWWResource`, pelo prefixo do caminho ou por `bundle.Contains` [agente, ResourceLocator.cs:75-194] | Um bundle convertido por bundle original, com o mesmo nome de arquivo e os assets nomeados pelo caminho original |
| Tile do mundo | `DongLoader` → `LoadLevelAdditiveAsynchronous("Map_XX_YY")` [agente, DongLoader.cs:168-260] | `Map_XX_YY.unity3d` (cena) e `DongResources_XX_YY.resourceFile` | Bundle de cena com a cena `Map_XX_YY` |
| Resources | `Resources.Load`, 8 chamadas [agente] | `ResourceManager` de `mainData` | Pasta `Assets/Resources` |

O `ResourceManager` original tem 199 entradas [medido]: 168 shaders, 16 splats, 8 de água, 4 de detalhes, `gametips`, `gametips_kor` e `guixdtdatas`. Os nomes `Effects/Effect*` não estão lá. No original, essas chamadas também devolvem nulo.

### O manifesto

O manifesto está em `sharedassets0`, objeto 1375. O `AssetLoader` (objeto 1591) aponta para ele [medido]. Conteúdo [medido]:

| Grupo | Arquivos | Tamanho original | Exemplos |
|---|---|---|---|
| CharacterCreation | 4 | 28 MB | LobbyMusic, CharacterCreation, TableData, CharTexture |
| CharacterSelection | 2 | 17 MB | CharacterSelection, Icons |
| Tutorial | 12 | 43 MB | Effects, Tutorial, NpcTexture e os tiles de 00_00 a 02_02 |
| FreeZone | 4 | 23 MB | FutureMusic, Freearea_shared, FutureNano, FUSound |
| FreeZoneComplete | 58 | 33 MB | 29 tiles com o seu `DongResources` |
| PaidZone | 7 | 122 MB | PastMusic, Nano, World_shared_part1 a 5 |
| PaidZoneComplete | 264 | 198 MB | 132 tiles com o seu `DongResources` |

O manifesto lista 351 dos 384 arquivos [medido]. Ficam fora `main.unity3d` e os 32 tiles de `Map_16_12` a `Map_23_15`. Portanto, o cliente original nunca pede esses 32 tiles.

### O que os bundles do login entregam

Os 6 bundles dos dois primeiros grupos têm 8.149 caminhos originais [medido]:

| Bundle | Caminhos | Tipos |
|---|---|---|
| LobbyMusic | 1 | 1 AudioClip (`bgm/00 main theme.ogg`) |
| CharacterCreation | 599 | 472 AudioClip, 124 Texture2D, 3 GameObject |
| TableData | 4 | 4 MonoBehaviour (tabelas) |
| CharTexture | 3.423 | 3.423 Texture2D |
| CharacterSelection | 1.350 | 1.124 GameObject (`actor/m.kfm`), 219 AudioClip, 2 Texture2D, 5 em outro arquivo |
| Icons | 2.772 | 2.771 Texture2D, 1 em outro arquivo |

Os 692 AudioClips desses bundles são Ogg Vorbis: todos começam com `OggS` [medido]. A conversão do áudio grava os bytes num arquivo `.ogg` e deixa o importador do Unity fazer o resto.

Os caminhos originais estão em minúsculas. O código pede em caixa mista, por exemplo `CharacterCreationAssets/login_screen_bg_16x10.png`.

## 3. Do login ao mundo

1. **Login (modo 1):** envia `REQ_LOGIN` com a versão 1/0/44. Com personagem, vai ao modo 2. Sem personagem, vai ao modo 21, a cena do Dexter [agente, CnLoginMode.cs:670-817].
2. **Seleção (modo 2):** monta o avatar 3D de cada personagem. "Jogar" decide pelos flags [agente, CnCharSelectionMode.cs:549-610]:
   - aparência ausente → modo 3;
   - tutorial ausente → modo 21;
   - senão → espera `IsReadyFor(Tutorial)`, envia `CHAR_SELECT`, depois `SHARD_SELECT`, conecta no shard e envia `REQ_PC_ENTER`.
3. **Nome e criação (modos 21, 4 e 3):** a ordem é nome e depois aparência. As peças do avatar são arquivos `.nif`, montados pelo `ActorSkinCombiner` [agente].
4. **Tutorial:** roda com um servidor virtual dentro do cliente, nos tiles de 00_00 a 02_02. No fim, envia `SAVE_CHAR_TUTOR` e `CHAR_SELECT` pela conexão de login, que fica aberta o tempo todo [agente, cntutorialscript.cs:6321-6360].
5. **Entrada no mundo (modo 5):**
   1. `PC_ENTER_SUCC` cria o avatar (`Actor/m.kfm` ou `Actor/w.kfm`) e chama `DongLoader.LoadPosition` [agente, UserContainer.cs:1407-1477].
   2. Quando os tiles próximos carregam, o cliente envia `LOADING_COMPLETE`.
   3. Sem `LOADING_COMPLETE_SUCC`, o jogador não anda [agente, GameFrame.cs:4639-4643].
6. **Movimento:** envia `MOVE`, `STOP` e `JUMP` a cada 0,3 s ou mais. O `DongLoader` só carrega tiles da mesma zona (tutorial, livre ou paga) [agente].

O servidor local cria a conta no primeiro login (`autocreateaccounts=true`) e desliga o tutorial dos personagens novos (`disablefirstuseflag=true`) [medido, `run/openfusion/config.ini`].

O personagem que já existe no banco local está em X 632032, Y 187177, com `TutorialFlag=1` e `AppearanceFlag=1` [medido]. No cliente, isso dá X 6320 e Z 1872, ou seja o tile 12_03 (grade de 512). Esse tile está na zona livre. "Jogar" com esse personagem vai direto ao `CHAR_SELECT`.

## 4. Achados que mudam o trabalho

1. **A conversão perde os ScriptableObjects soltos.** `sharedassets0` tem 31 ScriptableObjects sem GameObject [medido]. Entre eles estão `CachingManifest`, `GUILanguageXdtTableScript` (`guixdtdatas`), `MusicDataStorage`, `BulletTableScript` e `bsddata`. Nenhum foi gravado como asset. Por isso, `Inicio.unity` guarda `m_AssetBundleManifest: {fileID: 0}`, e o original aponta para o objeto 1375. Causa, corrigida em 2026-11-16 depois de ler o conversor: `PreencheCampos` só adia para o segundo passe os campos de tipo `Component` ou `GameObject` (`ReferenciaDeCena`, S5Tile.cs:637). Um campo de outro tipo de asset vai para `Converte`, que devolve nulo sem contar quando o tipo não é textura, material, malha, fonte, skin ou texto (S5Tile.cs:670). Assim, campos de `ScriptableObject` e de `AudioClip` ficam nulos em silêncio. A primeira versão deste mapa culpava o registro `Origem`; o código mostra que o `CreateInstance` dos objetos soltos registra o objeto, mas nunca é chamado para esses campos.
2. **O `AssetLoader` não carrega dependências.** Os bundles convertidos do mundo dependem de `rec/<origem>`. Hoje só o `CarregadorDeTiles`, ferramenta de teste, carrega essas dependências.
3. **O `DongLoader` carrega tiles por nome de cena.** Os tiles convertidos são prefabs, não cenas.
4. **Não existe pasta `Resources`.** O `TableContainer.Awake` falha sem `guixdtdatas`.

## 5. Decisões técnicas do passo 4

Todas são reversíveis. Cada uma mantém a regra 1 de construção do plano: o código decompilado define o comportamento.

| # | Decisão | Alternativa descartada e motivo |
|---|---|---|
| D1 | Um bundle convertido por bundle original, com o mesmo nome de arquivo. Cada asset recebe o caminho original como nome de carga (`AssetBundleBuild.addressableNames`, primitiva nativa) | Mudar o `ResourceLocator` para outro esquema de nomes: altera o código original |
| D2 | O `WWWCached` (Compat25) carrega as dependências pelo `AssetBundleManifest` do Unity antes de entregar o bundle | Bundles autossuficientes: perdem a deduplicação medida (10.957 usos de textura viraram 4.114) |
| D3 | Cada tile vira um bundle de cena `Map_XX_YY.unity3d` com a cena `Map_XX_YY`, montada do prefab já convertido. O `DongLoader` fica igual | Desviar o `DongLoader` para o `CarregadorDeTiles`: quebra a regra 1 de construção e o portão do `LOADING_COMPLETE` |
| D4 | O conversor grava os ScriptableObjects soltos como assets. A pasta `Assets/Resources` recebe `guixdtdatas`, `gametips` e `gametips_kor`. Os 168 shaders entram no passo 5 | Nenhuma |
| D5 | A página serve arquivos estáticos: `loginInfo.php` com `127.0.0.1:23100`; `assetInfo.php` com a pasta dos bundles; `rankurl.txt` | Um servidor PHP: não há lógica a executar |

Sobre D5: o transporte soma 100 à porta TCP. O padrão do código (23000) levaria ao WebSocket 23100, que é a porta TCP crua do servidor novo. Por isso `loginInfo.php` precisa devolver 23100.

## 6. Plano do passo 4

Cada etapa só começa depois que a anterior passa. Cada etapa grava `tests/bench/2026-11-XX-f1-4x/` com `cenario.md` antes de rodar. A prova é sempre no navegador, contra o OpenFusion local, com o painel do navegador visível.

### 4a — Tela de login original

- **Faz:**
  - D4 (objetos soltos e `Resources`);
  - D1 e D2 para os 6 bundles dos grupos CharacterCreation e CharacterSelection;
  - D5;
  - um build WebGL da cena `Inicio`.
- **Pronto quando:**
  1. O registro do conversor conta 8.149 caminhos originais nos 6 bundles convertidos, com 0 sem asset.
  2. No navegador, os 6 bundles respondem 200.
  3. A captura de tela mostra o fundo `login_screen_bg_16x10` e os campos do formulário.
  4. O console mostra 0 exceções até o formulário aparecer.
  5. O `Inicio.unity` salvo aponta `m_AssetBundleManifest` para um asset com 351 arquivos.
- **Hipóteses que o 4a testa:**
  - `Contains` e `LoadAsset` aceitam o caminho em caixa mista;
  - `Thread.Sleep(1000)` não trava o WebGL além de 1 s;
  - o cache com versão (`UnityWebRequestAssetBundle` com versão) funciona no WebGL;
  - o build grava os nomes dos bundles em minúsculas, e um passo depois do build devolve o nome original.

### 4b — Login e seleção com o personagem existente

- **Faz:** login com a conta local até o modo 2, com o avatar 3D montado de `actor/m.kfm`.
- **Pronto quando:**
  1. O console registra `LOGIN_SUCC` e `CHAR_INFO`.
  2. A captura mostra o avatar na tela de seleção.
  3. O console mostra 0 exceções.

### 4c — Entrada no mundo e movimento

- **Faz:**
  - D1 para os grupos Tutorial e FreeZone. O `AssetLoader` baixa o Tutorial antes da zona livre;
  - D3 para os tiles de FreeZoneComplete e Tutorial;
  - "Jogar" com o personagem existente.
- **Pronto quando:**
  1. O console registra `SHARD_SELECT_SUCC` com a porta 23101, depois `PC_ENTER_SUCC`.
  2. O cliente envia `LOADING_COMPLETE` e recebe `LOADING_COMPLETE_SUCC`.
  3. O avatar anda com o teclado e o servidor recebe `MOVE`. O log do OpenFusion mostra a posição nova.
  4. A captura mostra o tile 12_03 com o avatar.
  5. Ao andar, o `DongLoader` carrega um tile vizinho e descarrega um distante.
- **Hipótese que o 4c testa:** `g_FE_ServerPort` mais a porta escolhida dá 23101.

### 4d — Conta nova: nome e criação de personagem

- **Faz:** cena do Dexter, nome e aparência, com as peças `.nif` e o `ActorSkinCombiner`.
- **Pronto quando:**
  1. Uma conta nova recebe `CHAR_CREATE_SUCC`.
  2. A captura mostra o avatar criado.
  3. O novo personagem entra no mundo pelo caminho do 4c.

### 4e — Tutorial

- **Faz:** o tutorial com o servidor virtual, nos tiles de 00_00 a 02_02.
- **Pronto quando:**
  1. Um personagem com `TutorialFlag=0` termina o tutorial pelo roteiro ou pelo ESC.
  2. O servidor recebe `SAVE_CHAR_TUTOR`, e o personagem entra no mundo.
- **Pré-requisito:** o servidor local desliga o tutorial dos personagens novos. Para testar, um personagem com `TutorialFlag=0` precisa ser preparado sem mudar o OpenFusion. O método fica para o `cenario.md` do 4e.

### Ordem e escopo

- O Marco 1 continua com "passo pelo tutorial". O tutorial fica para o fim só por ordem de execução: o 4c prova o caminho mais curto até o mundo.
- A zona paga (PaidZone, 320 MB) fica fora do passo 4. O personagem de teste está na zona livre.
- O porte dos shaders continua no passo 5. No passo 4, um shader legado sem o porte é aceito.

## 7. Premortem

| Como o passo 4 pode dar errado | Checagem que pega |
|---|---|
| Asset convertido sem o caminho original, e `Load` devolve nulo em silêncio | Critério 4a.1: contagem de caminhos com 0 sem asset |
| Referência perdida ao salvar, como o manifesto | Contar no YAML salvo os campos nulos que o original preenche |
| Dependência não carregada, e o objeto aparece rosa ou vazio | D2 e a captura de tela de cada etapa |
| Bundle com nome em minúsculas, e o pedido HTTP dá 404 | Critério 4a.2: os 6 bundles respondem 200 |
| `GameObject.active` com a semântica de hierarquia nova esconde uma janela | Captura de tela e console a cada etapa |
| Memória do navegador estoura com CharTexture e Icons (6.194 texturas) | Medir a memória no 4a, antes do 4c |
