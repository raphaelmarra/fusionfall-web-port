# Auditoria F1: plugins JS e ponteiros (2026-11-19)

Gerado por `tools/auditoria/f1_plugins.py` (só leitura). Build lido: `webgl-ptr`. Marcas: **medido** = extraído dos arquivos por este script; **suposto** = comportamento em execução, sem prova rodada.

Build carregado pela página `derived/webgl-ptr/index.html` (medido): `webgl-ptr`.

## 1. DllImport("__Internal") e plugin correspondente (medido)

| função | C# | retorno | parâmetros → passagem | .jslib/.jspre | em wasmImports |
|---|---|---|---|---|---|
| FFWS_Abre | client/Assets/Scripts/FusionFall/Rede/Transporte.cs:61 | int | int portaTcp → valor | client/Assets/Plugins/WebGL/FFWebSocket.jslib | sim |
| FFWS_Envia | client/Assets/Scripts/FusionFall/Rede/Transporte.cs:62 | int | int id → valor; byte[] dados → array (ponteiro para os dados); int n → valor | client/Assets/Plugins/WebGL/FFWebSocket.jslib | sim |
| FFWS_Le | client/Assets/Scripts/FusionFall/Rede/Transporte.cs:63 | int | int id → valor; IntPtr destino → IntPtr (ponteiro); int max → valor | client/Assets/Plugins/WebGL/FFWebSocket.jslib | sim |
| FFWS_Estado | client/Assets/Scripts/FusionFall/Rede/Transporte.cs:64 | int | int id → valor | client/Assets/Plugins/WebGL/FFWebSocket.jslib | sim |
| FFWS_Fecha | client/Assets/Scripts/FusionFall/Rede/Transporte.cs:65 | void | int id → valor | client/Assets/Plugins/WebGL/FFWebSocket.jslib | sim |

Arquivos de plugin: `client/Assets/Plugins/WebGL/FFWebSocket.jslib`.
Funções do plugin sem DllImport (código morto, medido): `FFWS_Disponivel`. Não estão em `wasmImports`: o compilador descartou.

## 2. Uso de parâmetro como ponteiro nas funções do plugin

Fonte = `.jslib`; compilado = `webgl-ptr.framework.js` (a versão que roda); base = `webgl-mem.framework.js` (build antes da correção).

| função | origem | parâmetro | destino | expressão | protegido? | motivo |
|---|---|---|---|---|---|---|
| FFWS_Abre | fonte | - | - | - | n/a | nenhum parâmetro vira endereço |
| FFWS_Abre | compilado | - | - | - | n/a | nenhum parâmetro vira endereço |
| FFWS_Abre | base | - | - | - | n/a | nenhum parâmetro vira endereço |
| FFWS_Disponivel | fonte | - | - | - | n/a | nenhum parâmetro vira endereço |
| FFWS_Envia | fonte | ptr | .slice() | `ptr` | sim | ptr>>>=0 antes |
| FFWS_Envia | fonte | n | .slice() | `ptr + n` | sim | somado a ptr, já sem sinal |
| FFWS_Envia | fonte | ptr | .slice() | `ptr + n` | sim | ptr>>>=0 antes |
| FFWS_Envia | compilado | ptr | .slice() | `ptr` | sim | ptr>>>=0 antes |
| FFWS_Envia | compilado | n | .slice() | `ptr+n` | sim | somado a ptr, já sem sinal |
| FFWS_Envia | compilado | ptr | .slice() | `ptr+n` | sim | ptr>>>=0 antes |
| FFWS_Envia | base | ptr | .slice() | `ptr` | **NÃO** | cru |
| FFWS_Envia | base | n | .slice() | `ptr+n` | **NÃO** | cru |
| FFWS_Envia | base | ptr | .slice() | `ptr+n` | **NÃO** | cru |
| FFWS_Estado | fonte | - | - | - | n/a | nenhum parâmetro vira endereço |
| FFWS_Estado | compilado | - | - | - | n/a | nenhum parâmetro vira endereço |
| FFWS_Estado | base | - | - | - | n/a | nenhum parâmetro vira endereço |
| FFWS_Fecha | fonte | - | - | - | n/a | nenhum parâmetro vira endereço |
| FFWS_Fecha | compilado | - | - | - | n/a | nenhum parâmetro vira endereço |
| FFWS_Fecha | base | - | - | - | n/a | nenhum parâmetro vira endereço |
| FFWS_Le | fonte | ptr | .set() | `ptr + lidos` | sim | ptr>>>=0 antes |
| FFWS_Le | compilado | ptr | .set() | `ptr+lidos>>>0` | sim | ptr>>>=0 antes |
| FFWS_Le | base | ptr | .set() | `ptr+lidos>>>0` | sim | expressão termina em >>> |

