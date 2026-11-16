# Fase 1, passo 4a — spike: bundle por caminho original no navegador

Escrito antes da execução. Componente determinístico, N = 1. O RM pediu um spike pequeno antes de escalar o 4a para os 6 bundles e 8.149 caminhos.

## Pergunta

O mecanismo das decisões D1, D2 e D4 (`docs/MAPA-DO-CLIENTE.md`) funciona no navegador, pela API que o código original usa?

## Montagem

- **Conversor (editor, batch):** lê o `m_Container` de `CharacterCreation.resourceFile` e converte 3 caminhos originais:
  - `charactercreationassets/login_screen_bg_16x10.png` (Texture2D);
  - um AudioClip (o primeiro de `cc sound/`), gravado como `.ogg`;
  - `mob/npc_computress.kfm` (GameObject, gravado como prefab).
- **Bundles:** `CharacterCreation.resourceFile` com os 3 assets. Cada asset recebe o caminho original como nome de carga (`addressableNames`). Malhas, materiais e texturas do prefab vão para um segundo bundle (`rec/charactercreation`), para forçar uma dependência.
- **Compat (D2):** o `WWWCached` carrega as dependências pelo `AssetBundleManifest` antes de entregar o bundle.
- **D4 no editor:** o `CachingManifest` original (objeto 1375 de `sharedassets0`) vira asset.
- **Cena de teste WebGL:** usa só a API do original: `new WWWCached(url, versão)`, `.assetBundle`, `bundle.Contains(caminho)` e `bundle.Load(caminho, tipo)`. Os caminhos vão em caixa mista, como no código original. Também chama `Thread.Sleep(1000)`, como o `GameFrame.Awake`.

## Passa quando

1. O conversor lê 599 caminhos no `m_Container` (mesma contagem do Python) e grava os 3 assets.
2. O asset do `CachingManifest`, lido de volta do disco, tem 7 grupos e 351 arquivos.
3. No navegador, `CharacterCreation.resourceFile` (nome original, com maiúsculas) responde 200.
4. `Contains("CharacterCreationAssets/login_screen_bg_16x10.png")` devolve verdadeiro.
5. A textura carrega com a mesma largura e altura do original.
6. O AudioClip carrega com duração maior que 0 e mesma duração do original, com tolerância de 0,05 s.
7. O prefab instancia, e cada renderizador tem material com textura (a dependência carregou).
8. A captura de tela mostra o fundo e o modelo da Computress.
9. `Thread.Sleep(1000)` termina sem exceção, entre 0,9 s e 1,5 s.
10. Ao recarregar a página, `Caching.IsVersionCached` devolve verdadeiro para o bundle (cache por versão no WebGL).
11. O console mostra 0 exceções.

## Se falhar

- Caixa do nome de carga (4): o Compat normaliza o caminho para minúsculas antes de `Contains` e `LoadAsset`.
- Cache por versão (10): registrar como lacuna; não bloqueia o 4a, só a segunda carga.
- Dependência (7): voltar à alternativa de bundle autossuficiente e medir o tamanho.
