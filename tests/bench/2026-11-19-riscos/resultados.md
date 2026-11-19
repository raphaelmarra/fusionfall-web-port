# Resultados: quatro riscos técnicos do porte (2026-11-19)

Critérios em `cenario.md`. Evidência do navegador: `navegador-com-linkxml.txt` e `navegador-sem-linkxml.txt` (spike WebGL, Chrome sem janela pelo `robo/cdp.mjs`). Fontes do spike: `spike/`. Lista de nomes: `nomes-por-string.tsv`.

## 1. Thread.Sleep

| Chamada | Roda no Web Player e no WebGL? | O que esperava |
|---|---|---|
| `cnGUINanocom.cs:2230, 2279, 2329` | Não. Ficam no `else` de `!Application.isEditor`, igual no `src-cs9b` (2220, 2269, 2319). | Nada no jogo. |
| `cnGUINanocom.cs:2365` (`OnToCharacter`) | Sim, sem condição. | 2 s entre fechar a conexão do shard e abrir a seleção de personagem. |
| `GameFrame.cs:1034` (`Awake`) | Sim. No WebGL a corrotina cede o `WWW` do `local.php`, então o laço entra. | 1 s de tela presa no boot. |
| `CnLoginMode.cs:916` | Só com `bWebLogin`, que só `DoAuth` liga. Nenhuma página do porte chama `DoAuth`. | 1,5 s entre `REQ_PC_EXIT_DUPLICATE` e o novo login. O OpenFusion não trata esse pacote. |

- **OnToCharacter (provado pela leitura):** antes da espera, os eventos fecham o socket (`(3,1)` = `cnNetworkManager.ReceiveDisconnect`) e removem usuários, NPCs e o jogador. Depois da espera vêm o GC, a música (`(9,6)`) e o modo de seleção (`(2,0)`). Os eventos são síncronos (`GlobalManager.ReceiveEvent`). No original nenhum frame rodava entre as duas metades.
- **Efeito de perder a espera (hipótese):** a seleção de personagem abre a conexão nova 2 s mais cedo. O servidor pode ainda não ter soltado a sessão.
- **Laço do GameFrame (provado):** o `break` é incondicional na 1ª volta. No spike, o laço copiado deu `1 volta, 12 ms, Awake segue`. `Thread.Sleep(1000)` mediu 0 ms no WebGL (também no spike 4a, c9). O jogo passa por esse `Awake` em toda entrada no mundo da 23311.
- **Adaptação escolhida: espera bloqueante (`Compat25.Dorme`).** Ela mantém a ordem: nenhum frame no meio. A corrotina com `WaitForSeconds` foi descartada porque deixa Update, OnGUI e pacotes rodarem no estado intermediário.
- **Prova da adaptação (WebGL):** `Compat25.Dorme(2000)` mediu `stopwatch 2000 ms, realtime 2000 ms, frames no meio 0`. A página ficou sem responder no máximo 2,5 s e depois voltou.

## 2. SendMessage("SetAvatar", null)

- **Medido no Unity 6 (WebGL):** `SendMessage("SetAvatar", null)` e `(Transform)null` não chamam o método (`chamadas=0`). O console mostra `Calling function SetAvatar with no parameters but the function requires 1.` Com um Transform, chama (`chamadas=1`).
- **Chamador:** a mensagem vai para `cnSimpleCharRenderCamera` pelo `cNPC`. Os chamadores com valor que pode ser nulo passam `npcIconMode.pTarget`, zerado em `NpcIconMode.cs:616`: `cnEnchantMode.cs:288-289` (2 chamadas, igual a `n=2` no r8) e `cnRaceRankMode.cs:965`. A ligação exata com o r8 é hipótese.
- **Unity 2.5 (hipótese forte):** fóruns de 11/2010 e 03/2011 mostram a mesma mensagem com null. A versão não está citada; a época é Unity 3.0/3.1. Sem o binário do player 2.5, não há prova.
- **Adaptação:** nenhuma. Se o 2.5 recusava, o Unity 6 já faz o mesmo. Forçar a chamada com null mudaria o comportamento (`Avatar` vira null).