### Tabela pedida (função, parâmetro, protegido?, risco, correção)

| função | parâmetro | protegido? | risco | correção |
|---|---|---|---|---|
| FFWS_Abre | - | n/a | nenhum | - |
| FFWS_Disponivel | - | n/a | nenhum (não compilado) | remover do .jslib ou declarar o DllImport |
| FFWS_Envia | ptr | sim | baixo (medido: protegido no build que roda); no build `webgl-mem` estava desprotegido | - |
| FFWS_Estado | - | n/a | nenhum | - |
| FFWS_Fecha | - | n/a | nenhum | - |
| FFWS_Le | ptr | sim | baixo (medido: protegido no build que roda) | - |

### Auxiliares do Emscripten que recebem ponteiro (medido)

| auxiliar | parâmetros com >>>=0 no início |
|---|---|
| UTF8ToString | ptr |
| UTF8ArrayToString | idx |
| stringToUTF8 | nenhum no corpo; delega a stringToUTF8Array |
| stringToUTF8Array | outIdx |
| lengthBytesUTF8 | nenhum (não recebe ponteiro: parâmetros str) |
| stringToNewUTF8 | nenhum no corpo; delega a stringToUTF8, lengthBytesUTF8 |
| getValue | não existe no build |
| setValue | não existe no build |

### Tamanho e liberação no lado C# (medido no código; efeito suposto)

| função | arquivo | achado |
|---|---|---|
| FFWS_Envia | client/Assets/Scripts/FusionFall/Rede/Transporte.cs:62 | array passado com `n` separado; o JS lê `n` bytes sem conferir `dados.Length`. Único chamador (lido à mão): `csSocket.cs` cria `new byte[num]` e passa `num`, então `n == dados.Length`. |
| FFWS_Le | client/Assets/Scripts/FusionFall/Rede/Transporte.cs:63 | IntPtr vindo de GCHandle.Alloc(Pinned) + deslocamento; liberado no finally (ver Transporte.cs). `max` não é conferido contra `destino.Length - deslocamento` no plugin. |
| - | client/Assets/Ferramentas/VerificaEmpacotamento.cs | alocações 1, liberações 1  (AllocHGlobal=1, FreeHGlobal=1) |
| - | client/Assets/Plugins/FusionFall/ImportUtilities.cs | alocações 2, liberações 2  (AllocHGlobal=2, FreeHGlobal=2) |
| - | client/Assets/Scripts/FusionFall/CnLoginMode.cs | alocações 4, liberações 0 **DESBALANCEADO** (StringToCoTaskMemAnsi=4) |
| - | client/Assets/Scripts/FusionFall/Rede/Transporte.cs | alocações 1, liberações 1  (.Free()=1, GCHandle.Alloc=1) |
| - | client/Assets/Scripts/FusionFall/csSocketData.cs | alocações 1, liberações 0 **DESBALANCEADO** (AllocHGlobal=1) |
| - | client/Assets/Scripts/FusionFall/csSocketManager.cs | alocações 2, liberações 0 **DESBALANCEADO** (AllocHGlobal=1, StringToCoTaskMemAnsi=1) |

## 3. Chamadas entre o jogo e a página

### Application.ExternalCall / ExternalEval no código do player (medido; Editor/ fora)

