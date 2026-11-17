# Riscos do porte Unity 2.5 → Unity 6 WebGL (levantamento antes da execução)

Pedido do RM em 2026-11-17: antecipar o que pode dar errado, em vez de descobrir depois. Este documento junta duas pesquisas de fontes técnicas e duas varreduras automáticas do projeto.

## Método

1. **Pesquisa A — guias de upgrade da Unity (3.0 a 6.3):** 38 mudanças de comportamento com fonte oficial.
2. **Pesquisa B — Mono antigo contra IL2CPP e WebGL:** 31 diferenças, mais as lições dos projetos de FusionFall (OpenFusion, OpenFusion-Pocket, UnityPackFF, ff-unpack).
3. **Varredura do código:** `python3 -I tools/varredura/riscos.py` conta cada padrão de risco nos 1.083 arquivos do cliente.
4. **Inventário dos dados:** `python3 -I tools/varredura/inventario_dados.py` conta cada classe de objeto nos 384 arquivos originais (1.791.372 objetos em 63 classes) e marca o que o conversor trata.

Os números abaixo são de 2026-11-17. Os scripts são a fonte. Para atualizar, rode os scripts de novo.

## 1. Lacunas nos dados (o conversor ainda não trata)

| Classe | Objetos | Efeito se ficar assim | Ação |
|---|---|---|---|
| MeshCollider (64) | 64.878 em 287 arquivos | Sem colisão no cenário | **Regra no conversor (2026-11-17):** malha, trigger e convexo do original; trigger e côncavo com Rigidbody dinâmico viram convexos (PhysX 3). Amostra Map_12_03: 825 de 825. Os outros tiles entram no comando único |
| TerrainCollider (154) | 202 | — | **Já coberto:** `Terrain.CreateTerrainGameObject` cria o colisor do terreno. Amostra Map_12_03: 1 de 1 |
| Partículas legadas (12, 15 e 26) | 682 de cada | Efeitos não aparecem | Conversor para `ParticleSystem` (M4) |
| Shader (48) | 274 objetos, 188 nomes | Área rosa e materiais toon errados | Tradutor ARB→HLSL (M3). O Unity 5.3 removeu o suporte a shader pré-compilado (pesquisa A, item 2) |
| Classes de cena 7, 29, 31, 35, 46, 63 e 127 | 203 de cada | — | **Identificadas (2026-11-17):** `Scene`, `PipelineManager` e `GameManager`, estado interno do motor por cena, sem conteúdo a converter |
| Classe 1029 | 43 em 1 arquivo | — | **Identificada:** `NamedObject` do `Nano.resourceFile`, só com nome, sem conteúdo |
| Configurações globais do `mainData` (TimeManager, PhysicsManager etc.) | 1 de cada | Física em outro ritmo, raycast acertando trigger | **Ajustadas ao original (2026-11-17):** passo fixo 0,0334 s (era 0,02), raycast não acerta trigger (acertava), velocidade angular máxima 7 (era 50). Gravidade e quique já iguais |
| GUILayer, FlareLayer, Skybox, RenderTexture | 1 de cada (cena inicial) | GUILayer foi removido no 2019.3. O Skybox e a RenderTexture do minimapa ficam sem conversão | Skybox e RenderTexture no conversor. GUILayer descartado |

## 2. Riscos no código (contagens da varredura)

Só os riscos com ocorrências. Ids: R vem da pesquisa B, U da pesquisa A e P das lições do FusionFall.

