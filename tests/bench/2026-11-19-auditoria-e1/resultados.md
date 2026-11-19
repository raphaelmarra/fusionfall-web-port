# Auditoria E1 — inventário de API (Unity 2.5 web player → Unity 6 WebGL)

Gerado por `python3 -I tools/auditoria/e1_api.py`. Não edite à mão: rode o script de novo.

## Método

- **Lista completa:** o IL dos 3 assemblies originais (`derived/beta-20100104/main`), desmontado pelo `ilspycmd -il` (cache em `derived/auditoria-e1/il`). Cada instrução que referencia `UnityEngine.*` ou um `System.*` sensível conta um uso.
- **Usos** = instruções no IL original. **Linhas** = ocorrências no `client/` atual, nos arquivos das classes que usam o membro (busca por texto; `Compat/` e `Rede/` ficam fora).
- **Reconciliação:** membro do original sem texto no `client/` precisa de troca registrada; o script falha se não tiver. Cada troca com marca é contada no `client/` e comparada com os usos do IL.
- **ev:** `medido` = valor ou código lido no build, no motor do Unity 6 ou numa rodada; `leitura` = lido no código do projeto; `suposto` = sem conferência. Nenhum comportamento do web player 2.5 foi conferido em binário (não há UnityEngine 2.5 no projeto).
- **Fontes:** FJS = `derived/webgl-ptr/Build/webgl-ptr.framework.js`; MOTOR = DLLs gerenciadas do WebGL do Unity 6000.3.28f1 (`PlaybackEngines/WebGLSupport/Managed`), decompiladas em `derived/auditoria-e1/motor-webgl`; PAG = `derived/webgl-ptr/index.html`.
- **Versão lida (o build muda depois do patch de qualidade):** FJS md5 01f7d6c0eead, PAG md5 a242c0ab2cd7; relatório de 2026-11-19. Os fatos FJS, PAG e MOTOR são texto fixo nas regras do script: confira de novo se esses arquivos mudarem.

## Contagem por grupo

| Grupo | Significado | Membros | Usos no IL | Unity | .NET |
|---|---|---:|---:|---:|---:|
| 4 | diferente no WebGL, não tratado | 34 | 323 | 26 | 8 |
| 3 | aproximado (marca APROXIMAÇÃO) | 6 | 28 | 6 | 0 |
| 3s | stub ou aproximação sem marca | 23 | 72 | 23 | 0 |
| 2 | trocado | 65 | 1403 | 44 | 21 |
| 1 | igual | 672 | 31310 | 619 | 53 |
| 0 | sem análise | 0 | 0 | 0 | 0 |
| — | total | 800 | 33136 | 718 | 82 |

Total = 776 membros do IL + 20 tipos citados sem membro (`Tipo::(tipo)`) + 4 mensagens do motor (`Mensagem::Nome`, 'usos' = definições).

Reconciliação: OK por texto (todo membro ausente no client tem troca registrada); homônimos de membro de instância não conferidos. Os zeros declarados e a lista valem para o IL original; API acrescentada pelo porte (Compat, Rede) fica fora.

### Grau de prova por grupo (membros)

| Grupo | deduzido de medição | leitura | medido | misto | suposto |
|---|---:|---:|---:|---:|---:|
| 4 | 3 | 0 | 2 | 7 | 22 |
| 3 | 0 | 6 | 0 | 0 | 0 |
| 3s | 0 | 23 | 0 | 0 | 0 |
| 2 | 0 | 48 | 16 | 1 | 0 |
| 1 | 0 | 24 | 8 | 1 | 639 |

misto = parte medida (código do motor ou build), parte suposta (efeito no jogo ou comportamento do 2.5).

Leitura: o grupo 1 é, na maior parte, **suposto**. Ele diz 'sem diferença conhecida pela plataforma', não 'provado igual'.

## Grupo 4 — diferente no WebGL e não tratado

