# Auditoria C1: configuração do projeto contra o original

Gerado por `tools/auditoria/c1_configuracao.py`. Não edite à mão: rode o script de novo.

## Entradas (SHA-256)

- `game-assets/beta-20100104/main.unity3d`: `8937852ecb2b1267e90aeabe30b533b7ad1940e4bdd019159c558b65b16ef5df` (igual ao manifesto do launcher oficial)
- `mainData` extraído em memória: `8a454d469baad26f11fe24a436bc2a1e77782ef61974fa1633ea36d8a1b5781c` (igual a `derived/beta-20100104/main/manifesto.json`)
- `client/Assets/Convertido/Inicio.unity`: `2fd802ae9d6f98815394d3ff48fb1658c2c8c8630664d4901e6e7bea5bcab364`
- `client/Assets/Editor/Fase1/ConversorDeBundles.cs`: `105e8a270124c50efb454d3862ba91947e34656601eb96c1ae223a03b0278689`
- `client/Assets/Plugins/FusionFall/Compat/QualidadeOriginal.cs`: `a61435314e0c97c7048d574196aa0f64ff3fe15979ec5c7237415b4f550c4a23`
- `client/Assets/Plugins/FusionFall/UnityScript/FrameRateCounter.cs.meta`: `acf83ec2bf82c1e8cb001666595a3e1f47f048853595aa900813d3dabc306309`
- `client/ProjectSettings/AudioManager.asset`: `212bf6c7161758aa1329a26ce09ae69b6a30780848dde85eb248c73ea08e41c7`
- `client/ProjectSettings/DynamicsManager.asset`: `c0dfaba01042f2e86c303221acff29edac1695a27e3509ed2ff23f02b4417f52`
- `client/ProjectSettings/EditorBuildSettings.asset`: `41bc588f6ecc03944687d496f024917cabb061e21c148a6471b74581df14f908`
- `client/ProjectSettings/GraphicsSettings.asset`: `b76b694494c9f597865b6993148c1234066738f661ca14ee1e62ee12a136ff1d`
- `client/ProjectSettings/InputManager.asset`: `95dfbe4d21ee2d771582ae9a11caa3deaf6d782533205fd17412bf699fda520c`
- `client/ProjectSettings/ProjectSettings.asset`: `01eedb94058f4bccb4b1f21cea57084e181fcaa5611295352f206bc53a9880c9`
- `client/ProjectSettings/ProjectVersion.txt`: `91b35566b263574c8a513eff3bba6d5d313482d752d961077b47ab5b3ff14981`
- `client/ProjectSettings/QualitySettings.asset`: `f1f893b1be47ad2442f58338dd7c860dc1986bb317e2f5bb31084454ffabbf4c`
- `client/ProjectSettings/TagManager.asset`: `b5957d661741470473947bf84ad5ca712006cfdbebbf24c4bc1de5bbfa594a17`
- `client/ProjectSettings/TimeManager.asset`: `74e8d0c294bfcd3a7cc13217e45426d1472836da6d6c6c5faa107ac50a82ab59`

## Como ler

- **sim:** valor igual (números comparados em float32).
- **NÃO:** valor diferente no arquivo e sem correção em código.
- **código:** o arquivo difere, e um código do porte repõe o valor do original. O código foi lido; o valor em execução não foi medido (sonda G1).
- **sem equivalente:** o campo do original não existe no Unity 6, ou mudou de significado.
- **não se aplica:** campo do executável de mesa ou do editor.
- **sem prova:** falta um lado ou falta oráculo. Nunca conta como «sim».
- Na coluna de efeito, **[medido]** vem de arquivo ou de grep; **[código lido]** vem da leitura do código; **[suposição]** e **[dedução]** não têm prova.
- Mapa de enum suposto igual entre 2.5 e Unity 6: shadows, shadowResolution, anisotropicTextures; blendWeights → skinWeights; textureQuality → globalTextureMipmapLimit; syncToVBL → vSyncCount.

## Contagem

- Itens conferidos: 357
- sim: 297
- NÃO: 24
- código: 7
- sem equivalente: 14
- não se aplica: 12
- sem prova: 3
- Divergências (NÃO + sem prova) sem decisão do RM: 27
- Itens do Unity 6 sem equivalente no 2.5: 26; de gravidade alta ou média sem razão escrita: 6

## Divergências de gravidade alta e média

| seção | item | original | convertido | igual? | gravidade | efeito provável | razão |
|---|---|---|---|---|---|---|---|
| PlayerSettings | runInBackground | 1 | 0 | NÃO | alta | [documentação do Unity] no WebGL com 0 o jogo para quando o canvas ou a janela perde o foco; o original seguia rodando. [medido] nenhum código liga o campo (arquivos que citam: nenhum). [suposição] o servidor derruba a sessão sem resposta e o tempo do jogo salta na volta. | sem decisão do RM |
| QualitySettings | [WebPlayer] antiAliasing | 2 | código 0 (copiado do «Good» = 0) | sem prova | média | [suposição] o 7º nível «WebPlayer» difere do «Good» neste campo; o arquivo não diz qual dos dois o web player 2.5 aplicava. Se era o «WebPlayer», o porte usa o valor errado. | sem decisão do RM |
| QualitySettings | [WebPlayer] shadowDistance | 150 | código 100 (copiado do «Good» = 100) | sem prova | média | [suposição] o 7º nível «WebPlayer» difere do «Good» neste campo; o arquivo não diz qual dos dois o web player 2.5 aplicava. Se era o «WebPlayer», o porte usa o valor errado. | sem decisão do RM |
| QualitySettings | [WebPlayer] softVegetation | 1 | código 0 (copiado do «Good» = 0) | sem prova | média | [suposição] o 7º nível «WebPlayer» difere do «Good» neste campo; o arquivo não diz qual dos dois o web player 2.5 aplicava. Se era o «WebPlayer», o porte usa o valor errado. | sem decisão do RM |
| RenderSettings (Inicio.unity) | m_SpotCookie | nulo | {fileID: 10001, guid: 0000000000000000e000000000000000, type: 0} (cookie interno) | NÃO | média | [suposição] toda luz spot sem cookie próprio ganha o cookie interno do Unity 6; o 2.5 com nulo talvez usasse o dele. Sem gabarito (H1). | sem decisão do RM |
| QualitySettings | [3] shadowCascades → shadowCascades | 1 | arquivo 2; código 1 | código | média | [código lido] QualidadeOriginal.cs repõe o valor do original antes da 1ª cena. [suposição] vale até o jogo trocar de nível; valor em execução não medido (sonda G1). | B20 (docs/PLANO.md) |
| QualitySettings | [3] shadowDistance → shadowDistance | 100 | arquivo 40; código 100 | código | média | [código lido] QualidadeOriginal.cs repõe o valor do original antes da 1ª cena. [suposição] vale até o jogo trocar de nível; valor em execução não medido (sonda G1). | B20 (docs/PLANO.md) |
| QualitySettings | [3] shadows → shadows | 1 | arquivo 2; código 1 | código | média | [código lido] QualidadeOriginal.cs repõe o valor do original antes da 1ª cena. [suposição] vale até o jogo trocar de nível; valor em execução não medido (sonda G1). | B20 (docs/PLANO.md) |
| QualitySettings | [3] softVegetation → softVegetation | 0 | arquivo 1; código 0 | código | média | [código lido] QualidadeOriginal.cs repõe o valor do original antes da 1ª cena. [suposição] vale até o jogo trocar de nível; valor em execução não medido (sonda G1). | B20 (docs/PLANO.md) |
| QualitySettings | [3] syncToVBL → vSyncCount | 0 | arquivo 1; código 0 | código | média | [código lido] QualidadeOriginal.cs repõe o valor do original antes da 1ª cena. [suposição] vale até o jogo trocar de nível; valor em execução não medido (sonda G1). | B20 (docs/PLANO.md) |
| RenderSettings (Inicio.unity) | m_AmbientLight | (0.2, 0.2, 0.2, 1) | arquivo: modo 0 (Skybox), céu (0.212, 0.227, 0.259, 1); código: Flat (0.2, 0.2, 0.2, 1) | código | média | [código lido] QualidadeOriginal.cs grava luz chapada 0,2 antes da 1ª cena. [suposição] a carga da Inicio.unity não sobrescreve o valor; não medido em execução (sonda G1). | B21 (docs/PLANO.md) |
| RenderSettings (Inicio.unity) | m_SkyboxMaterial | nulo | arquivo: {fileID: 10304, guid: 0000000000000000f000000000000000, type: 0}; código: null | código | média | [código lido] QualidadeOriginal.cs anula o céu padrão. [suposição] não medido em execução (G1). | B21 (docs/PLANO.md) |

