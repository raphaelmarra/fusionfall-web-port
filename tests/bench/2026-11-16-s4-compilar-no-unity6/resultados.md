# S4 — Resultados da etapa A (2026-11-16)

**Veredito da etapa A: PASSOU.** O código do cliente compila contra o Unity 6.3 com 1.101 erros únicos. Todos caem em grupos com correção conhecida. A etapa B (dentro do editor) espera a licença.

## Montagem

- Projeto de medição: `tools/s4/` (`Directory.Build.props`, `Tudo.csproj`, `Compat25.cs`). Perfil do Unity 6: `netstandard2.1`, C# 9, referências em `Unity.app/Contents/Resources/Scripting/Managed/UnityEngine/*.dll` (139 módulos).
- Fonte: `derived/beta-20100104/src-cs9b/`, decompilada com `ilspycmd -lv CSharp9_0`, com o first pass referenciado pelo nome real do assembly (`a5f19caa4f35a471ba29c7d29c97150b`).
- Comando: `dotnet build tools/s4/Tudo.csproj`. Lista de erros: `derived/beta-20100104/s4-build/tudo-erros.txt`; grupos em `s4-grupos.txt`.

## Camadas resolvidas antes da contagem

O compilador para nos erros de declaração antes de checar os corpos. Quatro ajustes abriram a camada dos corpos:

| Ajuste | Motivo |
|---|---|
| Decompilar em C# 9 | O ilspycmd gerava construtores primários (C# 12); o Unity 6 usa C# 9 |
| Referenciar o first pass pelo nome real | Sem isso, o decompilador não qualificava tipos aninhados (61 erros de `ResultHolder`, que é `AssetLoader.ResultHolder`) |
| `Compat25.cs` com 5 tipos vazios (`WWWCached`, `AsynchronousOperation`, `ParticleEmitter`, `ParticleAnimator`, `ParticleRenderer`) | Tipos do Unity 2.5 que não existem no Unity 6 |
| `mysql.data.dll` original como referência; `MovieTexture` → `Texture` só na cópia derivada | `XDB` é ferramenta de desenvolvimento (exporta tabelas de um MySQL); o jogo lê as tabelas do bundle `TableData`. Nenhum vídeo nos assets |

## Contagem por grupo de correção

| Erros | Grupo | Correção |
|---|---|---|
| 438 | Atalhos obsoletos marcados `UnityUpgradable` (`.animation` 185, `.audio` 126, `.renderer` 51, `WWW.data` 19, `AddComponent(string)` 18, `.camera` 18…) | Atualizador de API do Unity ao importar, ou reescrita por script: `.animation` → `GetComponent<Animation>()` |
| 362 | Cascata dos atalhos (`Component.Play`, `CrossFade`, `clip`, `volume`…) | Somem com o grupo anterior |
| 188 | Artefatos do decompilador: 122 delegates anônimos não reconstruídos (19 arquivos), 52 chamadas de construtor base, 6 `ref` locais e outros | FFSpy (corrige delegates e corrotinas do Mono antigo) ou correção pontual |
| 33 | Carga assíncrona antiga (`AsynchronousOperation`, `LoadAsynchronous`) | Camada de compatibilidade sobre `AsyncOperation`/`AssetBundleRequest` |
| 80 | APIs removidas com substituto: `WWW`, `Material(string)`, `SetTexturePivot`, `RuntimePlatform.*WebPlayer`, `LoadAssetAtPath`, `LoadLevelAdditiveAsynchronous`, `GarbageCollectAssets`, `AssetBundle.Load(nome, tipo)`, `rolloffFactor`, `TerrainData.lightmap`, `GUIClip` | Camada de compatibilidade ou troca local |
| **1.101** | **Total** | |

Nenhum grupo ficou sem caminho de correção, então não há ADR de reavaliação.

## Limites

- Esta é a camada visível agora. Ao corrigir os atalhos, erros escondidos pela cascata podem aparecer.
- `dotnet build` não é o compilador do editor nem o IL2CPP do build Web. A etapa B confirma dentro do Unity.
- As 122 falhas de delegates indicam que o FFSpy vale a pena antes de corrigir à mão.