| local | função da página | argumento | existe em index.html |
|---|---|---|---|
| client/Assets/Plugins/FusionFall/Reporter.cs:374 | downloadTrackingStarted | `1` | sim (stub que só loga) |
| client/Assets/Plugins/FusionFall/AssetLoader.cs:2218 | MarkProgress | `1` | sim (stub que só loga) |
| client/Assets/Plugins/FusionFall/AssetLoader.cs:2627 | HomePage | `gameObject` | sim (stub que só loga) |
| client/Assets/Scripts/FusionFall/CnServerSelectionMode.cs:179 | HomePage | `gameObject` | sim (stub que só loga) |
| client/Assets/Scripts/FusionFall/cnUpsell.cs:195 | PayPage | `gameObject` | sim (stub que só loga) |
| client/Assets/Scripts/FusionFall/GameFrame.cs:1742 | PageOut | `gameObject` | sim (stub que só loga) |
| client/Assets/Scripts/FusionFall/GameFrame.cs:5682 | HomePage | `gameObject` | sim (stub que só loga) |
| client/Assets/Scripts/FusionFall/cnGUINanocom.cs:2226 | PageOut | `gameObject` | sim (stub que só loga) |
| client/Assets/Scripts/FusionFall/cnGUINanocom.cs:2275 | HomePage | `gameObject` | sim (stub que só loga) |
| client/Assets/Scripts/FusionFall/cnGUINanocom.cs:2325 | PayPage | `gameObject` | sim (stub que só loga) |
| client/Assets/Scripts/FusionFall/CnLoginMode.cs:122 | authDoCallback | `_003C4_003A_003C_003ETHIS_003E.gameObject` | sim (stub que só loga) |
| client/Assets/Scripts/FusionFall/CnCharNameCreationMode.cs:589 | HomePage | `gameObject` | sim (stub que só loga) |
| client/Assets/Scripts/FusionFall/CnCharCreationMode.cs:1248 | HomePage | `gameObject` | sim (stub que só loga) |
| client/Assets/Scripts/FusionFall/CnCharSelectionMode.cs:743 | HomePage | `gameObject` | sim (stub que só loga) |
| client/Assets/Scripts/FusionFall/cnDexterShipEventScene.cs:1536 | HomePage | `gameObject` | sim (stub que só loga) |

Caminho no build (medido): `_JS_Eval_EvalJS` existe; ele lê a string com `UTF8ToString` (protegido) e roda `eval`. Que `ExternalCall(nome, gameObject)` chega por esse caminho e como o `GameObject` vira texto: **suposto** (sem execução).

### SendMessage da página para o jogo (medido)

| local | objeto | método | parâmetro |
|---|---|---|---|
| derived/webgl-ptr/autologin.js:40 | GlobalManager | SetTEGid | string (valor omitido) |
| derived/webgl-ptr/autologin.js:41 | GlobalManager | SetAuthid | string (valor omitido) |
| derived/webgl-ptr/autologin.js:42 | GlobalManager | DoAuth | número |
| derived/webgl-ptr/autologin.js:47 | CharSelectionMode(Clone) | Play | nenhum |

Codificação (medido no framework): `SendMessage` converte objeto, método e parâmetro string com `stringToNewUTF8` (UTF-8, memória do `_malloc`) e libera com `_free`. A leitura no C# é UTF-8 (suposto, padrão do IL2CPP).

Os 214 `SendMessage` do C# são `GameObject.SendMessage` dentro do jogo, não chamadas da página. Ficam fora desta lista.

## 4. PlayerPrefs, caminhos de arquivo e persistência

| arquivo | operações (medido) |
|---|---|
| client/Assets/Plugins/FusionFall/ConfigurableInput.cs | GetFloat×1, GetInt×9, SetFloat×1, SetInt×9 |
| client/Assets/Plugins/FusionFall/Logger.cs | GetInt×1, SetInt×1 |
| client/Assets/Plugins/FusionFall/cnOption.cs | GetFloat×1, GetInt×4, GetString×2, SetFloat×1, SetInt×4, SetString×3 |
| client/Assets/Scripts/FusionFall/CnGuiLogin.cs | GetInt×1, GetString×1 |
| client/Assets/Scripts/FusionFall/CnLoginMode.cs | GetInt×1, GetString×1, SetInt×2, SetString×1 |

`PlayerPrefs.Save()` no código do player: **0** (medido).

### Caminhos de arquivo no código do player (medido; Editor/ fora)