| Id | Risco | Ocorrências | O que pode acontecer | Ação preventiva |
|---|---|---|---|---|
| R07 | Layout de struct no `Marshal` | 975 em 594 arquivos | **Resolvido por prova (2026-11-17).** No IL2CPP, a decodificação real (`PtrToStructure`, com marcadores nos deslocamentos do servidor) acerta 566 de 566 structs. O `Marshal.OffsetOf` informa errado em 69 delas, mas o jogo não usa essa função. Residual: o envio (`StructureToPtr`) não foi medido em separado | Testes: `LayoutDasStructs.cs` (editor), `VerificaEmpacotamento.cs` (`?layout=2`), `tools/varredura/layout_servidor.py` |
| R08 | `ByValTStr` e `CharSet` | 92 em 63 arquivos | Texto cortado no último caractere, ou com codificação errada | O mesmo teste do R07, mais uma conferência de nome com tamanho cheio |
| R09 | `Encoding.Default` | 10 em 7 arquivos | **Sem efeito (2026-11-17):** 5 decodificam só o IP (dígitos), 4 usam ASCII para gravar exportação, e os leitores `XDT`/`XDB` não têm chamador no jogo | Nenhuma |
| R06a | Texto de buffer fixo com `\0` no fim | 7 | Comparação e conversão falham (o caso do IP do shard) | Corte no primeiro `\0` nas 7 chamadas |
| R14, R19 | Cultura em número e comparação | 73 e 87 | **Resolvido (2026-11-17):** cultura invariante antes da primeira cena (`Compat/CulturaInvariante.cs`) | — |
| R12 | `WWW` e espera por `isDone` | 74 em 27 arquivos | Travada ou URL errada | Revisar os 27 arquivos. As URLs relativas já estão resolvidas |
| R13 | APIs do Web Player | 23 em 11 arquivos | Caminho do editor seguido por engano | Revisar os 11 arquivos |
| R03 | `Thread.Sleep` e espera bloqueante | 8 | Espera que não espera | Revisar as 8 chamadas |
| U07 | `active` | 43 em 14 arquivos | Lógica que espera filho ativo sob pai inativo | Revisar os 14 arquivos |
| U13 | Áudio | 41 em 11 arquivos | **Resolvido (2026-11-17):** no 2.5 o `AudioClip` não tem flag 3D (lido no typetree); o 3D vem do `m_RolloffFactor` da fonte, que o Compat já converte em `spatialBlend` em 17 dos 19 `AudioSource` criados em código. O conversor passou a ligar o clipe das fontes de som das cenas, que antes ficavam mudas | — |
| U05 | Partículas legadas no código | 35 em 4 arquivos | O código não acha o componente | Depende do conversor de partículas (M4) |
| U12 e U23 | Trigger, colisão e raycast | 10 e 17 | Não disparam sem colisores | Depende do conversor de colisores |
| U06 | GUIText e GUITexture | 10 em 2 arquivos | Componente removido no 2019.3 | A camada de compatibilidade já tem substitutos. Conferir o desenho |
| U16 | `Instantiate` | 78 | Clone inativo não roda `Awake` | Resolvido para assets (regra de ativo do conversor). Conferir os prefabs da cena |
| U17 | Carga de cena | 8 (`DongLoader`) | Cena aditiva separada, e `Destroy` não descarrega | Já está no M5 (`UnloadDong`) |
| U32 | Resolução e tela cheia | 98 | Tela cheia exige gesto do usuário | Revisar na rodada R1 |
| U36 | `PlayerPrefs` | 22 | Limite de 1 MB no navegador | Medir o tamanho |

## 3. Já resolvido (achado em execução e coberto por regra)

| Problema | Regra |
|---|---|
| Array de `ByValArray` menor que o `SizeConst` | `trocas.py`. A varredura de todas as structs achou só o caso do cookie |
| IP do shard com `\0` no fim | `trocas.py` (`csSocketManager.cs:83`) |
| GameObject de arquivo de assets salvo inativo | Conversor: só arquivo de cena usa o flag |
| `AssetBundle.Load` com tipo de componente | Camada de compatibilidade (`Load` e `PedidoDeAsset`) |
| URL relativa tratada como domínio | `trocas.py` (`./`) |
| Classe `Caching` ausente no WebGL | Não é usada pelo código (varredura: 0) |
| Clipes de animação legada | O conversor grava `legacy = true` |
| Camadas de terreno | O conversor cria `TerrainLayer` |

## 4. Configurações do projeto a conferir antes da execução

- **Suporte a exceções no WebGL:** "Full Without Stacktrace" durante o porte. Com "Explicitly Thrown Exceptions Only", uma `NullReferenceException` derruba o jogo (pesquisa B, item 10).
- **`m_AutoSyncTransforms`:** ligado, como no Unity antigo (pesquisa A, item 21).
- **`m_ReuseCollisionCallbacks`:** desligado (pesquisa A, item 22).
- **`m_UsePhysicalKeys`:** teclas pelo layout, e não pela posição física (pesquisa A, item 33).
- **Espaço de cor:** Gamma. Já está em Gamma, como recomenda o Pocket.

## 5. Ordem das ações preventivas

1. **Configurações do projeto** (seção 4). Barato, e evita uma classe inteira de falhas.
2. **Teste de layout das structs** (R07, R08). Um teste automático cobre os 975 usos.
3. **Conversor de colisores** (MeshCollider e TerrainCollider). É a maior lacuna de dados.
4. **Correções de texto e cultura** (R06a, R09, R14, R19). São regras pequenas e localizadas.
5. **Som 3D** (U13) no conversor de áudio.
6. **Identificar as classes de cena** sem nome (7, 29, 31, 35, 46, 63 e 1029).
7. Depois, o comando único com o tradutor de shaders (M3) e o conversor de partículas (M4).

As fontes de cada item estão nos relatórios das duas pesquisas, resumidos aqui. Inferências sem fonte não viraram ação.
