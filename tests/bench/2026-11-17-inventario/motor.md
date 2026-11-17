# Inventário — código e motor (subagente, 2026-11-17)

Só leitura. Scripts de medição no scratchpad da sessão (skins.py, tt.py, structs.py).

| ID | Problema | Evidência | Estado | Como resolver | Esforço |
|---|---|---|---|---|---|
| C01 | NRE em `cnPlayerCamera.LateUpdate` (115×): Skybox (classe 45) descartado; no original fica no objeto da câmera (mainData: Skybox pathID 44, objeto 39) | `S5Tile.cs:607`; `Inicio.unity` com 0 `!u!45`; `cnPlayerCamera.cs:310` | MEDIDO | `case 45` no `Nativo` com `AddComponent<Skybox>()` | P |
| C01b | O trecho 310–363 aplica neblina, céu, glow e céu da PayZone; não move a câmera. Posição errada tem outra origem | leitura | MEDIDO | — | — |
| C02 | M1 contou 163 NRE; hoje 115; 48 sem origem | m1-mundo/resultados.md | NÃO MEDIDO | medir de novo depois do C01 | P |
| C03 | `Shader.Find("shadow")` nulo → "Failed preloading shadow" | `ActorShadowCaster.cs:147,67`; shader fora de Always Included e de Resources | HIPÓTESE forte | incluir shaders do `Shader.Find` no build | P |
| C04 | Mesmo risco para 29 nomes de `Shader.Find` (16 Toon/Skin, 7 TerrainEngine, Internal-Colored) | 37 ocorrências em 4 arquivos | HIPÓTESE | mesma regra do C03 | P |
| C05 | "Unable to load font face" (3.379×), "No Font Asset" (15): IMGUI do 6.3 usa TextCore, e a fonte do 2.5 é só bitmap, sem dado de fonte | TextCoreTextEngineModule.dll; `m_FontData` vazio | MEDIDO (origem); HIPÓTESE (não desenha) | spike: FontAsset estático do TextCore com atlas e rects, ou TTF originais | G |
| C06 | `FonteDe` perde LineSpacing, Kerning, AsciiStartOffset, ConvertCase | `S5Tile.cs:842-865` | MEDIDO | copiar os campos | P |
| C07 | Estilos ausentes nas skins: o conversor lê `m_CustomStyles`, o 2.5 usa `customStyles` e `custom1..custom20`; 26 skins com 20 estilos sem nome; o código pede 263 estilos | `S5Tile.cs:905` | MEDIDO | ler os campos certos | P |
| C08 | JS_FileSystem_Sync deprecated | FileSystem.js:11-14 | MEDIDO | `autoSyncPersistentDataPath = true` na página | P |
| C09 | Travadas de ~36 s: `PedidoDeAsset` carrega na hora, `isDone` sempre true | `Compat25.cs:123-138` | MEDIDO (travada); HIPÓTESE (causa) | `AssetBundleRequest` real e espera por corrotina | G |
| C10 | Atenuação de áudio aproximada; `maxVolume` vira `volume` | `Compat25.cs:252-262` | HIPÓTESE | curva custom com a fórmula do 2.x | M |
| C11 | `GUIClip.Unclip` aproximado | `Compat25.cs:269`; `AvatarUtil.cs:702` | NÃO MEDIDO | testar dentro de janela | P |
| C12 | `TerrainData.GetSubMesh` reescrito | `Compat25.cs:171` | NÃO MEDIDO | comparar malha com o original | M |
| C13 | Lightmap do terreno sempre nulo (`LightmapsDeTerreno` sem escritor) | grep: 0 | MEDIDO | o conversor preenche na carga | P |
| C14 | `SetTexturePivot` só grava `_MainTex_Pivot`; minimapa sem `_DecalTex` | `Compat25.cs:147` | HIPÓTESE | pivô no shader portado do minimapa | M |
| C15 | `BlurConeTap` e 7 `Blit*` caem em `Hidden/Internal-Colored` | `ImageEffects.cs:19,33-39`; `BlurEffect.cs:21` | MEDIDO | portar os 8 shaders | P |
| C16 | `GameObject.active` e `SetActiveRecursively` (43 usos): semântica do 2.5 diferente | riscos.py U07 | HIPÓTESE | revisar cada uso | M |
| C17 | `UnloadDong` só destrói a raiz, sem descarregar cena e bundle | `DongLoader.cs:877-880` | NÃO MEDIDO | descarregar cena aditiva e bundle | M |
| C18 | Build com 38 cenas-tile; 170 prefabs | `derived/webgl-login`; `DongLoader.cs:1352` | MEDIDO | comando único gera as 170 | M |
| C19 | Atraso do LateAwake ignorado | `Compat25.cs:240` | HIPÓTESE | medir ordem de inicialização | P |
| C20 | `ParticleEmitter` ignora tamanho, velocidade e taxa mudados em execução (35 usos) | `Compat/ParticleEmitter.cs:19-36` | MEDIDO (leitura) | repassar os campos | M |
| C21 | `GUIText`/`GUITexture` não desenham (só FPS e vídeo usam) | `Compat/GUIText.cs` | MEDIDO | OnGUI ou aceitar | P |
| C22 | `MovieTexture` stub | `cnMoviePlayer.cs:79-83` | MEDIDO | `VideoPlayer` se houver vídeo | M |
| C23 | GUILayer, FlareLayer, RenderTexture sem conversor | inventario_dados.py | MEDIDO | FlareLayer e RenderTexture no `Nativo` | P |
| C24 | `ExternalCall` (15): PageOut, HomePage etc. só registram no console; sair do jogo não faz nada | `index.html:12`; `cnGUINanocom.cs:2226` | MEDIDO | implementar na página | P |
| C25 | `Thread.Sleep` no WebGL | `GameFrame.cs:1034` e mais 5 | NÃO MEDIDO | corrotina ou remover | P |
| C26 | `Screen.lockCursor` (89), tela cheia: exigem gesto no navegador | grep | NÃO MEDIDO | testar câmera com botão direito | M |
| C27 | `Reporter` envia para fusionfall.com | `Reporter.cs:337` | HIPÓTESE | desligar o envio | P |
| C28 | `Application.OpenURL` para sites mortos | `CnServerSelectionMode.cs:153,158` | MEDIDO | trocar ou desligar | P |
| C29 | PlayerPrefs (limite 1 MB) | 44 usos | NÃO MEDIDO | medir tamanho | P |
| C30 | `StructureToPtr` só provado nos pacotes do M1 | `csSocketData.cs:68` | MEDIDO em parte | teste de ida das 566 structs | M |
| C31 | Falso negativo do R20 no riscos.py | regex | MEDIDO | corrigir regex | P |
| C32 | Reflexão e SendMessage (219) sob o linker do IL2CPP; sem `link.xml` | grep | HIPÓTESE | `link.xml` com Assembly-CSharp* | P |
| C33 | System.IO no WebGL | `AssetLoader.cs:1628`; `AssetData.cs:162` | NÃO MEDIDO | confirmar que o caminho Web não chama | P |
| C34 | Física PhysX 2 → 5 (CharacterController, degrau, rampa) | 17 consultas, 10 triggers | NÃO MEDIDO | teste de jogabilidade | M |
| C35 | Áudio só depois de gesto do usuário | — | NÃO MEDIDO | testar o primeiro som | P |
| C36 | Chat e TextField com acento | 55 OnGUI | NÃO MEDIDO | teste de digitação | P |

Nota: `inventario_dados.py` marca 12, 15, 26 e 64 como "SEM CONVERSOR" — dado velho; o `Nativo` já trata (`S5Tile.cs:588,604-606`).

## Provado

Compilação (S4); rede WebSocket até `PC_MOVE` (M1); cifra (20.000 pacotes); `PtrToStructure` 566/566; `StructureToPtr` nos pacotes do M1; correções IL2CPP do cookie e do IP; cultura invariante; URL relativa; `Load` com tipo componente; `WWWCached` com dependências; física (passo, triggers, sync); exceções com pilha; cena inicial 8/8 scripts; Input antigo com os eixos; APIs obsoletas presentes no CoreModule do 6.3; som 3D por rolloff (curva aproximada).