| local | linha |
|---|---|
| client/Assets/Plugins/FusionFall/AssetLoader.cs:1168 | `baseUrl_ = Application.dataPath + "/";` |
| client/Assets/Plugins/FusionFall/AssetLoader.cs:1628 | `if (File.Exists(path))` |
| client/Assets/Plugins/FusionFall/XDT.cs:20 | `if (File.Exists(path2))` |
| client/Assets/Plugins/FusionFall/XDT.cs:22 | `File.Delete(path2);` |
| client/Assets/Plugins/FusionFall/XDT.cs:24 | `BinaryWriter binaryWriter = new BinaryWriter(File.Open(path2, FileMode.CreateNew));` |
| client/Assets/Plugins/FusionFall/XDT.cs:26 | `return File.Exists(path2);` |
| client/Assets/Plugins/FusionFall/XDT.cs:32 | `if (!Directory.Exists(BuildOptions.XdtTablesPath))` |
| client/Assets/Plugins/FusionFall/XDT.cs:34 | `Directory.CreateDirectory(BuildOptions.XdtTablesPath);` |
| client/Assets/Scripts/FusionFall/CnLoginMode.cs:418 | `_003C6_003AourURL_003E = "file:///" + Application.dataPath + "/WWW/loginInfo.txt";` |

`autoSyncPersistentDataPath` (medido): `true` na página. Não é campo de ProjectSettings: vem do `createUnityInstance`. Quem escreve a linha: `client/Assets/Editor/Fase1/ConversorDeBundles.cs` (AjustaPagina).
Framework (medido): monta `IDBFS` em `/idbfs` com `autoPersist` = `autoSyncPersistentDataPath`: sim. O aviso «PlayerPrefs will not be saved» sem IndexedDB está no framework: sim.

## 5. Bônus: funções do runtime chamadas pelo wasm com ponteiro sem proteção

Universo (medido): 541 funções em `wasmImports`. Lista abaixo = usos desprotegidos fora do ramo heap<=2GB. Se um uso é defeito real depende de o endereço passar de 2 GB: **suposto** até rodar.

Cobertura (medido): 540 de 541 importações com corpo analisado (aliases `var _a=_b` resolvidos). Sem corpo extraído: `emscripten_get_now`.

### Cobertura por destino (todas as `function nome(){}` do framework, só parâmetros; medido)

| destino | protegido | desprotegido |
|---|---|---|
| .copyWithin() | 4 | 0 |
| .fill() | 0 | 3 |
| .set() | 5 | 0 |
| .slice() | 6 | 0 |
| .subarray() | 81 | 0 |
| HEAP16[] | 6 | 0 |
| HEAP32[] | 206 | 0 |
| HEAP8[] | 9 | 0 |
| HEAPF32[] | 29 | 0 |
| HEAPF64[] | 15 | 0 |
| HEAPU16[] | 1 | 0 |
| HEAPU32[] | 121 | 0 |
| HEAPU8[] | 1 | 0 |
| arg após HEAP (WebGL) | 23 | 9 |
| new TypedArray(buffer,off) | 0 | 1 |

Destinos com uso desprotegido: `.fill()`, `arg após HEAP (WebGL)`, `new TypedArray(buffer,off)`. No plugin, o build `webgl-mem` mostra o que o compilador faz sozinho: pôs `>>>0` no deslocamento do `.set()` (`FFWS_Le`) e não no `.slice()` (`FFWS_Envia`). No runtime, `slice` e `subarray` já vêm protegidos (pelo compilador ou pela fonte da biblioteca; os dois não se distinguem na saída).


### Destinos fora de função nomeada (métodos de objeto, setas), desprotegidos (medido)

| destino | expressão | contexto |
|---|---|---|
| arg após HEAP em writeChunks | `ptr` | `…);var ptr=mmapAlloc(length);if(!ptr){throw new FS.ErrnoError(48)}writeChunks(stream,HEAP8,` |
| arg após HEAP em writeChunks | `length` | `…r ptr=mmapAlloc(length);if(!ptr){throw new FS.ErrnoError(48)}writeChunks(stream,HEAP8,ptr,` |
| arg após HEAP em writeChunks | `position` | `…mapAlloc(length);if(!ptr){throw new FS.ErrnoError(48)}writeChunks(stream,HEAP8,ptr,length,` |

### Suspeitas com parâmetro (wasmImports)