| Membro | Usos | Arquivos | Grav. | ev | Efeito provável | Fonte | Correção proposta (sem mudar a lógica original) | Decisão ou patch existente |
|---|---:|---|---|---|---|---|---|---|
| `SystemInfo::get_graphicsMemorySize`<br>`SystemInfo::get_systemMemorySize` | 6 | cnOption.cs (6) | alta | deduzido de medição | a escolha GoodPerformance implica memória de vídeo ≥ 256 e (vídeo < 512 ou memória < 2000); valor exato não lido: mesma escolha de qualidade do processorCount. Pela dedução, o patch de núcleos sozinho leva a GoodQuality ou Balanced, não a BestQuality | dedução da regra em cnOption.cs:425-445 com fVisibility 0,25; MOTOR: nativo (GetGraphicsMemorySize, GetPhysicalMemoryMB) | ler o valor com a linha [sistema] do patch; se < 512/2000, RM decide o valor da máquina de referência | patch registra o valor bruto; decisão do valor pendente |
| `SystemInfo::get_processorCount` | 3 | cnOption.cs (3) | alta | deduzido de medição | valor no WebGL deduzido de far=200 medido (vale se a rodada começou sem opção salva, não conferido): cnOption.GetCurrentLevel escolhe GoodPerformance (fVisibility 0,25, câmera a 200 m) em vez de BestQuality (600 m); objetos comuns somem a 100 m em vez de 350 m | tests/bench/2026-11-19-nevoa/rodada-nevoa.txt (far=200 → fVisibility 0,25 pela tabela de cnOption.cs:83-89); FJS sem hardwareConcurrency | Compat25.ProcessorCount lendo navigator.hardwareConcurrency, por regra no trocas.py; cnOption fica igual | patch pronto e aprovado, não aplicado: derived/pendente/qualidade/aplica.py |
| `Screen::get_lockCursor`<br>`Screen::set_lockCursor` | 87 | cnCashmallMode.cs (12), cnMissionJournal.cs (10), cnUpsell.cs (10), NanoFreeTuningMode.cs (8) +21 | média | misto | no Unity 6 vira Cursor.lockState + Cursor.visible: pointer lock do navegador: só depois de clique, Esc solta, e o Chrome atrasa um novo bloqueio; giro de câmera com o botão direito pode falhar ou deixar o cursor visível | MOTOR Screen.lockCursor (decompilado); FJS requestPointerLock; regra do web player 2.5 sobre o clique: suposto | teste de câmera no robô; se falhar, tratar na Compat sem mudar a lógica | C26 aberto |
| `PlayerPrefs::GetFloat`<br>`PlayerPrefs::GetInt`<br>`PlayerPrefs::GetString`<br>`PlayerPrefs::SetFloat`<br>`PlayerPrefs::SetInt`<br>`PlayerPrefs::SetString` | 44 | ConfigurableInput.cs (20), cnOption.cs (15), CnLoginMode.cs (5), Logger.cs (2) +1 | média | suposto | WebGL guarda os PlayerPrefs em /idbfs (IndexedDB) e a página liga autoPersist (medido: FJS e PAG autoSyncPersistentDataPath=true); o jogo nunca chama PlayerPrefs.Save (0 no IL, medido); falta saber se o Unity grava o arquivo a cada Set sem Save: opções gráficas, resolução e dados salvos podem se perder ao fechar a aba; limite de 1 MB | IL: 0 referências a PlayerPrefs::Save; persistência no WebGL sem Save não conferida | teste: gravar opção, recarregar a página, ler. Se perder: PlayerPrefs.Save na Compat depois de cada Set (troca) | U36 e C29: 'medir' |
| `GameObject::SetActiveRecursively`<br>`GameObject::get_active`<br>`GameObject::set_active` | 36 | InventoryManagerScript.cs (16), CnCharCreationMode.cs (9), DamageMotion.cs (5), EpTrigger.cs (4) +6 | média | misto | diferença de versão do Unity (mudou no 4.0), não do WebGL. Unity 6: get = IsActive (na hierarquia), set = SetSelfActive, SetActiveRecursively obsoleto. A troca de Component.active no trocas.py usa activeSelf, que não é o mesmo que IsActive: no 2.5 o filho seguia ativo sob pai inativo; no 6 o pai inativo desliga os filhos. Objetos, efeitos ou janelas podem sumir ou continuar ativos de forma diferente do original | MOTOR GameObject.active e SetActiveRecursively (decompilado); riscos.py U07 (43 usos em 14 arquivos) | revisar cada uso; se preciso, Compat com a semântica do 2.5 (ativo só do próprio objeto) | U07 e C16 abertos (hipótese) |
| `Screen::SetResolution`<br>`Screen::get_currentResolution`<br>`Screen::get_fullScreen`<br>`Screen::get_resolutions` | 19 | cnOption.cs (12), cnOptionMode.cs (3), GameFrame.cs (2) | média | suposto | tela cheia no navegador só com gesto do usuário; resolução da tela vista pelo canvas: cnOption.Apply pede tela cheia sem gesto (não acontece ou acontece no clique seguinte); a lista de resoluções do menu de opções muda; SetResolution muda o buffer com o canvas de tamanho fixo (imagem esticada) | FJS requestFullscreen (14 ocorrências, ligado a eventos); PAG matchWebGLToCanvasSize=false, devicePixelRatio=1 | medir na rodada; se divergir, a página ajusta o canvas à resolução pedida (sem mudar o cnOption) | U32 e C26: 'revisar na R1' |
| `Application::ExternalCall` | 15 | cnGUINanocom.cs (3), AssetLoader.cs (2), GameFrame.cs (2), Reporter.cs (1) +7 | média | medido | Unity 6 monta 'Funcao(args);' e faz eval com try/catch: HomePage, PageOut, PayPage, MarkProgress, downloadTrackingStarted e authDoCallback só registram no console: sair do jogo e voltar ao site não fazem nada; o login da página depende do autologin.js | MOTOR Application.ExternalCall/BuildInvocationForArguments; FJS _JS_Eval_EvalJS; PAG linha 13 (funções que só registram) | implementar as 6 funções na página (index.html), sem tocar no client | C24 (tests/bench/2026-11-17-inventario/motor.md) aberto |
| `Input::GetKey`<br>`Input::GetKeyDown`<br>`Input::GetKeyUp`<br>`Input::get_anyKeyDown` | 40 | cnQuickSlot.cs (9), ConfigurableInput.cs (7), cnMainGame.cs (4), CnGuiChat.cs (3) +7 | baixa | suposto | teclas reservadas pelo navegador e IME: Ctrl+W, Ctrl+T, F5, F11 não chegam ao jogo; acento e IME no chat podem divergir | comportamento padrão do navegador; não medido | teste de digitação (C36) | C36 aberto |
| `System.DateTime::ToLocalTime`<br>`System.DateTime::get_Now`<br>`System.TimeZone::get_CurrentTimeZone`<br>`System.TimeZone::get_StandardName` | 21 | Panel_EmailList.cs (6), cnMissionNode.cs (3), GameFrame.cs (2), cnMissionManager.cs (2) +5 | baixa | suposto | fuso no IL2CPP do WebGL: hora local mostrada (prazo de item 'At hh:mm tt <fuso>' em EquipPopup/UnequipPopup/BagicPopup, correio, missões) pode sair em UTC ou sem nome de fuso; intervalos medidos por diferença de DateTime.Now não mudam | FJS tem _tzset_js e getTimezoneOffset (hora local provável); nome do fuso no IL2CPP não conferido | medir: um Debug.Log de DateTime.Now e TimeZone.StandardName na sonda G1 | nenhuma |
| `WWW::.ctor` | 17 | AssetLoader.cs (5), CnLoginMode.cs (4), GameFrame.cs (4), Reporter.cs (2) +2 | baixa | misto | URL absoluta para outro site exige CORS no navegador (no web player era crossdomain.xml: suposto): Reporter.cs:337 envia para http://www.fusionfall.com/tools/scripts/track_relay.php: bloqueado (site morto e sem CORS); as outras URLs são relativas ou lidas de arquivo da página | Reporter.cs:337 (leitura); regra de CORS do navegador | desligar o envio ou apontar para a página (C27) | C27 aberto |
| `AudioSource::Play` | 17 | SoundUtil.cs (5), cnMoviePlayer.cs (5), AnimationEventHandler.cs (2), cntutorialscript.cs (2) +7 | baixa | suposto | o navegador só libera o áudio depois do primeiro gesto: música e sons antes do primeiro clique ou tecla não tocam ou atrasam | FJS _JS_Sound_ResumeIfNeeded (retoma o AudioContext no gesto) | aceitar (o login exige clique) ou tela 'clique para jogar' na página | C35 aberto |
| `System.Threading.Thread::Sleep` | 7 | cnGUINanocom.cs (3) | baixa | medido | 7 chamadas no original: 3 viraram Compat25.Dorme por edição manual (sem regra no trocas.py), 1 sumiu com o csSocket reescrito, 3 seguem como Thread.Sleep: cnGUINanocom.cs:2230, 2279, 2329: a pausa de 2 s depois de PageOut/HomePage/PayPage some; o jogo segue na hora | spike 4a (Thread.Sleep volta na hora no WebGL, citado na Compat25.Dorme); contagem deste script | regra no trocas.py: Thread.Sleep( → Compat25.Dorme( (cobre as 6 e confere por contagem) | C25 aberto; Dorme existe |
| `Application::OpenURL` | 7 | CnLoginMode.cs (5), CnServerSelectionMode.cs (2) | baixa | misto | WebGL abre com window.open(url, '_blank'): abre em outra aba ou é barrado pelo bloqueador de pop-up (chamada fora do gesto: suposto); as URLs são de sites mortos | FJS _JS_Eval_OpenURL | decisão do RM sobre destino dos links (C28) | C28 aberto |
| `Application::get_dataPath` | 2 | AssetLoader.cs (1), CnLoginMode.cs (1) | baixa | suposto | no WebGL é a URL da pasta do arquivo de dados: só no caminho de reserva (AssetLoader.cs:1168, assetInfo vazio) e no ramo do editor (CnLoginMode.cs:418); a pasta pode ser Build/ em vez da pasta da página | valor no build não medido; a página serve assetInfo.php (caminho de reserva não usado hoje) | medir com a sonda G1; se divergir, nada a fazer enquanto assetInfo.php existir | nenhuma |
| `Application::Quit` | 1 | CnLoginMode.cs (1) | baixa | suposto | comportamento do Quit no WebGL do Unity 6 não conferido (no web player era ignorado: suposto): CnLoginMode.cs:948, depois do OpenURL de saída: o jogo pode parar na aba | MOTOR: Quit(int) nativo, sem corpo gerenciado | medir no robô (botão sair da tela de login) | nenhuma |
| `Mensagem::OnApplicationQuit` | 1 | cnNetworkManager.cs (1) | baixa | suposto | mensagem definida pelo jogo; no WebGL não roda ao fechar a aba: cnNetworkManager.cs:120 desconecta do servidor; sem ela, o servidor só percebe a saída por tempo esgotado | comportamento do navegador (fechar aba não dá tempo ao laço do Unity); não medido | a página chama SendMessage('...', 'OnApplicationQuit') no evento pagehide | nenhuma |

## Grupo 3 — aproximado (marca APROXIMAÇÃO)

| Membro | Usos IL | Linhas client | Marcas da troca no client | ev | Nota |
|---|---:|---:|---|---|---|
| `AssetBundle::LoadAsynchronous` | 3 | 3 |  | leitura | PedidoDeAsset: carga síncrona (APROXIMAÇÃO); travadas de ~36 s medidas (C09) |
| `AssetBundleRequest::get_asset` | 2 | 2 |  | leitura | PedidoDeAsset: carga síncrona (APROXIMAÇÃO); travadas de ~36 s medidas (C09) |
| `AudioSource::set_maxVolume` | 3 | 0 | 3 (`Compat25\.SetMaxVolume\(`) | leitura | Compat25.SetMaxVolume vira volume (APROXIMAÇÃO, C10) |
| `AudioSource::set_rolloffFactor` | 17 | 0 | 17 (`Compat25\.SetRolloffFactor\(`) | leitura | Compat25.SetRolloffFactor (APROXIMAÇÃO, C10) |
| `GUIClip::Unclip` | 1 | 0 | 1 (`Compat25\.GUIClipUnclip\(`) | leitura | Compat25.GUIClipUnclip pela matriz da GUI (APROXIMAÇÃO, C11) |
| `TerrainData::GetSubMesh` | 2 | 2 |  | leitura | Compat25Extensoes.GetSubMesh reescrito (APROXIMAÇÃO, C12) |

## Grupo 3s — stub ou aproximação sem marca

| Membro | Usos IL | Linhas client | Marcas da troca no client | ev | Nota |
|---|---:|---:|---|---|---|
| `Application::LoadLevelAdditiveAsynchronous` | 2 | 0 | 2 (`Compat25\.LoadLevelAdditiveAsynchronous\(`) | leitura | Compat25.LoadLevelAdditiveAsynchronous descarta o atraso do LateAwake (C19) |
| `Component::get_guiText` | 2 | 0 | 2 (`GetComponent<GUIText>\(\)`) | leitura | classe GUIText da Compat não desenha (C21); usado só no FrameRateCounter |
| `Component::get_guiTexture` | 6 | 0 | 6 (`GetComponent<GUITexture>\(\)`) | leitura | classe GUITexture da Compat não desenha (C21); usada no cnMoviePlayer |
| `Component::get_particleEmitter` | 5 | 0 | 5 (`GetComponent<ParticleEmitter>\(\)`) | leitura | classe ParticleEmitter da Compat repassa ao ParticleSystem; ignora mudanças de tamanho e velocidade em execução (C20) |
| `GUIText::set_text` | 1 | 1 |  | leitura | classe GUIText da Compat não desenha (C21); usado só no FrameRateCounter |
| `GUITexture::get_texture` | 4 | 5 |  | leitura | classe GUITexture da Compat não desenha (C21); usada no cnMoviePlayer |
| `GUITexture::set_pixelInset` | 1 | 1 |  | leitura | classe GUITexture da Compat não desenha (C21); usada no cnMoviePlayer |
| `GUITexture::set_texture` | 1 | 5 |  | leitura | classe GUITexture da Compat não desenha (C21); usada no cnMoviePlayer |
| `Material::.ctor` | 23 | 13 | 12 (`Compat25\.MaterialFromSource\(`) | leitura | 12 dos 23 usos passam pela Compat25.MaterialFromSource; sem o shader cai em Hidden/Internal-Colored (8 efeitos, C15) |
| `Material::SetTexturePivot` | 9 | 9 |  | leitura | extensão da Compat25 grava só o vetor <prop>_Pivot (C14) |
| `MovieTexture::Play` | 2 | 5 |  | leitura | MovieTexture e Compat25.MovieDeWWW: não tocam nada e dizem 'pronto' (C22) |
| `MovieTexture::Stop` | 1 | 2 |  | leitura | MovieTexture e Compat25.MovieDeWWW: não tocam nada e dizem 'pronto' (C22) |
| `MovieTexture::get_audioClip` | 1 | 1 |  | leitura | MovieTexture e Compat25.MovieDeWWW: não tocam nada e dizem 'pronto' (C22) |
| `MovieTexture::get_isPlaying` | 1 | 1 |  | leitura | MovieTexture e Compat25.MovieDeWWW: não tocam nada e dizem 'pronto' (C22) |
| `MovieTexture::get_isReadyToPlay` | 1 | 1 |  | leitura | MovieTexture e Compat25.MovieDeWWW: não tocam nada e dizem 'pronto' (C22) |
| `ParticleEmitter::Emit` | 1 | 1 |  | leitura | classe ParticleEmitter da Compat repassa ao ParticleSystem; ignora mudanças de tamanho e velocidade em execução (C20) |
| `ParticleEmitter::get_particleCount` | 1 | 1 |  | leitura | classe ParticleEmitter da Compat repassa ao ParticleSystem; ignora mudanças de tamanho e velocidade em execução (C20) |
| `ParticleEmitter::set_emit` | 3 | 3 |  | leitura | classe ParticleEmitter da Compat repassa ao ParticleSystem; ignora mudanças de tamanho e velocidade em execução (C20) |
| `ParticleEmitter::set_maxEnergy` | 1 | 1 |  | leitura | classe ParticleEmitter da Compat repassa ao ParticleSystem; ignora mudanças de tamanho e velocidade em execução (C20) |
| `ParticleEmitter::set_minEnergy` | 1 | 1 |  | leitura | classe ParticleEmitter da Compat repassa ao ParticleSystem; ignora mudanças de tamanho e velocidade em execução (C20) |
| `Resources::GarbageCollectAssets` | 2 | 0 | 2 (`Compat25\.GarbageCollectAssets\(`) | leitura | Compat25.GarbageCollectAssets ignora o limite pedido |
| `TerrainData::get_lightmap` | 2 | 0 | 2 (`Compat25\.GetTerrainLightmap\(`) | leitura | Compat25.GetTerrainLightmap: dicionário sem escritor, sempre nulo (C13) |
| `WWW::get_movie` | 1 | 0 | 1 (`Compat25\.MovieDeWWW\(`) | leitura | MovieTexture e Compat25.MovieDeWWW: não tocam nada e dizem 'pronto' (C22) |

## Grupo 2 — trocado

| Membro | Usos IL | Linhas client | Marcas da troca no client | ev | Nota |
|---|---:|---:|---|---|---|
| `Application::PreloadAndGarbageCollect` | 2 | 0 | 2 (`Compat25\.PreloadAndGarbageCollect\(`) | leitura | trocas.py |
| `Application::get_platform` | 15 | 9 |  | leitura | trocas.py: WebPlayer → WebGLPlayer (8 constantes no client) |
| `AssetBundle::Load` | 3 | 8 |  | leitura | extensão da Compat25: Load(nome, tipo) devolve o componente da raiz, como no 2.5 |
| `AsynchronousOperation::get_isDone` | 34 | 35 |  | leitura | classe da pasta Compat: AsynchronousOperation envolve AsyncOperation |
| `Camera::get_mainCamera` | 1 | 0 | 102 (`\bCamera\.main\b`) | medido | atualizador de API do Unity (fora do trocas.py): Camera.mainCamera → Camera.main |
| `Camera::set_fov` | 1 | 0 | 3 (`\bfieldOfView\b`) | medido | atualizador de API do Unity (fora do trocas.py): fov → fieldOfView |
| `Component::get_active` | 3 | 0 | 3 (`\.gameObject\.activeSelf`) | leitura | trocas.py: ((Component)x).active → .gameObject.activeSelf |
| `Component::get_animation` | 121 | 0 | 185 (`GetComponent<Animation>\(\)`) | medido | atualizador de API do Unity (fora do trocas.py): .animation → GetComponent<Animation>() |
| `Component::get_audio` | 30 | 0 | 126 (`GetComponent<AudioSource>\(\)`) | medido | atualizador de API do Unity (fora do trocas.py): .audio → GetComponent<AudioSource>() |
| `Component::get_camera` | 13 | 0 | 20 (`GetComponent<Camera>\(\)`) | medido | atualizador de API do Unity (fora do trocas.py): .camera → GetComponent<Camera>() |
| `Component::get_renderer` | 49 | 0 | 51 (`GetComponent<Renderer>\(\)`) | medido | atualizador de API do Unity (fora do trocas.py): .renderer → GetComponent<Renderer>() |
| `Component::get_rigidbody` | 13 | 0 | 13 (`GetComponent<Rigidbody>\(\)`) | medido | atualizador de API do Unity (fora do trocas.py): .rigidbody → GetComponent<Rigidbody>() |
| `Font::(tipo)` | 156 | 6 |  | leitura | classe da pasta Compat: FontesBitmap monta o FontAsset de bitmap para o IMGUI (C05) |
| `GL::SetRevertBackfacing` | 2 | 0 | 2 (`GL\.invertCulling`) | medido | atualizador de API do Unity (fora do trocas.py): → GL.invertCulling (MOTOR: UnityUpgradable) |
| `GameObject::get_animation` | 64 | 0 | 185 (`GetComponent<Animation>\(\)`) | medido | atualizador de API do Unity (fora do trocas.py): .animation → GetComponent<Animation>() |
| `GameObject::get_audio` | 96 | 0 | 126 (`GetComponent<AudioSource>\(\)`) | medido | atualizador de API do Unity (fora do trocas.py): .audio → GetComponent<AudioSource>() |
| `GameObject::get_camera` | 7 | 0 | 20 (`GetComponent<Camera>\(\)`) | medido | atualizador de API do Unity (fora do trocas.py): .camera → GetComponent<Camera>() |
| `GameObject::get_renderer` | 2 | 0 | 51 (`GetComponent<Renderer>\(\)`) | medido | atualizador de API do Unity (fora do trocas.py): .renderer → GetComponent<Renderer>() |
| `LayerMask::NameToLayer` | 14 | 14 |  | leitura | trocas.py: inicializador estático vira propriedade; o valor é o mesmo |
| `ParticleRenderer::get_heightCurve` | 1 | 2 |  | leitura | classe da pasta Compat: ParticleRenderer repassa curvas e uvTiles ao ParticleSystem |
| `ParticleRenderer::get_uvAnimationCycles` | 1 | 1 |  | leitura | classe da pasta Compat: ParticleRenderer repassa curvas e uvTiles ao ParticleSystem |
| `ParticleRenderer::get_widthCurve` | 2 | 3 |  | leitura | classe da pasta Compat: ParticleRenderer repassa curvas e uvTiles ao ParticleSystem |
| `ParticleRenderer::set_heightCurve` | 1 | 2 |  | leitura | classe da pasta Compat: ParticleRenderer repassa curvas e uvTiles ao ParticleSystem |
| `ParticleRenderer::set_uvTiles` | 1 | 1 |  | leitura | classe da pasta Compat: ParticleRenderer repassa curvas e uvTiles ao ParticleSystem |
| `ParticleRenderer::set_widthCurve` | 1 | 3 |  | leitura | classe da pasta Compat: ParticleRenderer repassa curvas e uvTiles ao ParticleSystem |
| `QualitySettings::set_masterTextureLimit` | 3 | 0 | 3 (`globalTextureMipmapLimit`) | medido | atualizador de API do Unity (fora do trocas.py): → globalTextureMipmapLimit (MOTOR: UnityUpgradable) |
| `Resources::LoadAssetAtPath` | 10 | 0 | 10 (`Compat25\.EditorLoadAssetAtPath\(`) | leitura | atualizador de API do Unity (fora do trocas.py) (→ UnityEditor.AssetDatabase) e depois trocas.py (→ Compat25.EditorLoadAssetAtPath, nulo no build, como no web player) |
| `RuntimePlatform::(tipo)` | 15 | 9 |  | leitura | trocas.py: WebPlayer → WebGLPlayer (ver 'Constantes de enum') |
| `Screen::get_height` | 311 | 299 |  | leitura | página: PAG fixa devicePixelRatio=1 e matchWebGLToCanvasSize=false; tamanho do buffer em pixels. Igual ao 2.5: suposto |
| `Screen::get_width` | 290 | 290 |  | leitura | página: PAG fixa devicePixelRatio=1 e matchWebGLToCanvasSize=false; tamanho do buffer em pixels. Igual ao 2.5: suposto |
| `ScriptableObject::.ctor` | 12 | 12 |  | leitura | trocas.py: new X() → ScriptableObject.CreateInstance<X>() |
| `Shader::Find` | 37 | 37 |  | misto | configuração do projeto: 27 dos 28 nomes estão em Always Included (GraphicsSettings.asset); o que falta (SkinnedToonShading_vertexColorAD) também faltava no original segundo Editor/Migracao/Migracao.cs:168 (leitura) |
| `System.Globalization.CultureInfo::get_DateTimeFormat` | 3 | 3 |  | leitura | classe da pasta Compat: CulturaInvariante força a cultura invariante antes da primeira cena (R14, R19) |
| `System.Globalization.CultureInfo::get_InvariantCulture` | 3 | 3 |  | leitura | classe da pasta Compat: CulturaInvariante força a cultura invariante antes da primeira cena (R14, R19) |
| `System.Net.IPAddress::Parse` | 1 | 1 | 1 (`szIPAddress\.TrimEnd\(`) | leitura | trocas.py: regra 'IP sem zeros finais' (TrimEnd do \0 do array fixo) |
| `System.Net.Sockets.NetworkStream::Close` | 1 | 3 |  | leitura | edição manual (fora do trocas.py): csSocket reescrito sobre ITransporte (Rede/Transporte.cs): WebSocket no WebGL, TCP no editor; provado até PC_MOVE (M1) |
| `System.Net.Sockets.NetworkStream::Read` | 2 | 1 |  | leitura | edição manual (fora do trocas.py): csSocket reescrito sobre ITransporte (Rede/Transporte.cs): WebSocket no WebGL, TCP no editor; provado até PC_MOVE (M1) |
| `System.Net.Sockets.NetworkStream::Write` | 1 | 0 |  | leitura | edição manual (fora do trocas.py): csSocket reescrito sobre ITransporte (Rede/Transporte.cs): WebSocket no WebGL, TCP no editor; provado até PC_MOVE (M1) |
| `System.Net.Sockets.NetworkStream::get_CanRead` | 2 | 0 |  | leitura | edição manual (fora do trocas.py): csSocket reescrito sobre ITransporte (Rede/Transporte.cs): WebSocket no WebGL, TCP no editor; provado até PC_MOVE (M1) |
| `System.Net.Sockets.NetworkStream::get_CanWrite` | 1 | 0 |  | leitura | edição manual (fora do trocas.py): csSocket reescrito sobre ITransporte (Rede/Transporte.cs): WebSocket no WebGL, TCP no editor; provado até PC_MOVE (M1) |
| `System.Net.Sockets.NetworkStream::get_DataAvailable` | 2 | 0 |  | leitura | edição manual (fora do trocas.py): csSocket reescrito sobre ITransporte (Rede/Transporte.cs): WebSocket no WebGL, TCP no editor; provado até PC_MOVE (M1) |
| `System.Net.Sockets.TcpClient::.ctor` | 1 | 0 |  | leitura | edição manual (fora do trocas.py): csSocket reescrito sobre ITransporte (Rede/Transporte.cs): WebSocket no WebGL, TCP no editor; provado até PC_MOVE (M1) |
| `System.Net.Sockets.TcpClient::Close` | 4 | 5 |  | leitura | edição manual (fora do trocas.py): csSocket reescrito sobre ITransporte (Rede/Transporte.cs): WebSocket no WebGL, TCP no editor; provado até PC_MOVE (M1) |
| `System.Net.Sockets.TcpClient::Connect` | 1 | 2 |  | leitura | edição manual (fora do trocas.py): csSocket reescrito sobre ITransporte (Rede/Transporte.cs): WebSocket no WebGL, TCP no editor; provado até PC_MOVE (M1) |
| `System.Net.Sockets.TcpClient::Finalize` | 1 | 0 |  | leitura | edição manual (fora do trocas.py): csSocket reescrito sobre ITransporte (Rede/Transporte.cs): WebSocket no WebGL, TCP no editor; provado até PC_MOVE (M1) |
| `System.Net.Sockets.TcpClient::GetStream` | 4 | 0 |  | leitura | edição manual (fora do trocas.py): csSocket reescrito sobre ITransporte (Rede/Transporte.cs): WebSocket no WebGL, TCP no editor; provado até PC_MOVE (M1) |
| `System.Net.Sockets.TcpClient::get_Active` | 1 | 0 |  | leitura | edição manual (fora do trocas.py): csSocket reescrito sobre ITransporte (Rede/Transporte.cs): WebSocket no WebGL, TCP no editor; provado até PC_MOVE (M1) |
| `System.Net.Sockets.TcpClient::set_ReceiveBufferSize` | 1 | 0 |  | leitura | edição manual (fora do trocas.py): csSocket reescrito sobre ITransporte (Rede/Transporte.cs): WebSocket no WebGL, TCP no editor; provado até PC_MOVE (M1) |
| `System.Net.Sockets.TcpClient::set_SendBufferSize` | 1 | 0 |  | leitura | edição manual (fora do trocas.py): csSocket reescrito sobre ITransporte (Rede/Transporte.cs): WebSocket no WebGL, TCP no editor; provado até PC_MOVE (M1) |
| `System.Threading.Thread::BeginCriticalRegion` | 1 | 0 |  | leitura | edição manual (fora do trocas.py): csSocket reescrito sobre ITransporte (Rede/Transporte.cs): WebSocket no WebGL, TCP no editor; provado até PC_MOVE (M1) |
| `System.Threading.Thread::EndCriticalRegion` | 1 | 0 |  | leitura | edição manual (fora do trocas.py): csSocket reescrito sobre ITransporte (Rede/Transporte.cs): WebSocket no WebGL, TCP no editor; provado até PC_MOVE (M1) |
| `System.Threading.Thread::Interrupt` | 1 | 0 |  | leitura | edição manual (fora do trocas.py): csSocket reescrito sobre ITransporte (Rede/Transporte.cs): WebSocket no WebGL, TCP no editor; provado até PC_MOVE (M1) |
| `System.Threading.Thread::Join` | 1 | 0 |  | leitura | edição manual (fora do trocas.py): csSocket reescrito sobre ITransporte (Rede/Transporte.cs): WebSocket no WebGL, TCP no editor; provado até PC_MOVE (M1) |
| `TerrainData::get_heightmapHeight` | 11 | 0 | 23 (`heightmapResolution`) | medido | atualizador de API do Unity (fora do trocas.py): → heightmapResolution |
| `TerrainData::get_heightmapWidth` | 12 | 0 | 23 (`heightmapResolution`) | medido | atualizador de API do Unity (fora do trocas.py): → heightmapResolution |
| `Texture::.ctor` | 1 | 5 | 1 (`new Texture2D\(1, 1\)`) | leitura | trocas.py: new Texture() → new Texture2D(1, 1) |
| `Transform::GetChildCount` | 6 | 0 | 6 (`\bchildCount\b`) | medido | atualizador de API do Unity (fora do trocas.py): → childCount |
| `WWW::get_data` | 19 | 15 |  | leitura | atualizador de API do Unity (fora do trocas.py): WWW.data → WWW.text (AssetLoader.cs:1164) |
| `WWWCached::.ctor` | 1 | 1 |  | leitura | classe da pasta Compat: WWWCached sobre UnityWebRequestAssetBundle com dependências (D2) |
| `WWWCached::get_assetBundle` | 1 | 3 |  | leitura | classe da pasta Compat: WWWCached sobre UnityWebRequestAssetBundle com dependências (D2) |
| `WWWCached::get_error` | 2 | 6 |  | leitura | classe da pasta Compat: WWWCached sobre UnityWebRequestAssetBundle com dependências (D2) |
| `WWWCached::get_isDone` | 1 | 3 |  | leitura | classe da pasta Compat: WWWCached sobre UnityWebRequestAssetBundle com dependências (D2) |
| `WWWCached::get_isDownloading` | 2 | 2 |  | leitura | classe da pasta Compat: WWWCached sobre UnityWebRequestAssetBundle com dependências (D2) |
| `WWWCached::get_progress` | 1 | 1 |  | leitura | classe da pasta Compat: WWWCached sobre UnityWebRequestAssetBundle com dependências (D2) |
| `WWWCached::set_useLowPriorityDecompression` | 1 | 1 |  | leitura | classe da pasta Compat: WWWCached sobre UnityWebRequestAssetBundle com dependências (D2) |

### Conferência das trocas por contagem (soma dos usos no IL contra as marcas no client)

| Marca no client | Mecanismo | Membros | Usos no IL | Marcas | Resultado |
|---|---|---|---:|---:|---|
| `Compat25\.LoadLevelAdditiveAsynchronous\(` | trocas.py | Application::LoadLevelAdditiveAsynchronous | 2 | 2 | igual |
| `Compat25\.PreloadAndGarbageCollect\(` | trocas.py | Application::PreloadAndGarbageCollect | 2 | 2 | igual |
| `Compat25\.SetMaxVolume\(` | trocas.py | AudioSource::set_maxVolume | 3 | 3 | igual |
| `Compat25\.SetRolloffFactor\(` | trocas.py | AudioSource::set_rolloffFactor | 17 | 17 | igual |
| `\bCamera\.main\b` | atualizador de API do Unity | Camera::get_mainCamera | 1 | 102 | mais marcas que usos (o mesmo texto já existia no original) |
| `\bfieldOfView\b` | atualizador de API do Unity | Camera::set_fov | 1 | 3 | mais marcas que usos (o mesmo texto já existia no original) |
| `\.gameObject\.activeSelf` | trocas.py | Component::get_active | 3 | 3 | igual |
| `GetComponent<Animation>\(\)` | atualizador de API do Unity | Component::get_animation, GameObject::get_animation | 185 | 185 | igual |
| `GetComponent<AudioSource>\(\)` | atualizador de API do Unity | Component::get_audio, GameObject::get_audio | 126 | 126 | igual |
| `GetComponent<Camera>\(\)` | atualizador de API do Unity | Component::get_camera, GameObject::get_camera | 20 | 20 | igual |
| `GetComponent<GUIText>\(\)` | trocas.py | Component::get_guiText | 2 | 2 | igual |
| `GetComponent<GUITexture>\(\)` | trocas.py | Component::get_guiTexture | 6 | 6 | igual |
| `GetComponent<ParticleEmitter>\(\)` | trocas.py | Component::get_particleEmitter | 5 | 5 | igual |
| `GetComponent<Renderer>\(\)` | atualizador de API do Unity | Component::get_renderer, GameObject::get_renderer | 51 | 51 | igual |
| `GetComponent<Rigidbody>\(\)` | atualizador de API do Unity | Component::get_rigidbody | 13 | 13 | igual |
| `GL\.invertCulling` | atualizador de API do Unity | GL::SetRevertBackfacing | 2 | 2 | igual |
| `Compat25\.GUIClipUnclip\(` | trocas.py | GUIClip::Unclip | 1 | 1 | igual |
| `Compat25\.MaterialFromSource\(` | trocas.py | Material::.ctor | 23 | 12 | parcial: 11 uso(s) sem esta marca |
| `globalTextureMipmapLimit` | atualizador de API do Unity | QualitySettings::set_masterTextureLimit | 3 | 3 | igual |
| `Compat25\.GarbageCollectAssets\(` | trocas.py | Resources::GarbageCollectAssets | 2 | 2 | igual |
| `Compat25\.EditorLoadAssetAtPath\(` | trocas.py | Resources::LoadAssetAtPath | 10 | 10 | igual |
| `szIPAddress\.TrimEnd\(` | trocas.py | System.Net.IPAddress::Parse | 1 | 1 | igual |
| `Compat25\.Dorme\(` | edição manual | System.Threading.Thread::Sleep | 7 | 3 | parcial: 4 uso(s) sem esta marca |
| `heightmapResolution` | atualizador de API do Unity | TerrainData::get_heightmapHeight, TerrainData::get_heightmapWidth | 23 | 23 | igual |
| `Compat25\.GetTerrainLightmap\(` | trocas.py | TerrainData::get_lightmap | 2 | 2 | igual |
| `new Texture2D\(1, 1\)` | trocas.py | Texture::.ctor | 1 | 1 | igual |
| `\bchildCount\b` | atualizador de API do Unity | Transform::GetChildCount | 6 | 6 | igual |
| `Compat25\.MovieDeWWW\(` | trocas.py | WWW::get_movie | 1 | 1 | igual |

### Grupo 2 por mecanismo

| Mecanismo | Membros | Usos no IL |
|---|---:|---:|
| atualizador de API do Unity | 18 | 460 |
| edição manual | 18 | 27 |
| classe da pasta Compat | 17 | 212 |
| trocas.py | 8 | 63 |
| página | 2 | 601 |
| configuração do projeto | 1 | 37 |
| extensão da Compat25 | 1 | 3 |

## Conferências extras

**Mensagens do motor** (métodos que o jogo define e o motor chama; o IL não as mostra como chamada). Entram no inventário como `Mensagem::Nome`, com 'usos' = número de definições: OnApplicationQuit 1 (grupo 4), OnGUI 54 (grupo 1), OnRenderImage 11 (grupo 1), OnWillRenderObject 1 (grupo 1).

**Shader.Find (medido):** 64 nomes pedidos (literais e as 4 listas do cnOption) contra o Always Included de `GraphicsSettings.asset`. Fora do Always Included: `SkinnedToonShading_vertexColorAD`.

**Classes da Compat no inventário:** `AsynchronousOperation` (no IL), `FontesBitmap` (sem referência no IL), `GUIText` (no IL), `GUITexture` (no IL), `MovieTexture` (no IL), `ParticleAnimator` (sem referência no IL), `ParticleEmitter` (no IL), `ParticleRenderer` (no IL), `PedidoDeAsset` (sem referência no IL), `WWWCached` (no IL). Sem referência no IL: ParticleAnimator existe para os componentes salvos nas cenas e bundles; FontesBitmap monta as fontes; PedidoDeAsset é o destino da troca de AssetBundleRequest.

**Laços de espera (R12):** 0 laço `while` sobre `isDone`/`isDownloading` no client (busca por texto). As esperas do código decompilado são corrotinas (máquina de estados com `yield`), que não travam o WebGL.

**Zeros declarados (medido no IL):** `UnityEngine.Caching` 0, `UnityEngine.Microphone` 0, `UnityEngine.WebCamTexture` 0, `System.Threading.Timer` 0, `System.Timers.` 0, `System.Environment` 0, `System.Random` 0, `System.Threading.Thread::Start` 0, `System.Threading.ThreadPool` 0, `System.Diagnostics.Process` 0, `System.Diagnostics.Stopwatch` 0, `Application::ExternalEval` 0, `Application::get_absoluteURL` 0, `Application::get_srcValue` 0, `Application::set_runInBackground` 0, `Application::set_targetFrameRate` 0, `Screen::set_showCursor` 0, `PlayerPrefs::Save` 0, `Input::get_compositionString` 0, `Input::get_inputString` 0, `System.Net.WebClient` 0, `System.Net.HttpWebRequest` 0, `System.Net.Dns` 0, `System.DateTime::get_Today` 0.

## Constantes de enum (o IL guarda o número; lidas no client)

- `RuntimePlatform.OSXPlayer`: 1 — falso no navegador, como no web player
- `RuntimePlatform.WebGLPlayer`: 8 — troca WebPlayer → WebGLPlayer (trocas.py)

## Fora do inventário (comportamento sem membro próprio)

- **Aba em segundo plano (suposto):** o laço do WebGL roda no `requestAnimationFrame` (FJS: 0 tratadores de `visibilitychange`). Com a aba oculta o jogo para; os pacotes ficam no buffer do WebSocket e o servidor pode derrubar a sessão. O web player continuava rodando (suposto). Medir: deixar a aba oculta 2 min e voltar.
- **Ritmo de quadros (suposto):** sem `targetFrameRate`, o WebGL segue a taxa do monitor (60 ou 120 Hz). Afeta só o que depende de quadro, não de `Time.deltaTime`.

## Grupo 0 — sem análise

Nenhum membro: todos têm regra.

Inventário completo, com todas as linhas: `inventario.tsv` (mesma pasta).