# S4 — Resultados da etapa B, parcial (2026-11-16)

**Veredito parcial: o critério 2 passou no first pass; o código principal ainda não foi medido.**

## O que rodou

- Projeto `client/` criado com `Unity -batchmode -createProject` em 14 s (`10def0e`, base crua sem correções).
- Editor em modo batch com `-accept-apiupdate`, quatro rodadas. Logs em `derived/logs/unity-s4b-*.log`.
- Rodada 1: o atualizador mudou 26 arquivos do first pass. Rodadas 2 a 4: nenhuma mudança; o first pass fica com 78 erros.

## Medição no first pass

| Medida | Etapa A (`dotnet`) | Etapa B (editor, depois do atualizador) |
|---|---|---|
| Erros únicos no first pass | 371 | 78 |
| Grupos 1+2 (atalhos `UnityUpgradable` e cascata) | 298 | 8 (queda de 97,3%) |

Os 8 restantes dos grupos 1+2 são `Component.active` (3) e `Component.particleEmitter` (5), que o atualizador não cobre. Os outros 70 caem nos grupos da etapa A: carga assíncrona antiga (`AsynchronousOperation`, `LoadAsynchronous`, `AssetBundle.Load` com 2 argumentos), `WWWCached`, `Application.PreloadAndGarbageCollect`, `LoadLevelAdditiveAsynchronous`, `Resources.GarbageCollectAssets`, `RuntimePlatform.*WebPlayer`, `rolloffFactor`, `Material(string)`, `TerrainData.lightmap`, membros de partícula e uma chamada de construtor base.

## Por que o código principal não foi medido

O Unity só compila o código principal depois que o first pass compila sem erro. Os 78 erros do first pass são o começo da camada de compatibilidade (Fase 1, passo 2). Depois dela, a etapa B mede o código principal.

# S4 — Resultado final da etapa B (2026-11-16)

**Veredito: PASSOU.** Os dois assemblies C# do cliente compilam no editor do Unity 6.3 (`6000.3.28f1`) com zero erros. **Correção posterior (abaixo):** o terceiro assembly, UnityScript, ficou de fora desta medição e entrou depois.

## Caminho reproduzível