| função | parâmetro | classe | destino | expressão | motivo |
|---|---|---|---|---|---|
| _JS_GetRandomBytes | destBuffer | parâmetro | new TypedArray(buffer,off) | `destBuffer` | cru |
| ___syscall_sendto | message | parâmetro | arg após HEAP em FS.write | `message` | cru |
| ___syscall_sendto | length | parâmetro | arg após HEAP em FS.write | `length` | cru |
| ___syscall_sendto | message | parâmetro | arg após HEAP em sock.sock_ops.sendmsg | `message` | cru |
| ___syscall_sendto | length | parâmetro | arg após HEAP em sock.sock_ops.sendmsg | `length` | cru |

### Suspeitas com local (ponteiro lido da memória ou de retorno do wasm; suposto)

Nenhuma.

### Funções internas com parâmetro desprotegido e seus chamadores (medido; efeito suposto)

| função interna | uso desprotegido | chamadores (até 4) |
|---|---|---|
| UTF8ToString | maxBytesToRead em arg após HEAP em UTF8ArrayToString (`maxBytesToRead`) | _JS_Eval_EvalJS: `…sToRead):""}function _JS_Eval_EvalJS(ptr){var str=UTF8ToString(ptr)`<br>_JS_Eval_OpenURL: `…xception)}}function _JS_Eval_OpenURL(ptr){var str=UTF8ToString(ptr)`<br>_JS_Init_CopyPaste: `…t.selectionStart,mobile_input.input.selectionEnd):UTF8ToString(_GetCopyBufferAsCStr())`<br>_JS_Log_Dump: `…llback!=0}function _JS_Log_Dump(ptr,type){var str=UTF8ToString(ptr)` |
| doReadv | offset em arg após HEAP em FS.read (`offset`) | _fd_read: `…y{var stream=SYSCALLS.getStreamFromFD(fd);var num=doReadv(stream,iov,iovcnt)` |
| doWritev | offset em arg após HEAP em FS.write (`offset`) | _fd_write: `…y{var stream=SYSCALLS.getStreamFromFD(fd);var num=doWritev(stream,iov,iovcnt)` |
| stringToUTF8 | maxBytesToWrite em arg após HEAP em stringToUTF8Array (`maxBytesToWrite`); outPtr em arg após HEAP em stringToUTF8Array (`outPtr`) | stringToNewUTF8: `…ngthBytesUTF8(str)+1;var ret=_malloc(size);if(ret)stringToUTF8(str,ret,size)`<br>_JS_Log_StackTrace: `…ffer,bufferSize){var trace=stackTrace();if(buffer)stringToUTF8(trace,buffer,bufferSize)`<br>_JS_MobileKeyboard_GetText: `…:mobile_input_text?mobile_input_text:"";if(buffer)stringToUTF8(text,buffer,bufferSize)`<br>_JS_SystemInfo_GetDocumentURL: `…mInfo_GetDocumentURL(buffer,bufferSize){if(buffer)stringToUTF8(document.URL,buffer,bufferSize)` |
| zeroMemory | address em .fill() (`address+size`); address em .fill() (`address`); size em .fill() (`address+size`) | mmapAlloc: `…ltin_memalign(65536,size);if(!ptr)return 0;return zeroMemory(ptr,size)`<br>writeSockaddr: `…drlen){switch(family){case 2:addr=inetPton4(addr);zeroMemory(sa,16)`<br>writeSockaddr: `…]=_htons(port);break;case 10:addr=inetPton6(addr);zeroMemory(sa,28)` |

Limites do método: segue alias só de um passo (`var q=p` com p protegido, `var q=HEAPU32[...]`); um local pode ser índice de laço e não endereço; a extração de corpo salta strings e regex por heurística.


## 6. Triagem à mão das suspeitas (lido à mão no build `webgl-ptr`)