## Unity 6 faz, o 2.5 não fazia

| item | configuração que controla (valor lido) | efeito provável | razão escrita | gravidade |
|---|---|---|---|---|
| Remoção de variantes de névoa | GraphicsSettings m_FogStripping=1; Linear/Exp/Exp2=1/1/1 | O 2.5 aplicava névoa no pipeline fixo, sem variante. Com 0 (automático) o build tirava a névoa (provado em 19/11). O arquivo tem 1 (personalizado, os 3 modos). [sem prova] o valor no arquivo não prova que os bundles em disco foram gerados com ele: conferir na D1. | derived/pendente/nevoa/aplica.py; rodada completa de 19/11 | alta |
| Shaders sem variante de névoa declarada | 140 sem bloco CG/HLSL (pipeline fixo traduzido); 7 com CG e sem multi_compile_fog: RenderFX_Skybox.shader, normal_blendOneOne_zwriteOff.shader, normal_blendOneOne_zwriteOff_cullOff.shader, normal_blendOneOne_zwriteOff_cullOff_vertexColorAD.shader, shadow.shader, GlowDownsample.shader, GrayscaleEffect.shader; 46 com multi_compile_fog | [suposição] os de pipeline fixo recebem névoa pelo próprio Unity; os com CG e sem multi_compile_fog não têm névoa no Unity 6, e o 2.5 aplicava (ARB_fog). Prova: D1. | sem decisão do RM | alta |
| Remoção de variantes de lightmap | m_LightmapStripping=0 (automático) | [medido] 0 shaders do jogo declaram palavra-chave de lightmap; então o modo automático não remove nada usado hoje. O 2.5 fazia lightmap por shader próprio (2º UV). | — | nenhuma |
| Remoção de variantes de instancing | m_InstancingStripping=0; m_BrgStripping=0 | [medido] 0 shaders do jogo declaram instancing; sem efeito hoje. | — | nenhuma |
| Shaders sempre incluídos | m_AlwaysIncludedShaders: 256 entradas | [medido] o 2.5 incluía todo shader do ScriptMapper. No Unity 6, Shader.Find só acha shader incluído ou referenciado. Cobertura nome a nome: tools/cobertura/configuracoes.py. | — | nenhuma |
| Espaço de cor | m_ActiveColorSpace=0 (0 = gama) | [medido] gama, como o 2.5 (o 2.5 só tinha gama). | — | nenhuma |
| Caminho de render | m_RenderingPath=1; GraphicsSettings m_DefaultRenderingPath=1 (1 = Forward) | [suposição] Forward equivale ao caminho do 2.5; o 2.5 não tinha deferred. | — | nenhuma |
| Luz em espaço linear e temperatura | m_LightsUseLinearIntensity=0; m_LightsUseColorTemperature=0 | [medido] desligados, como no 2.5. | — | nenhuma |
| Compressão do jogo | arquivo webGLCompressionFormat=2; Compila(): WebGLCompressionFormat.Disabled; original: UnityWeb + LZMA | [suposição] muda só o tamanho do download e o tempo de carga, não o jogo. | sem decisão do RM | baixa |
| Compressão dos bundles | BuildAssetBundleOptions: ChunkBasedCompression (LZ4); original: LZMA por tile | [suposição] só tamanho e tempo de carga. | sem decisão do RM | baixa |
| Limite de memória WebGL | webGLMaximumMemorySize=4096 MB; inicial=32; crescimento=2 | [medido em 19/11] com 2 GB o jogo abortava por falta de memória. O web player 2.5 era um processo nativo sem esse teto. | memória 4 GB decidida (tests/bench/2026-11-19-internacional/hipoteses.md, F1) | média |
| Linhas de execução | webGLThreadsSupport=0 | [medido em 19/11] o WebGL informa 1 núcleo, e o cnOption escolhe distância de visão menor. | patch em derived/pendente/qualidade (sem decisão de aplicar) | alta |
| Exceções | arquivo webGLExceptionSupport=3; Compila(): dev ? WebGLExceptionSupport.FullWithStacktrace : WebGLExceptionSupport.FullWithoutStacktrace | [medido] o código de 2009 conta com exceção capturável (docs/RISCOS-DO-PORTE.md, seção 4). [suposição] custo de desempenho. | decisão no código do Compila() | baixa |
| Remoção de código | stripEngineCode=1; managedStrippingLevel={} (padrão do alvo); link.xml: sim | [suposição] o IL2CPP remove tipos usados só por reflexão, SendMessage ou AddComponent por nome; o 2.5 (Mono) não removia nada. | sem decisão do RM | média |
| Compilação do C# | scriptingBackend={} (WebGL = IL2CPP); apiCompatibilityLevel=6 | [suposição] IL2CPP sem JIT: sem Reflection.Emit, genéricos e Thread diferentes do Mono 2.x. | sem decisão do RM | média |
| Coleta de lixo | gcIncremental=1 | [suposição] no WebGL a coleta só roda entre quadros; o pico de memória difere do 2.5. | sem decisão do RM | baixa |
| Ritmo de quadros | vSyncCount efetivo=0; navegador usa requestAnimationFrame | [suposição] o navegador limita o jogo à taxa da tela e pausa em aba oculta; o web player 2.5 rodava livre. | sem decisão do RM | média |
| Ordem de execução de scripts | .meta com executionOrder≠0: client/Assets/Scripts/FusionFall/Panel_UserClothes.cs = -1; [DefaultExecutionOrder]: nenhum | [suposição] o 2.5 não tinha ordem configurável. O -1 no Panel_UserClothes vai no sentido errado (derived/pendente/grupo3/resultados.md); proposta: 1. | sem decisão do RM | média |
| Código que roda antes da 1ª cena | RuntimeInitializeOnLoadMethod em: client/Assets/Ferramentas/MedeLayoutNoNavegador.cs, client/Assets/Ferramentas/VerificaEmpacotamento.cs, client/Assets/Plugins/FusionFall/Compat/CulturaInvariante.cs, client/Assets/Plugins/FusionFall/Compat/FontesBitmap.cs, client/Assets/Plugins/FusionFall/Compat/QualidadeOriginal.cs | [medido] código novo do porte; não existe no original. Cada um precisa de razão própria (cultura, qualidade, fontes, ferramentas de medida). | QualidadeOriginal: B20/B21; CulturaInvariante: RISCOS R14/R19 | baixa |
| Tratamento de entrada | activeInputHandler=0 (0 = Input Manager antigo) | [medido] igual ao 2.5. | — | nenhuma |
| Passo máximo do tempo | Maximum Allowed Timestep=0.33333334; Maximum Particle Timestep=0.03 | [medido] campos ausentes do TimeManager do 2.5. [suposição] depois de uma travada, o FixedUpdate roda no máximo 0,33 s de atraso; o 2.5 talvez rodasse tudo. | sem decisão do RM | baixa |
| Física nova | m_DefaultMaxDepenetrationVelocity=10; m_AutoSyncTransforms=1; m_SolverType=0; m_FrictionType=0 | [suposição] PhysX 2.8 → PhysX 4/5: colisão e atrito diferentes em detalhe; AutoSync=1 imita o 2.5. | sem decisão do RM | baixa |
| Vozes de áudio | m_RealVoiceCount=32; m_VirtualVoiceCount=512; m_DSPBufferSize=1024; Rolloff Scale=1 | [suposição] acima de 32 sons ao mesmo tempo, o Unity 6 cala os de menor prioridade; o limite do 2.5 não está no mainData. | sem decisão do RM | média |
| Campos novos de qualidade | lodBias, maximumLODLevel, particleRaycastBudget, streamingMipmaps*, terrain* | [medido] o QualidadeOriginal.cs grava lodBias=1 e maximumLODLevel=0; o 2.5 não tinha LOD. | — | nenhuma |
| Reflexo padrão | código: defaultReflectionMode=DefaultReflectionMode.Custom, reflectionIntensity=0; arquivo: m_DefaultReflectionMode=0 | [código lido] desliga o reflexo do céu, que o 2.5 não tinha. Não medido em execução. | B21 (docs/PLANO.md) | baixa |
| Modo da névoa | arquivo m_FogMode=3; código fogMode=3 (3 = Exp2) | [código lido] o 2.5 não tinha campo de modo; o shader original declara ARB_fog_exp2. | B21 (docs/PLANO.md) | nenhuma |