1. `python3 -I scripts/extrair-main.py` → DLLs originais em `derived/beta-20100104/main/`.
2. `scripts/decompilar.sh` → `derived/beta-20100104/decompilado/` (C# 9; referência do Unity 6; first pass pelo nome real; código principal com `AnonymousMethods=false`).
3. Cópia para `client/Assets/Plugins/FusionFall/` (first pass) e `client/Assets/Scripts/FusionFall/` (principal).
4. `python3 -I tools/compat/trocas.py` → 17 regras conferidas por contagem.
5. Editor em modo batch com `-accept-apiupdate` até o atualizador parar (2 rodadas por assembly).

## Medição

| Etapa | Erros |
|---|---|
| Etapa A, `dotnet build` | 1.101 |
| First pass depois do atualizador | 78 → 0 com a camada `Compat25` e as trocas |
| Código principal depois do atualizador, decompilação antiga | 152 (122 delegates anônimos) |
| Código principal com `AnonymousMethods=false` | 14 → 0 com 4 regras novas |
| **Final** | **0** (rodadas 12 e 13: `derived/logs/unity-s4b-12.log` e `-13.log`) |

Prova positiva da compilação:

- `Library/ScriptAssemblies/Assembly-CSharp.dll` (1,73 MB; o original tem 1,71 MB) e `Assembly-CSharp-firstpass.dll` (413 KB; o original tem 387 KB), gravados às 13:15.
- Contagem de classes pelo `ilspycmd -l c`, sem as geradas pelo compilador: first pass 217 no original e 228 no compilado (+11 da camada de compatibilidade); principal 202 no original e 203 no compilado.
- O FFSpy não foi necessário: a configuração `AnonymousMethods=false` do ilspycmd resolveu os 122 delegates.
- Tipos desconhecidos do decompilador: 16.929 → 1.034 → 1.

## O que "compila" ainda não prova

- O jogo ainda não roda. `Socket` e `Thread` compilam no editor, mas não rodam no navegador; o transporte WebSocket é a Fase 1, passo 1.
- `WWWCached` só carrega bundles do Unity 6. A origem dos bundles se decide no S5.
- Itens marcados "APROXIMAÇÃO" em `Compat25.cs` (rolloff de áudio, `GUIClip`, `GetSubMesh` do terreno) precisam de gabarito.
- Vídeo (`MovieTexture`), partículas legadas e `GUITexture` são só cascas que compilam; o comportamento entra nas Fases 1 e 2.
- O build Web (IL2CPP) é o S6.

# S4 — Revisão depois do advisor (2026-11-16)

**Veredito revisado: PASSOU para os três assemblies, nos alvos editor e WebGL.**

## Terceiro assembly (UnityScript)

O `main.unity3d` traz três assemblies do jogo. O `Assembly - UnityScript - first pass.dll` (10 KB) ficou fora da medição anterior. Ele contém 7 scripts dos Standard Assets do Unity: `FrameRateCounter`, `MouseOrbit`, `SmoothFollow`, `SmoothLookAt`, `DragRigidbody`, `FPSWalker`, `TimedObjectDestructor`. Os nomes só aparecem no `main.unity3d`; não está provado se alguma cena os usa. Eles entraram em `client/Assets/Plugins/FusionFall/UnityScript/` (commit cru `b94ddb5`), com:

- `Compat/Boo.cs`: runtime mínimo do Boo (`RuntimeServices.SetProperty`, `GenericGenerator<T>`, `GenericGeneratorEnumerator<T>`);
- `Compat/GUIText.cs` e a troca `guiText`.

Resultado: 0 erros (rodadas 18 e 19). As 7 classes estão no `Assembly-CSharp-firstpass.dll` compilado (421 KB, 13:21).

## Alvo WebGL

`Unity -batchmode -buildTarget WebGL` recompilou os scripts (`Csc ... Assembly-CSharp-firstpass.dll` e `Assembly-CSharp.dll` no log `derived/logs/unity-webgl-1.log`, com `-define:UNITY_WEBGL` no arquivo de resposta): **0 erros**. Isso não é o build Web: o IL2CPP e o empacotamento são o S6, e a `mysql.data.dll` ainda é candidata a quebrar lá.

## Uma classe por arquivo

As cascas `MonoBehaviour` (`ParticleEmitter`, `ParticleAnimator`, `ParticleRenderer`, `GUITexture`, `GUIText`) e a `MovieTexture` ficaram cada uma no seu arquivo em `client/Assets/Plugins/FusionFall/Compat/`. O Unity só liga um componente salvo numa cena a um script cujo arquivo tem o nome da classe; o S5 depende disso para as 682 partículas.

## O que o atualizador de API não resolve ou muda

| Ponto | Medida | Risco |
|---|---|---|
| `AddComponent(string)` sem resolução (`APIUpdaterRuntimeServices`) | 0 ocorrências | — |
| `GameObject.active` mantido (obsoleto, compila com aviso) | 30 usos | No Unity 2.x, desativar o pai não desativava os filhos (por isso existe `SetActiveRecursively`, 13 usos). No Unity 6, desativar o pai esconde os filhos. Conferir no Marco 1 os pontos onde isso muda o que aparece na tela |
| `Component.active` → `gameObject.activeSelf` (troca minha) | 3 usos | Mesma ressalva |

## Registros corrigidos

- "O cliente inteiro compila" valia só para dois assemblies; agora vale para os três.
- O caminho reproduzível (`decompilar.sh` → cópia → `trocas.py` → atualizador) não foi rodado do zero num projeto vazio. O `decompilar.sh` reproduz o first pass byte a byte (só o `.csproj` difere).
- A base crua do código principal redecompilado (`AnonymousMethods=false`) não tem commit próprio: entrou junto com as trocas e o atualizador em `0ca3bd2`. Ela se regenera com `scripts/decompilar.sh`.