| função | parâmetro | protegido? | risco | correção | marca |
|---|---|---|---|---|---|
| `zeroMemory` e `writeChunks` (via `mmapAlloc`) | `address`/`ptr` = retorno de `_emscripten_builtin_memalign` | **NÃO** | **nenhum hoje**: com endereço > 2 GB, `HEAPU8.fill(0, neg, …)` zeraria outra região. Mas o único caminho é `FS.mmap` (`MEMFS.mmap`, `stream_ops.mmap` de arquivo preguiçoso), e `wasmImports` não tem `mmap_js` nem `__syscall_mmap2`: o wasm não alcança. Os exports devolvem valor cru (0 ocorrências de `applySignatureConversions`/`makeWrapper`), então o retorno chega com sinal. | nenhuma agora; reavaliar se o build passar a importar mmap | medido |
| `_JS_GetRandomBytes` | `destBuffer` | **NÃO** | médio: `new Uint8Array(HEAPU8.buffer, neg, n)` lança `RangeError`. Falha ruidosa, sem corrupção. Uso típico: aleatório criptográfico do IL2CPP (`Guid.NewGuid`, `RNGCryptoServiceProvider`). | pós-build: `destBuffer>>>0` no construtor | código medido; quem chama suposto |
| `___syscall_sendto` | `message` | **NÃO** | baixo: socket POSIX (importado: `__syscall_sendto`, `__syscall_socket`); o jogo usa o plugin `FFWebSocket`, não socket. | nenhuma agora | código medido; não uso suposto |
| `writeSockaddr` → `zeroMemory(sa, …)` | `sa` | **NÃO** | baixo: só socket POSIX e DNS. | nenhuma agora | código medido; não uso suposto |
| `UTF8ToString`, `stringToUTF8` | `maxBytesToRead`, `outPtr` | sim | falso positivo: delegam a `UTF8ArrayToString` e `stringToUTF8Array`, que fazem `>>>=0`. | - | medido |
| `doReadv`, `doWritev` | `offset` | sim | falso positivo: `offset` é posição no arquivo; o ponteiro vem de `HEAPU32[...]` (sem sinal). | - | medido |
| `FFWS_Envia` (build `webgl-mem`) | `ptr` | **NÃO** | alto, provado em `tests/bench/2026-11-19-ponteiro` (141 de 150 envios com endereço negativo). | `ptr>>>=0` (já no `webgl-ptr`) | medido |

### Outros achados (lado C#, página e persistência)

- `CnLoginMode.cs` (691–738): 4 `StringToCoTaskMemAnsi` sem `FreeCoTaskMem`. Vazamento pequeno a cada login. `Marshal.Copy(..., strName.Length)` usa caracteres, não bytes; com texto não ASCII o tamanho diverge (suposto). Correção: `Encoding.ASCII.GetBytes` direto, sem memória nativa.
- `csSocketManager.cs` tem um byte NUL literal (`'\0'` numa string); é UTF-8, sem UTF-16 em nenhum `.cs` (medido).
- `csSocketManager.cs:57-59` e `csSocketData.cs:6`: alocação única no início, sem liberação. Intencional; custo de 8 KB.
- `FFWS_Le`: o plugin não confere `max` contra o espaço do array; o C# passa `max` do chamador (suposto correto). Sem risco de sinal.
- `FFWS_Disponivel` está no `.jslib` sem `DllImport`; o compilador descarta. Sem efeito.
- `ExternalCall`: as 6 funções da página existem só como stubs que registram no console. O `authDoCallback` original provavelmente devolvia o login ao jogo (suposto: a página original não está no projeto); hoje o `autologin.js` faz esse papel com `SendMessage` (só teste local).
- `PlayerPrefs`: 5 arquivos usam; nenhum chama `PlayerPrefs.Save()`. O `IDBFS` com `autoPersist` grava no IndexedDB quando um arquivo em `/idbfs` fecha. Se o Unity 6 grava o arquivo de PlayerPrefs sem `Save()` no WebGL é **suposto**. Teste: mudar uma opção (`cnOption`), recarregar a página, ler o IndexedDB `/idbfs` e o valor no jogo.
- `persistentDataPath`, `Caching` e `temporaryCachePath`: nenhum uso no player (medido). `XDT.Write/WriteAll` grava arquivo, mas não tem chamador em `client/Assets` (medido). `AssetLoader.LoadIfAvailable` só usa `File.Exists` com `Application.isEditor`. O ramo `file:///` do `CnLoginMode` só roda fora do `WebGLPlayer`.

### Próximos passos (fora desta auditoria, só leitura)

1. Provar se `_JS_GetRandomBytes` recebe endereço negativo: cópia do framework em `derived/` com contador, igual ao `__ffPtrNeg`, numa sessão com heap > 2 GB.
2. Se o contador for > 0, aplicar o `>>>0` como passo pós-build registrado (o framework é saída do Unity, não arquivo original).
3. Rodar o teste de PlayerPrefs acima.

