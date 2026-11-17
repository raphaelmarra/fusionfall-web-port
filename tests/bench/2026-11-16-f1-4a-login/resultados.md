# Resultados — passo 4a (tela de login original)

Build de desenvolvimento em `derived/webgl-login`, servida em `http://127.0.0.1:23305/`. Registro do motor: `conversao.txt`. Estudo prévio: `estudo.md`.

## Veredito por critério

| # | Critério | Resultado | Evidência |
|---|---|---|---|
| 1 | 8.149 caminhos, 0 sem asset | PASSOU | `CRITÉRIO 1: 8149 caminhos, 8149 com asset, 0 sem asset` (6.321 texturas, 697 áudios, 1.127 modelos, 4 tabelas) |
| 2 | 6 bundles com resposta 200 | PASSOU, com nome em minúsculas | Log do servidor: 200 para `charactercreation`, `characterselection`, `chartexture`, `icons`, `lobbymusic` e `tabledata` (`.resourcefile`), mais `bundles/bundles` e 4 dependências `rec/`. O `WWWCached` pede sempre o nome em minúsculas, que é o nome que o build grava |
| 3 | Fundo e formulário na captura | PARCIAL | `primeira-tela.jpg`: a arte original do login aparece, mas ampliada e deslocada, e o formulário não aparece |
| 4 | 0 exceções até o formulário | FALHOU | `ArgumentNullException: shader` a cada quadro, vinda do `GlowEffect` (causa abaixo) |
| 5 | Manifesto com 351 arquivos | PASSOU | `CRITÉRIO 5 (valores): 351 nomes de arquivo preenchidos, 351 versões maiores que 0`. Conta só o bloco do manifesto e só valores preenchidos |

## Causas achadas e corrigidas nesta execução

1. **`null function` na inicialização:** os 90 GameObjects do `sharedassets0` são salvos inativos. O prefab do `GameFrame` nascia inativo, o `Awake` não rodava e o `GlobalManager` chamava uma tabela de eventos vazia. A build de desenvolvimento deu os nomes das funções. Regra nova no conversor: só arquivo de cena usa o flag de ativo.
2. **URL relativa vira domínio no Unity 6:** lido no `WebRequestUtils.MakeInitialUrl` decompilado. Os 5 literais passaram a `./nome.ext`. Prova: `assetInfo.php`, `loginInfo.php`, `local.php` e `rankurl.txt` responderam 200.
3. **Classe serializável aninhada:** o conversor não tratava esse caso. Isso esvaziava o manifesto, o `guixdtdatas` e as tabelas. Agora são 62.749 objetos convertidos, o `xdtdatas` tem 21,8 MB e o `guixdtdatas` tem 556 entradas.

## Causas achadas e ainda abertas

1. **`ArgumentNullException: shader` a cada quadro.**
   - Na cena, o `GlowEffect` está ligado com `downsampleShader` nulo, porque o conversor não converte campos `Shader`.
   - O `GlowEffect.Start` se desliga nesse caso, mas o `cnPlayerCamera.SetupRenderOptions` (cnPlayerCamera.cs:156) liga o brilho de novo.
   - O `OnRenderImage` faz `new Material(null)` a cada quadro.
   - O brilho precisa de 4 shaders: o de downsample e 3 escritos em ShaderLab no próprio `GlowEffect.cs`. Isso começa o passo 5.
2. **Arte ampliada e formulário ausente.** Não estudado ainda. O próximo estudo lê como o `CnGuiLogin.OnGUI` calcula a área de desenho e como o jogo define a resolução (`Setting resolution 1024 768`).
3. **Grupo Tutorial com 404.** Os 12 arquivos ainda não foram convertidos, e 9 deles são tiles de cena (decisão D3). Depois do formulário, o `AssetLoader` tenta cada um 20 vezes e abre a janela "Could not load all assets.", como o estudo previa.

## Estudo da escala e do formulário (depois do primeiro resultado)

- **Medido na página:** o buffer do canvas tem 1024×768, como o jogo pede (`cnOption.Apply` → `Screen.SetResolution(1024, 768)`). O CSS do canvas fica em 1600×900, porque o S6 gravou `defaultWebScreenWidth = 1600` no projeto. O painel do navegador mostrava 512×331 pixels, só o canto do canvas. O "zoom" era da página, não do jogo.
- **Com o CSS ajustado à janela** (`tela-de-login.jpg`), aparece a tela de login original completa: arte, logo, janela de login, dois campos e botões. O critério 3 passa em conteúdo. A correção definitiva é a página usar 1024×768, a resolução que o jogo pede.
- **"Could not load all assets." sobre os rótulos:** é a janela de erro do `AssetLoader` (AssetLoader.cs:2125), aberta porque o grupo Tutorial dá 404. Some quando o grupo Tutorial existir no servidor.