## Tabela completa

| seção | item | original | convertido | igual? | gravidade | efeito provável | razão |
|---|---|---|---|---|---|---|---|
| PlayerSettings | companyName | Grigon | DefaultCompany | NÃO | baixa | [medido] o código lê productName/companyName/runInBackground em: nenhum arquivo. [suposição] muda só Application.companyName e metadados. | sem decisão do RM |
| PlayerSettings | productName | FusionFall | client | NÃO | baixa | [suposição] o título da aba (modelo Default usa o productName) e Application.productName. | sem decisão do RM |
| PlayerSettings | defaultScreenWidth | 1024 | 1920 | não se aplica | nenhuma | [medido] campo do executável de mesa; o alvo é WebGL. | — |
| PlayerSettings | defaultScreenHeight | 768 | 1080 | não se aplica | nenhuma | [medido] campo do executável de mesa; o alvo é WebGL. | — |
| PlayerSettings | defaultWebScreenWidth | 1020 | 1020 | sim | nenhuma | [medido] o Compila() grava o valor do original no build (B02). | — |
| PlayerSettings | defaultWebScreenHeight | 638 | 638 | sim | nenhuma | [medido] o Compila() grava o valor do original no build (B02). | — |
| PlayerSettings | runInBackground | 1 | 0 | NÃO | alta | [documentação do Unity] no WebGL com 0 o jogo para quando o canvas ou a janela perde o foco; o original seguia rodando. [medido] nenhum código liga o campo (arquivos que citam: nenhum). [suposição] o servidor derruba a sessão sem resposta e o tempo do jogo salta na volta. | sem decisão do RM |
| PlayerSettings | displayResolutionDialog | 1 | — | não se aplica | nenhuma | [medido] opção do executável de mesa ou do Dashboard do Mac. | — |
| PlayerSettings | defaultIsFullScreen | 0 | — | não se aplica | nenhuma | [medido] opção do executável de mesa ou do Dashboard do Mac. | — |
| PlayerSettings | captureSingleScreen | 1 | — | não se aplica | nenhuma | [medido] opção do executável de mesa ou do Dashboard do Mac. | — |
| PlayerSettings | useAlphaInDashboard | 0 | — | não se aplica | nenhuma | [medido] opção do executável de mesa ou do Dashboard do Mac. | — |
| PlayerSettings | alwaysDisplayWatermark | 0 | — | sem equivalente | nenhuma | [suposição] marca d'água da licença; o Unity 6 não tem o campo. | — |
| PlayerSettings | firstStreamedLevelWithResources | 0 | — | sem equivalente | nenhuma | [medido] o web player 2.5 fazia streaming por nível; o porte carrega por AssetBundle. | — |
| PlayerSettings | unityRebuildLibraryVersion | 4 | — | não se aplica | nenhuma | [medido] versão interna do editor 2.5. | — |
| PlayerSettings | unityForwardCompatibleVersion | 21 | — | não se aplica | nenhuma | [medido] versão interna do editor 2.5. | — |
| PlayerSettings | unityStandardAssetsVersion | 0 | — | não se aplica | nenhuma | [medido] versão interna do editor 2.5. | — |
| QualitySettings | m_DefaultWebPlayerQuality (índice) | 3 | 3 | sim | nenhuma | [medido] mesmo índice; o nome é «Good» no original e «High» no convertido. | — |
| QualitySettings | m_DefaultStandaloneQuality | 3 | 5 | não se aplica | nenhuma | [medido] alvo de mesa. | — |
| QualitySettings | m_EditorQuality | 3 | 5 | não se aplica | nenhuma | [medido] nível usado no editor. | — |
| QualitySettings | número de níveis | 6 + «WebPlayer» | 6 | sim | nenhuma | [medido] 6 níveis nos dois; o 7º do original é tratado abaixo. | — |
| QualitySettings | [0] nome | Fastest | Very Low | NÃO | baixa | [medido] QualitySettings.names muda; o código do jogo só mostra o índice (FrameRateCounter). | sem decisão do RM |
| QualitySettings | [0] pixelLightCount → pixelLightCount | 0 | 0 | sim | nenhuma | — | — |
| QualitySettings | [0] shadows → shadows | 0 | 0 | sim | nenhuma | — | — |
| QualitySettings | [0] shadowResolution → shadowResolution | 0 | 0 | sim | nenhuma | — | — |
| QualitySettings | [0] shadowCascades → shadowCascades | 1 | 1 | sim | nenhuma | — | — |
| QualitySettings | [0] shadowDistance → shadowDistance | 30 | 15 | NÃO | baixa | [medido] o código que troca de nível está só em client/Assets/Plugins/FusionFall/UnityScript/FrameRateCounter.cs; o FrameRateCounter aparece em 0 cenas/prefabs de Convertido. [suposição] o nível só vale se o jogo trocar de nível; então sem efeito hoje. | sem decisão do RM |
| QualitySettings | [0] blendWeights → skinWeights | 1 | 1 | sim | nenhuma | — | — |
| QualitySettings | [0] textureQuality → globalTextureMipmapLimit | 3 | 1 | NÃO | baixa | [medido] o código que troca de nível está só em client/Assets/Plugins/FusionFall/UnityScript/FrameRateCounter.cs; o FrameRateCounter aparece em 0 cenas/prefabs de Convertido. [suposição] o nível só vale se o jogo trocar de nível; então sem efeito hoje. | sem decisão do RM |
| QualitySettings | [0] anisotropicTextures → anisotropicTextures | 0 | 0 | sim | nenhuma | — | — |
| QualitySettings | [0] antiAliasing → antiAliasing | 0 | 0 | sim | nenhuma | — | — |
| QualitySettings | [0] softVegetation → softVegetation | 0 | 0 | sim | nenhuma | — | — |
| QualitySettings | [0] syncToVBL → vSyncCount | 0 | 0 | sim | nenhuma | — | — |
| QualitySettings | [1] nome | Fast | Low | NÃO | baixa | [medido] QualitySettings.names muda; o código do jogo só mostra o índice (FrameRateCounter). | sem decisão do RM |
| QualitySettings | [1] pixelLightCount → pixelLightCount | 0 | 0 | sim | nenhuma | — | — |
| QualitySettings | [1] shadows → shadows | 0 | 0 | sim | nenhuma | — | — |
| QualitySettings | [1] shadowResolution → shadowResolution | 0 | 0 | sim | nenhuma | — | — |
| QualitySettings | [1] shadowCascades → shadowCascades | 1 | 1 | sim | nenhuma | — | — |
| QualitySettings | [1] shadowDistance → shadowDistance | 30 | 20 | NÃO | baixa | [medido] o código que troca de nível está só em client/Assets/Plugins/FusionFall/UnityScript/FrameRateCounter.cs; o FrameRateCounter aparece em 0 cenas/prefabs de Convertido. [suposição] o nível só vale se o jogo trocar de nível; então sem efeito hoje. | sem decisão do RM |
| QualitySettings | [1] blendWeights → skinWeights | 2 | 2 | sim | nenhuma | — | — |
| QualitySettings | [1] textureQuality → globalTextureMipmapLimit | 2 | 0 | NÃO | baixa | [medido] o código que troca de nível está só em client/Assets/Plugins/FusionFall/UnityScript/FrameRateCounter.cs; o FrameRateCounter aparece em 0 cenas/prefabs de Convertido. [suposição] o nível só vale se o jogo trocar de nível; então sem efeito hoje. | sem decisão do RM |
| QualitySettings | [1] anisotropicTextures → anisotropicTextures | 0 | 0 | sim | nenhuma | — | — |
| QualitySettings | [1] antiAliasing → antiAliasing | 0 | 0 | sim | nenhuma | — | — |
| QualitySettings | [1] softVegetation → softVegetation | 0 | 0 | sim | nenhuma | — | — |
| QualitySettings | [1] syncToVBL → vSyncCount | 1 | 0 | NÃO | baixa | [medido] o código que troca de nível está só em client/Assets/Plugins/FusionFall/UnityScript/FrameRateCounter.cs; o FrameRateCounter aparece em 0 cenas/prefabs de Convertido. [suposição] o nível só vale se o jogo trocar de nível; então sem efeito hoje. | sem decisão do RM |
| QualitySettings | [2] nome | Simple | Medium | NÃO | baixa | [medido] QualitySettings.names muda; o código do jogo só mostra o índice (FrameRateCounter). | sem decisão do RM |
| QualitySettings | [2] pixelLightCount → pixelLightCount | 1 | 1 | sim | nenhuma | — | — |
| QualitySettings | [2] shadows → shadows | 1 | 1 | sim | nenhuma | — | — |
| QualitySettings | [2] shadowResolution → shadowResolution | 0 | 0 | sim | nenhuma | — | — |
| QualitySettings | [2] shadowCascades → shadowCascades | 1 | 1 | sim | nenhuma | — | — |
| QualitySettings | [2] shadowDistance → shadowDistance | 30 | 20 | NÃO | baixa | [medido] o código que troca de nível está só em client/Assets/Plugins/FusionFall/UnityScript/FrameRateCounter.cs; o FrameRateCounter aparece em 0 cenas/prefabs de Convertido. [suposição] o nível só vale se o jogo trocar de nível; então sem efeito hoje. | sem decisão do RM |
| QualitySettings | [2] blendWeights → skinWeights | 2 | 2 | sim | nenhuma | — | — |
| QualitySettings | [2] textureQuality → globalTextureMipmapLimit | 1 | 0 | NÃO | baixa | [medido] o código que troca de nível está só em client/Assets/Plugins/FusionFall/UnityScript/FrameRateCounter.cs; o FrameRateCounter aparece em 0 cenas/prefabs de Convertido. [suposição] o nível só vale se o jogo trocar de nível; então sem efeito hoje. | sem decisão do RM |
| QualitySettings | [2] anisotropicTextures → anisotropicTextures | 0 | 1 | NÃO | baixa | [medido] o código que troca de nível está só em client/Assets/Plugins/FusionFall/UnityScript/FrameRateCounter.cs; o FrameRateCounter aparece em 0 cenas/prefabs de Convertido. [suposição] o nível só vale se o jogo trocar de nível; então sem efeito hoje. | sem decisão do RM |
| QualitySettings | [2] antiAliasing → antiAliasing | 0 | 0 | sim | nenhuma | — | — |
| QualitySettings | [2] softVegetation → softVegetation | 0 | 0 | sim | nenhuma | — | — |
| QualitySettings | [2] syncToVBL → vSyncCount | 1 | 1 | sim | nenhuma | — | — |
| QualitySettings | [3] nome | Good | High | NÃO | baixa | [medido] QualitySettings.names muda; o código do jogo só mostra o índice (FrameRateCounter). | sem decisão do RM |
| QualitySettings | [3] pixelLightCount → pixelLightCount | 2 | 2 | sim | nenhuma | [código lido] QualidadeOriginal.cs grava o mesmo valor. | — |
| QualitySettings | [3] shadows → shadows | 1 | arquivo 2; código 1 | código | média | [código lido] QualidadeOriginal.cs repõe o valor do original antes da 1ª cena. [suposição] vale até o jogo trocar de nível; valor em execução não medido (sonda G1). | B20 (docs/PLANO.md) |
| QualitySettings | [3] shadowResolution → shadowResolution | 1 | 1 | sim | nenhuma | [código lido] QualidadeOriginal.cs grava o mesmo valor. | — |
| QualitySettings | [3] shadowCascades → shadowCascades | 1 | arquivo 2; código 1 | código | média | [código lido] QualidadeOriginal.cs repõe o valor do original antes da 1ª cena. [suposição] vale até o jogo trocar de nível; valor em execução não medido (sonda G1). | B20 (docs/PLANO.md) |
| QualitySettings | [3] shadowDistance → shadowDistance | 100 | arquivo 40; código 100 | código | média | [código lido] QualidadeOriginal.cs repõe o valor do original antes da 1ª cena. [suposição] vale até o jogo trocar de nível; valor em execução não medido (sonda G1). | B20 (docs/PLANO.md) |
| QualitySettings | [3] blendWeights → skinWeights | 2 | 2 | sim | nenhuma | [código lido] QualidadeOriginal.cs grava o mesmo valor. | — |
| QualitySettings | [3] textureQuality → globalTextureMipmapLimit | 0 | 0 | sim | nenhuma | [código lido] QualidadeOriginal.cs grava o mesmo valor. | — |
| QualitySettings | [3] anisotropicTextures → anisotropicTextures | 1 | 1 | sim | nenhuma | [código lido] QualidadeOriginal.cs grava o mesmo valor. | — |
| QualitySettings | [3] antiAliasing → antiAliasing | 0 | 0 | sim | nenhuma | [código lido] QualidadeOriginal.cs grava o mesmo valor. | — |
| QualitySettings | [3] softVegetation → softVegetation | 0 | arquivo 1; código 0 | código | média | [código lido] QualidadeOriginal.cs repõe o valor do original antes da 1ª cena. [suposição] vale até o jogo trocar de nível; valor em execução não medido (sonda G1). | B20 (docs/PLANO.md) |
| QualitySettings | [3] syncToVBL → vSyncCount | 0 | arquivo 1; código 0 | código | média | [código lido] QualidadeOriginal.cs repõe o valor do original antes da 1ª cena. [suposição] vale até o jogo trocar de nível; valor em execução não medido (sonda G1). | B20 (docs/PLANO.md) |
| QualitySettings | [4] nome | Beautiful | Very High | NÃO | baixa | [medido] QualitySettings.names muda; o código do jogo só mostra o índice (FrameRateCounter). | sem decisão do RM |
| QualitySettings | [4] pixelLightCount → pixelLightCount | 3 | 3 | sim | nenhuma | — | — |
| QualitySettings | [4] shadows → shadows | 2 | 2 | sim | nenhuma | — | — |
| QualitySettings | [4] shadowResolution → shadowResolution | 2 | 2 | sim | nenhuma | — | — |
| QualitySettings | [4] shadowCascades → shadowCascades | 2 | 2 | sim | nenhuma | — | — |
| QualitySettings | [4] shadowDistance → shadowDistance | 150 | 70 | NÃO | baixa | [medido] o código que troca de nível está só em client/Assets/Plugins/FusionFall/UnityScript/FrameRateCounter.cs; o FrameRateCounter aparece em 0 cenas/prefabs de Convertido. [suposição] o nível só vale se o jogo trocar de nível; então sem efeito hoje. | sem decisão do RM |
| QualitySettings | [4] blendWeights → skinWeights | 4 | 4 | sim | nenhuma | — | — |
| QualitySettings | [4] textureQuality → globalTextureMipmapLimit | 0 | 0 | sim | nenhuma | — | — |
| QualitySettings | [4] anisotropicTextures → anisotropicTextures | 2 | 2 | sim | nenhuma | — | — |
| QualitySettings | [4] antiAliasing → antiAliasing | 2 | 2 | sim | nenhuma | — | — |
| QualitySettings | [4] softVegetation → softVegetation | 1 | 1 | sim | nenhuma | — | — |
| QualitySettings | [4] syncToVBL → vSyncCount | 1 | 1 | sim | nenhuma | — | — |
| QualitySettings | [5] nome | Fantastic | Ultra | NÃO | baixa | [medido] QualitySettings.names muda; o código do jogo só mostra o índice (FrameRateCounter). | sem decisão do RM |
| QualitySettings | [5] pixelLightCount → pixelLightCount | 5 | 4 | NÃO | baixa | [medido] o código que troca de nível está só em client/Assets/Plugins/FusionFall/UnityScript/FrameRateCounter.cs; o FrameRateCounter aparece em 0 cenas/prefabs de Convertido. [suposição] o nível só vale se o jogo trocar de nível; então sem efeito hoje. | sem decisão do RM |
| QualitySettings | [5] shadows → shadows | 2 | 2 | sim | nenhuma | — | — |
| QualitySettings | [5] shadowResolution → shadowResolution | 2 | 2 | sim | nenhuma | — | — |
| QualitySettings | [5] shadowCascades → shadowCascades | 1 | 4 | NÃO | baixa | [medido] o código que troca de nível está só em client/Assets/Plugins/FusionFall/UnityScript/FrameRateCounter.cs; o FrameRateCounter aparece em 0 cenas/prefabs de Convertido. [suposição] o nível só vale se o jogo trocar de nível; então sem efeito hoje. | sem decisão do RM |
| QualitySettings | [5] shadowDistance → shadowDistance | 1000 | 150 | NÃO | baixa | [medido] o código que troca de nível está só em client/Assets/Plugins/FusionFall/UnityScript/FrameRateCounter.cs; o FrameRateCounter aparece em 0 cenas/prefabs de Convertido. [suposição] o nível só vale se o jogo trocar de nível; então sem efeito hoje. | sem decisão do RM |
| QualitySettings | [5] blendWeights → skinWeights | 4 | 255 | NÃO | baixa | [medido] o código que troca de nível está só em client/Assets/Plugins/FusionFall/UnityScript/FrameRateCounter.cs; o FrameRateCounter aparece em 0 cenas/prefabs de Convertido. [suposição] o nível só vale se o jogo trocar de nível; então sem efeito hoje. | sem decisão do RM |
| QualitySettings | [5] textureQuality → globalTextureMipmapLimit | 0 | 0 | sim | nenhuma | — | — |
| QualitySettings | [5] anisotropicTextures → anisotropicTextures | 2 | 2 | sim | nenhuma | — | — |
| QualitySettings | [5] antiAliasing → antiAliasing | 2 | 2 | sim | nenhuma | — | — |
| QualitySettings | [5] softVegetation → softVegetation | 1 | 1 | sim | nenhuma | — | — |
| QualitySettings | [5] syncToVBL → vSyncCount | 1 | 1 | sim | nenhuma | — | — |
| QualitySettings | [WebPlayer] pixelLightCount | 2 | código 2 | sim | nenhuma | [medido] igual ao «Good». | — |
| QualitySettings | [WebPlayer] shadows | 1 | código 1 | sim | nenhuma | [medido] igual ao «Good». | — |
| QualitySettings | [WebPlayer] shadowResolution | 1 | código 1 | sim | nenhuma | [medido] igual ao «Good». | — |
| QualitySettings | [WebPlayer] shadowCascades | 1 | código 1 | sim | nenhuma | [medido] igual ao «Good». | — |
| QualitySettings | [WebPlayer] shadowDistance | 150 | código 100 (copiado do «Good» = 100) | sem prova | média | [suposição] o 7º nível «WebPlayer» difere do «Good» neste campo; o arquivo não diz qual dos dois o web player 2.5 aplicava. Se era o «WebPlayer», o porte usa o valor errado. | sem decisão do RM |
| QualitySettings | [WebPlayer] blendWeights | 2 | código 2 | sim | nenhuma | [medido] igual ao «Good». | — |
| QualitySettings | [WebPlayer] textureQuality | 0 | código 0 | sim | nenhuma | [medido] igual ao «Good». | — |
| QualitySettings | [WebPlayer] anisotropicTextures | 1 | código 1 | sim | nenhuma | [medido] igual ao «Good». | — |
| QualitySettings | [WebPlayer] antiAliasing | 2 | código 0 (copiado do «Good» = 0) | sem prova | média | [suposição] o 7º nível «WebPlayer» difere do «Good» neste campo; o arquivo não diz qual dos dois o web player 2.5 aplicava. Se era o «WebPlayer», o porte usa o valor errado. | sem decisão do RM |
| QualitySettings | [WebPlayer] softVegetation | 1 | código 0 (copiado do «Good» = 0) | sem prova | média | [suposição] o 7º nível «WebPlayer» difere do «Good» neste campo; o arquivo não diz qual dos dois o web player 2.5 aplicava. Se era o «WebPlayer», o porte usa o valor errado. | sem decisão do RM |
| QualitySettings | [WebPlayer] syncToVBL | 0 | código 0 | sim | nenhuma | [medido] igual ao «Good». | — |
| GraphicsSettings | campos do original | 0 campos (classe 30 vazia no 2.5) | GraphicsSettings.asset completo | sem equivalente | nenhuma | [medido] o 2.5 não tinha opção gráfica no projeto; cada campo do Unity 6 está na lista «Unity 6 faz». | — |
| PhysicsManager | m_Gravity.x | 0 | 0 | sim | nenhuma | — | — |
| PhysicsManager | m_Gravity.y | -9.81 | -9.81 | sim | nenhuma | — | — |
| PhysicsManager | m_Gravity.z | 0 | 0 | sim | nenhuma | — | — |
| PhysicsManager | m_DefaultMaterial | nulo | nulo | sim | nenhuma | — | — |
| PhysicsManager | m_BounceThreshold | 2 | 2 | sim | nenhuma | — | — |
| PhysicsManager | m_SleepVelocity / m_SleepAngularVelocity → m_SleepThreshold | 0.15 / 0.14 | 0.005 | sem equivalente | baixa | [medido] o PhysX novo usa energia por massa, não velocidade. [suposição] corpos rígidos dormem em outro instante; o jogo move o avatar por código, então o efeito é pequeno. | sem decisão do RM |
| PhysicsManager | m_MaxAngularVelocity → m_DefaultMaxAngularSpeed | 7 | 7 | sim | nenhuma | — | — |
| PhysicsManager | m_MinPenetrationForPenalty → m_DefaultContactOffset | 0.01 | 0.01 | sem equivalente | baixa | [medido] número igual, mas o significado mudou (penetração tolerada × distância de contato). [suposição] contato um pouco antes. | sem decisão do RM |
| PhysicsManager | m_SolverIterationCount → m_DefaultSolverIterations | 6 | 6 | sim | nenhuma | — | — |
| PhysicsManager | m_ExperimentalMeshScale | 1 | — | sem equivalente | nenhuma | [suposição] o Unity 6 sempre aceita MeshCollider com escala. | — |
| PhysicsManager | m_RaycastsHitTriggers → m_QueriesHitTriggers | 0 | 0 | sim | nenhuma | — | — |
| PhysicsManager | matriz de colisão de camadas | não existe no 2.5 (todas colidem) | todas colidem | sim | nenhuma | [medido] o 2.5 só ignorava camadas por Physics.IgnoreLayerCollision em código. | — |
| TimeManager | Fixed Timestep | 0.0334 | 0.0334 | sim | nenhuma | — | — |
| TimeManager | m_TimeScale | 1 | 1 | sim | nenhuma | — | — |
| AudioManager | m_Volume | 1 | 1 | sim | nenhuma | — | — |
| AudioManager | Doppler Factor | 0 | 0 | sim | nenhuma | — | — |
| AudioManager | m_SpeedOfSound | 343.3 | — | sem equivalente | nenhuma | [dedução] a velocidade do som só entra no Doppler, e o Doppler é 0 nos dois. | — |
| InputManager | número de eixos | 13 | 13 | sim | nenhuma | — | — |
| InputManager | Mouse X.descriptiveName | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Mouse X.descriptiveNegativeName | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Mouse X.negativeButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Mouse X.positiveButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Mouse X.altNegativeButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Mouse X.altPositiveButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Mouse X.gravity | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Mouse X.dead | 0.01 | 0.009999999776482582 | sim | nenhuma | — | — |
| InputManager | Mouse X.sensitivity | 0.03 | 0.029999999329447746 | sim | nenhuma | — | — |
| InputManager | Mouse X.snap | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Mouse X.invert | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Mouse X.type | 1 | 1 | sim | nenhuma | — | — |
| InputManager | Mouse X.axis | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Mouse X.joyNum | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Mouse Y.descriptiveName | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Mouse Y.descriptiveNegativeName | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Mouse Y.negativeButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Mouse Y.positiveButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Mouse Y.altNegativeButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Mouse Y.altPositiveButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Mouse Y.gravity | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Mouse Y.dead | 0.01 | 0.009999999776482582 | sim | nenhuma | — | — |
| InputManager | Mouse Y.sensitivity | 0.03 | 0.029999999329447746 | sim | nenhuma | — | — |
| InputManager | Mouse Y.snap | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Mouse Y.invert | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Mouse Y.type | 1 | 1 | sim | nenhuma | — | — |
| InputManager | Mouse Y.axis | 1 | 1 | sim | nenhuma | — | — |
| InputManager | Mouse Y.joyNum | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Mouse ScrollWheel.descriptiveName | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Mouse ScrollWheel.descriptiveNegativeName | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Mouse ScrollWheel.negativeButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Mouse ScrollWheel.positiveButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Mouse ScrollWheel.altNegativeButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Mouse ScrollWheel.altPositiveButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Mouse ScrollWheel.gravity | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Mouse ScrollWheel.dead | 0.01 | 0.009999999776482582 | sim | nenhuma | — | — |
| InputManager | Mouse ScrollWheel.sensitivity | 0.1 | 0.10000000149011612 | sim | nenhuma | — | — |
| InputManager | Mouse ScrollWheel.snap | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Mouse ScrollWheel.invert | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Mouse ScrollWheel.type | 1 | 1 | sim | nenhuma | — | — |
| InputManager | Mouse ScrollWheel.axis | 2 | 2 | sim | nenhuma | — | — |
| InputManager | Mouse ScrollWheel.joyNum | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy X.descriptiveName | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy X.descriptiveNegativeName | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy X.negativeButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy X.positiveButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy X.altNegativeButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy X.altPositiveButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy X.gravity | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy X.dead | 0.5 | 0.5 | sim | nenhuma | — | — |
| InputManager | Joy X.sensitivity | 1 | 1 | sim | nenhuma | — | — |
| InputManager | Joy X.snap | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy X.invert | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy X.type | 2 | 2 | sim | nenhuma | — | — |
| InputManager | Joy X.axis | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy X.joyNum | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy Y.descriptiveName | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy Y.descriptiveNegativeName | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy Y.negativeButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy Y.positiveButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy Y.altNegativeButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy Y.altPositiveButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy Y.gravity | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy Y.dead | 0.5 | 0.5 | sim | nenhuma | — | — |
| InputManager | Joy Y.sensitivity | 1 | 1 | sim | nenhuma | — | — |
| InputManager | Joy Y.snap | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy Y.invert | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy Y.type | 2 | 2 | sim | nenhuma | — | — |
| InputManager | Joy Y.axis | 1 | 1 | sim | nenhuma | — | — |
| InputManager | Joy Y.joyNum | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 3.descriptiveName | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 3.descriptiveNegativeName | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 3.negativeButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 3.positiveButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 3.altNegativeButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 3.altPositiveButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 3.gravity | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 3.dead | 0.5 | 0.5 | sim | nenhuma | — | — |
| InputManager | Joy 3.sensitivity | 1 | 1 | sim | nenhuma | — | — |
| InputManager | Joy 3.snap | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 3.invert | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 3.type | 2 | 2 | sim | nenhuma | — | — |
| InputManager | Joy 3.axis | 2 | 2 | sim | nenhuma | — | — |
| InputManager | Joy 3.joyNum | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 4.descriptiveName | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 4.descriptiveNegativeName | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 4.negativeButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 4.positiveButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 4.altNegativeButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 4.altPositiveButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 4.gravity | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 4.dead | 0.5 | 0.5 | sim | nenhuma | — | — |
| InputManager | Joy 4.sensitivity | 1 | 1 | sim | nenhuma | — | — |
| InputManager | Joy 4.snap | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 4.invert | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 4.type | 2 | 2 | sim | nenhuma | — | — |
| InputManager | Joy 4.axis | 3 | 3 | sim | nenhuma | — | — |
| InputManager | Joy 4.joyNum | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 5.descriptiveName | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 5.descriptiveNegativeName | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 5.negativeButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 5.positiveButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 5.altNegativeButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 5.altPositiveButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 5.gravity | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 5.dead | 0.5 | 0.5 | sim | nenhuma | — | — |
| InputManager | Joy 5.sensitivity | 1 | 1 | sim | nenhuma | — | — |
| InputManager | Joy 5.snap | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 5.invert | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 5.type | 2 | 2 | sim | nenhuma | — | — |
| InputManager | Joy 5.axis | 4 | 4 | sim | nenhuma | — | — |
| InputManager | Joy 5.joyNum | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 6.descriptiveName | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 6.descriptiveNegativeName | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 6.negativeButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 6.positiveButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 6.altNegativeButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 6.altPositiveButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 6.gravity | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 6.dead | 0.5 | 0.5 | sim | nenhuma | — | — |
| InputManager | Joy 6.sensitivity | 1 | 1 | sim | nenhuma | — | — |
| InputManager | Joy 6.snap | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 6.invert | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 6.type | 2 | 2 | sim | nenhuma | — | — |
| InputManager | Joy 6.axis | 5 | 5 | sim | nenhuma | — | — |
| InputManager | Joy 6.joyNum | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 7.descriptiveName | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 7.descriptiveNegativeName | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 7.negativeButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 7.positiveButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 7.altNegativeButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 7.altPositiveButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 7.gravity | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 7.dead | 0.5 | 0.5 | sim | nenhuma | — | — |
| InputManager | Joy 7.sensitivity | 1 | 1 | sim | nenhuma | — | — |
| InputManager | Joy 7.snap | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 7.invert | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 7.type | 2 | 2 | sim | nenhuma | — | — |
| InputManager | Joy 7.axis | 6 | 6 | sim | nenhuma | — | — |
| InputManager | Joy 7.joyNum | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 8.descriptiveName | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 8.descriptiveNegativeName | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 8.negativeButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 8.positiveButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 8.altNegativeButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 8.altPositiveButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 8.gravity | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 8.dead | 0.5 | 0.5 | sim | nenhuma | — | — |
| InputManager | Joy 8.sensitivity | 1 | 1 | sim | nenhuma | — | — |
| InputManager | Joy 8.snap | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 8.invert | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 8.type | 2 | 2 | sim | nenhuma | — | — |
| InputManager | Joy 8.axis | 7 | 7 | sim | nenhuma | — | — |
| InputManager | Joy 8.joyNum | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 9.descriptiveName | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 9.descriptiveNegativeName | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 9.negativeButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 9.positiveButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 9.altNegativeButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 9.altPositiveButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 9.gravity | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 9.dead | 0.5 | 0.5 | sim | nenhuma | — | — |
| InputManager | Joy 9.sensitivity | 1 | 1 | sim | nenhuma | — | — |
| InputManager | Joy 9.snap | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 9.invert | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 9.type | 1 | 1 | sim | nenhuma | — | — |
| InputManager | Joy 9.axis | 7 | 7 | sim | nenhuma | — | — |
| InputManager | Joy 9.joyNum | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 10.descriptiveName | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 10.descriptiveNegativeName | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 10.negativeButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 10.positiveButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 10.altNegativeButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 10.altPositiveButton | «vazio» | «vazio» | sim | nenhuma | — | — |
| InputManager | Joy 10.gravity | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 10.dead | 0.5 | 0.5 | sim | nenhuma | — | — |
| InputManager | Joy 10.sensitivity | 1 | 1 | sim | nenhuma | — | — |
| InputManager | Joy 10.snap | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 10.invert | 0 | 0 | sim | nenhuma | — | — |
| InputManager | Joy 10.type | 1 | 1 | sim | nenhuma | — | — |
| InputManager | Joy 10.axis | 7 | 7 | sim | nenhuma | — | — |
| InputManager | Joy 10.joyNum | 0 | 0 | sim | nenhuma | — | — |
| InputManager | eixos a mais no convertido | 0 | 0 | sim | nenhuma | [medido] nenhum. | — |
| TagManager | tags | [UpperBody, User, Npc, Bullet, FloatingNumber, GlobalManager, Manager, Bus, Shiny, WarHead, Lightmap, EpPlatformTrigger, Water, EpLauncherTrigger, EpJumppadTrigger, EpRingTrigger, EpZiplineTrigger, EpSwitchTrigger, EpSlopeTrigger, EnviroSound, SFXSound, VoiceSound, GameFrame, EpRopeTrigger, EpBeltTrigger] | [UpperBody, User, Npc, Bullet, FloatingNumber, GlobalManager, Manager, Bus, Shiny, WarHead, Lightmap, EpPlatformTrigger, Water, EpLauncherTrigger, EpJumppadTrigger, EpRingTrigger, EpZiplineTrigger, EpSwitchTrigger, EpSlopeTrigger, EnviroSound, SFXSound, VoiceSound, GameFrame, EpRopeTrigger, EpBeltTrigger] | sim | nenhuma | [medido] 25 tags na mesma ordem. [suposição] o «» final do original é a vaga vazia do editor 2.5. | — |
| TagManager | camada 0 | Default | Default | sim | nenhuma | — | — |
| TagManager | camada 1 | TransparentFX | TransparentFX | sim | nenhuma | — | — |
| TagManager | camada 2 | Ignore Raycast | Ignore Raycast | sim | nenhuma | — | — |
| TagManager | camada 3 | «vazio» | «vazio» | sim | nenhuma | — | — |
| TagManager | camada 4 | Water | Water | sim | nenhuma | — | — |
| TagManager | camada 5 | «vazio» | UI | NÃO | baixa | [suposição] LayerMask.NameToLayer("UI") passa a devolver 5; o código do jogo não pede a camada «UI» (grep). | sem decisão do RM |
| TagManager | camada 6 | «vazio» | «vazio» | sim | nenhuma | — | — |
| TagManager | camada 7 | «vazio» | «vazio» | sim | nenhuma | — | — |
| TagManager | camada 8 | OwnUser | OwnUser | sim | nenhuma | — | — |
| TagManager | camada 9 | User | User | sim | nenhuma | — | — |
| TagManager | camada 10 | Npc | Npc | sim | nenhuma | — | — |
| TagManager | camada 11 | EpElement | EpElement | sim | nenhuma | — | — |
| TagManager | camada 12 | SmallStuff | SmallStuff | sim | nenhuma | — | — |
| TagManager | camada 13 | Terrain | Terrain | sim | nenhuma | — | — |
| TagManager | camada 14 | Nano | Nano | sim | nenhuma | — | — |
| TagManager | camada 15 | BigStuff | BigStuff | sim | nenhuma | — | — |
| TagManager | camada 16 | TinyStuff | TinyStuff | sim | nenhuma | — | — |
| TagManager | camada 17 | «vazio» | «vazio» | sim | nenhuma | — | — |
| TagManager | camada 18 | «vazio» | «vazio» | sim | nenhuma | — | — |
| TagManager | camada 19 | «vazio» | «vazio» | sim | nenhuma | — | — |
| TagManager | camada 20 | «vazio» | «vazio» | sim | nenhuma | — | — |
| TagManager | camada 21 | «vazio» | «vazio» | sim | nenhuma | — | — |
| TagManager | camada 22 | «vazio» | «vazio» | sim | nenhuma | — | — |
| TagManager | camada 23 | «vazio» | «vazio» | sim | nenhuma | — | — |
| TagManager | camada 24 | «vazio» | «vazio» | sim | nenhuma | — | — |
| TagManager | camada 25 | «vazio» | «vazio» | sim | nenhuma | — | — |
| TagManager | camada 26 | «vazio» | «vazio» | sim | nenhuma | — | — |
| TagManager | camada 27 | «vazio» | «vazio» | sim | nenhuma | — | — |
| TagManager | camada 28 | «vazio» | «vazio» | sim | nenhuma | — | — |
| TagManager | camada 29 | «vazio» | «vazio» | sim | nenhuma | — | — |
| TagManager | camada 30 | «vazio» | «vazio» | sim | nenhuma | — | — |
| TagManager | camada 31 | «vazio» | «vazio» | sim | nenhuma | — | — |
| RenderSettings (Inicio.unity) | m_Fog | 0 | 0 | sim | nenhuma | — | — |
| RenderSettings (Inicio.unity) | m_FogColor | (0.5, 0.5, 0.5, 1) | (0.5, 0.5, 0.5, 1) | sim | nenhuma | — | — |
| RenderSettings (Inicio.unity) | m_FogDensity | 0.01 | 0.01 | sim | nenhuma | — | — |
| RenderSettings (Inicio.unity) | m_AmbientLight | (0.2, 0.2, 0.2, 1) | arquivo: modo 0 (Skybox), céu (0.212, 0.227, 0.259, 1); código: Flat (0.2, 0.2, 0.2, 1) | código | média | [código lido] QualidadeOriginal.cs grava luz chapada 0,2 antes da 1ª cena. [suposição] a carga da Inicio.unity não sobrescreve o valor; não medido em execução (sonda G1). | B21 (docs/PLANO.md) |
| RenderSettings (Inicio.unity) | m_SkyboxMaterial | nulo | arquivo: {fileID: 10304, guid: 0000000000000000f000000000000000, type: 0}; código: null | código | média | [código lido] QualidadeOriginal.cs anula o céu padrão. [suposição] não medido em execução (G1). | B21 (docs/PLANO.md) |
| RenderSettings (Inicio.unity) | m_HaloStrength | 0.5 | 0.5 | sim | nenhuma | — | — |
| RenderSettings (Inicio.unity) | m_FlareStrength | 1 | 1 | sim | nenhuma | — | — |
| RenderSettings (Inicio.unity) | m_HaloTexture | nulo | nulo | sim | nenhuma | — | — |
| RenderSettings (Inicio.unity) | m_SpotCookie | nulo | {fileID: 10001, guid: 0000000000000000e000000000000000, type: 0} (cookie interno) | NÃO | média | [suposição] toda luz spot sem cookie próprio ganha o cookie interno do Unity 6; o 2.5 com nulo talvez usasse o dele. Sem gabarito (H1). | sem decisão do RM |
| BuildSettings | levels | [Assets/Scenes/cnScene.unity] | [Assets/Convertido/Inicio.unity] (Compila(); EditorBuildSettings vazio: sim) | sim | nenhuma | [medido] uma cena inicial nos dois; os tiles entram por LoadLevelAdditive. O código não pede «cnScene» pelo nome (grep). | — |
| BuildSettings | hasRenderTexture | 1 | — | sem equivalente | nenhuma | [suposição] recurso da licença 2.5; o Unity 6 tem todos. | — |
| BuildSettings | hasPROVersion | 1 | — | sem equivalente | nenhuma | [suposição] recurso da licença 2.5; o Unity 6 tem todos. | — |
| BuildSettings | hasPublishingRights | 1 | — | sem equivalente | nenhuma | [suposição] recurso da licença 2.5; o Unity 6 tem todos. | — |
| BuildSettings | hasShadows | 1 | — | sem equivalente | nenhuma | [suposição] recurso da licença 2.5; o Unity 6 tem todos. | — |
| BuildSettings | m_Version | 2.5.4b5 | 6000.3.28f1 | não se aplica | nenhuma | [medido] versão do motor; a troca é o porte. | — |
| LightmapSettings (Inicio.unity) | m_Lightmaps | 0 | 0 | sim | nenhuma | — | — |
| NetworkManager | m_DebugLevel | 0 | — | sem equivalente | nenhuma | [medido] a rede legada não existe no Unity 6; o código usa Network.* em: nenhum arquivo. | — |
| NetworkManager | m_Sendrate | 15 | — | sem equivalente | nenhuma | [medido] a rede legada não existe no Unity 6; o código usa Network.* em: nenhum arquivo. | — |
| NetworkManager | m_AssetToPrefab | 69 prefabs | — | sem equivalente | nenhuma | [medido] a rede legada não existe no Unity 6; o código usa Network.* em: nenhum arquivo. | — |