## 3. link.xml

- **Nível (provado):** `PlayerSettings.GetManagedStrippingLevel(WebGL) = Minimal`, `stripEngineCode = True`, lidos no Unity com o `ProjectSettings.asset` do cliente.
- **Código do jogo (provado):** o UnityLinker recebe `Assembly-CSharp` e `-firstpass` como `--include-unity-root-assembly`. O assembly pós-stripping do último build tem 1724 tipos e 4609 métodos; o do editor só tem 13 entradas a mais, todas geradas pelo Unity.
- **Nomes por string (provado):** 133 nomes (68 SendMessage, 31 StartCoroutine, 28 callbacks de SendSystemMessageBox, 2 GetComponent, 1 Invoke, 1 GetType). Todos existem no assembly pós-stripping, menos 2 falsos positivos (`Aviso?.Invoke`) e `RuntimeTextSettings`, que é do motor.
- **Reflexão no motor (provado):** os membros que `FontesBitmap.cs` lê existem no build com e sem `link.xml`.
- **Classes nativas dos bundles (provado em parte):** as 27 classes dos manifestos de `webgl-rm/bundles` estão em `UnityClassRegistration.cpp`, menos `NavMeshSettings` (196). O spike também remove a 196, e a cena dele carrega sem `Could not produce class`. O mecanismo que já protege as outras é `assetBundleManifestPath` no build.
- **Proposta:** `derived/pendente/riscos/arquivos/link.xml`. O linker aceitou o arquivo, e o build não mudou. É só garantia para o caso de o nível subir.

## 4. Carga síncrona e LateAwake

- **Prioridade 0 (provado pela leitura):** `AssetLoader.Load` original (1604) pede `LoadAsynchronous(…, 0)` e exige `isDone` na hora; se não, registra erro. O 2.5 do FusionFall terminava a carga de prioridade 0 na hora. O `PedidoDeAsset` faz o mesmo, então a ordem é igual.
- **Prioridade −1 (`RequestPreload`, diferença):** no original era carga de fundo; os chamadores consultam `isDone` a cada frame. No porte a carga termina na criação, com risco de travada no frame do pedido. A ordem também muda: o asset fica pronto antes. Não mudei o código; falta medir a travada.
- **Risco de travada (hipótese):** no WebGL não há thread de carga. Ler `.asset` termina a carga na thread principal, então um prefab grande prende o frame inteiro.
- **LateAwake:** o terceiro parâmetro (`m_LateAwakeDelay = 5`) é API própria do Unity do FusionFall, e a semântica dela é hipótese. O mundo do porte entra pelo `CarregadorDeTiles` (Instantiate), e os 443 bundles de tile só referenciam `ConteinerDeTile`, sem Awake original. As provas gravadas não registram erro de cena nem NRE do `DongLoader`.
- **Achado (provado):** `LoadSceneAsync` de uma cena que não está no build nem num bundle carregado devolve null. `Compat25.LoadLevelAdditiveAsynchronous` então devolve null, e `async.isDone` no `DongLoader` (183, 471) daria NullReferenceException se esse caminho rodasse.

## Patch

- `derived/pendente/riscos/aplica.py --verifica` na raiz: `5 arquivo(s) a mudar`, sem gravar.
- No espelho do scratchpad, a 1ª aplicação gravou 5 arquivos. A 2ª disse «já aplicada» nos 5.
- O espelho (1137 `.cs` do cliente com o patch) compila no Unity 6.3 em batch com 0 `error CS`; `Compat25::Dorme` está no `Assembly-CSharp-firstpass.dll`. O ramo `UNITY_WEBGL` de `Dorme` é o mesmo texto que o spike compilou e rodou no WebGL.
- Falta a prova no jogo: voltar à seleção de personagem na 23311 depois de aplicar e reconstruir.
