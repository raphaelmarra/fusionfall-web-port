# Estudo antes da execução no navegador (passo 4a)

Escrito antes de abrir a página, por regra do RM: estudar cada tarefa antes de executar. Só leitura de código: o do jogo, o do Unity 6 decompilado e o do framework WebGL gerado.

## Caminho que o boot percorre até o formulário

1. `GameFrame.Awake` → `SetLocalState` pede `local.php` (GameFrame.cs:116). Quando o texto vem vazio, o jogo registra `Debug.LogError`. O texto esperado é `Local:0` (localized.cs:66-92).
2. `TableContainer.Awake` → `Resources.Load("guixdtdatas")` → `Makedictionary`, que usa `m_String[0]` de cada entrada. A conversão gerou 556 entradas preenchidas.
3. `CnLoginMode.Start` pede `loginInfo.php` (`host:porta`, CnLoginMode.cs:414) e `rankurl.txt` (:235). Depois chama `DoBaseUrlLookup`, que pede `assetInfo.php` (AssetLoader.cs:1132).
4. `AssetLoader.Start` baixa o grupo CharacterCreation e depois o grupo CharacterSelection. Cada arquivo passa por `LoadWWW`, que guarda o bundle em `m_LoadWWWClasses[nome do manifesto]` e tenta até 20 vezes quando falha (AssetLoader.cs:400-500).
5. Com o grupo CharacterSelection completo, `IsReadyFor(CharacterSelection)` fica verdadeiro. Ao mesmo tempo, `bLogInput` liga pelo temporizador de 3 s. A partir daí, `CnGuiLogin.OnGUI` pede `CharacterCreationAssets/login_screen_bg_16x10.png` pelo `AssetLoader.Load`.
6. No WebGL, `kThreadedLoading` é verdadeiro. O `Load` passa pelo `LoadAsynchronous`, que agora devolve `PedidoDeAsset`, pronto na hora.

## Achados do estudo (sem build)

1. **URL relativa com ponto vira domínio no Unity 6.** Lido em `UnityEngineInternal.WebRequestUtils.MakeInitialUrl`: um texto que casa com `^\s*\w+(?:\.\w+)+(\/.*)?$` recebe o protocolo da página na frente. Assim, `assetInfo.php` vira `http://assetInfo.php`. Casam com a regra `assetInfo.php`, `loginInfo.php`, `rankurl.txt` e `local.php`. Já `bundles/x` não casa e resolve relativo à página. Um texto iniciado por `.` pula a regra e resolve relativo. Correção: uma troca em `tools/compat/trocas.py`, de `"x.php"` para `"./x.php"`, nos 5 literais.
2. **O `ExternalCall` não derruba o jogo.** No framework gerado, `_JS_Eval_EvalJS` faz `try{eval(str)}catch(e){console.error(e)}`. As funções da página que o jogo chama são `MarkProgress`, `authDoCallback`, `HomePage`, `PageOut`, `PayPage` e `downloadTrackingStarted`. A página define essas funções como vazias, com registro no console.
3. **O grupo Tutorial ainda não existe no servidor.** Depois do formulário, o `AssetLoader` baixa o grupo Tutorial. Os 12 arquivos dão 404, com 20 tentativas cada. Depois disso, `m_StreamingError` abre a janela "Could not load all assets." (AssetLoader.cs:2125). Isso acontece **depois** do formulário e está fora dos critérios do 4a. A janela é esperada.
4. **O critério 5 conta só o objeto do manifesto.** A primeira conferência contou `fileName` no arquivo inteiro: 582 linhas, porque outros objetos têm o mesmo campo. A conferência nova lê só o bloco do manifesto.

## Previsão para a execução

| Critério | Previsão |
|---|---|
| 2. 6 bundles com resposta 200 | Pedidos em minúsculas a `bundles/<nome>`, mais `bundles/bundles` e as dependências `rec/...` |
| 3. Fundo e formulário na captura | Aparecem uns 3 s depois que o grupo CharacterSelection termina |
| 4. 0 exceções até o formulário | Sem exceção. Pode haver `Debug.LogError` de shaders ausentes (passo 5); cada um será anotado |
| 5. Manifesto com valores | 351 nomes e 351 versões maiores que 0 no bloco do manifesto |
