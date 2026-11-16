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
