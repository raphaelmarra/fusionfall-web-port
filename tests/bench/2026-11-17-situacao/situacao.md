# Situação dos 177 itens do contrato de migração (2026-11-17)

Auditoria só de leitura, por subagente. Nada foi editado fora desta pasta. O Unity não rodou nesta auditoria.

## Base da auditoria

- **Último estado provado:** rodada completa `tests/bench/2026-11-17-rodada-172911/` (P1: 0 de divergência nas 20 métricas dos 170 tiles; amostra 150/150) e o robô `tests/bench/2026-11-17-auditoria-visual/r1/` (build do RM `rodada-211109`: no mundo aos 12,5 s, 0 erros, 89 avisos sem fonte).
- **Em andamento durante a auditoria:** um Unity em lote (PID 81267) faz a rodada `rodada-211440`, com o terreno do commit 33e084d. Os arquivos de `client/Assets/Convertido` com data de 21:14 em diante estão no meio da regravação. Esta auditoria não usa esses arquivos como prova.
- **Regra de estado:** o estado sai do portão (CONTRATO §7.2), não do commit.
  - **RESOLVIDO:** existe prova por portão, bancada ou medição citada.
  - **PARCIAL:** o código existe, mas falta a prova, uma parte do item ou o juízo do RM (item H).
  - **PENDENTE:** nada feito, ou só o diagnóstico.
  - **FORA DO TETO** e **DECISÃO DO RM:** como no CONTRATO §5.
- **Limite do robô:** o robô só prova login automático → mundo → parado 20 s (5 tipos de pacote). Ele não envia tecla, clique nem texto (item novo B47). Por isso, todo item de jornada e de janela fora dessa rota fica PENDENTE.
- **Emenda E5 (P1b, hash canônico):** chegou durante esta auditoria. Os itens RESOLVIDO por contagem (P1) ainda não passaram no P1b (item novo B50). As texturas recomprimidas falham no P1b por construção (item novo A33).

- **Relato do RM (`memory_bank/progress.md`, commit bb4a276):** "ruas apagadas, texturas e partículas faltando". A rua tem item (A14, A31). A partícula tem item (A09, C20). A "textura faltando" tem só uma causa provada, o céu (A17). Nos relatórios da `rodada-172911` não há "textura com erro", "shader sem porte" nem "campo sem conversão"; a fase tiles não grava esses contadores (B48). A causa do resto está **sem diagnóstico**.

## Contagem

| Estado | Itens do inventário (177) | Itens novos (9) |
|---|---|---|
| RESOLVIDO com prova (por contagem P1; nenhum passou no P1b) | 37 | 0 |
| PARCIAL | 36 | 0 |
| PENDENTE | 100 | 9 (2 como HIPÓTESE) |
| FORA DO TETO | 0 (os 32 tiles sem bundles ficam dentro do A27) | 0 |
| DECISÃO DO RM | 4 (B43, B44, B45, I26) | 0 |

## 1. Os 177 itens

Caminhos de bancada são relativos a `tests/bench/2026-11-17-*`. Caminhos de código são relativos a `client/Assets/`.

| ID | Pacote | Estado hoje | Evidência | O que falta | Tipo | Risco ao corrigir | Como corrigir com segurança |
|---|---|---|---|---|---|---|---|
| A01 | U02 | RESOLVIDO | `rodada-172911/auditoria-resumo.txt`: slots_nulos 0, renderers_sem_malha 0 (170 tiles) | — | D | — | — |
| A01b | U03 | RESOLVIDO | `terreno-rosa/diagnostico.txt`: lista "SHADERS RUINS" vazia; slots nulos 0 em `rodada-172911/auditoria-resumo.txt`; commit 6dfe6e4 | — | H | — | — |
| A02 | U02 | RESOLVIDO | `rodada-172911/auditoria-resumo.txt`: colisor_malha_nula 0, pele_malha_nula 0, clipes 17.801/17.801 | — | D | — | — |
| A03 | U02 | PARCIAL | `S5Tile.cs:1131-1139` grava todo `m_TexEnvs` quando o shader original tem a propriedade | Métrica: a auditoria P1 não conta `_ShaderMap`/`_BumpMap` (ver B48) | D | Baixo | Somar a métrica de texturas por propriedade na auditoria e rodar só a fase auditoria (~20 s). |
| A04 | U10 | RESOLVIDO | `rodada-172911/auditoria-resumo.txt`: MeshCollider 59.530, SphereCollider 4.367, Animation 17.801, Skinned 5.940, Rigidbody 1.533 iguais | — | D | — | — |
| A05 | U04 | RESOLVIDO | `rodada-172911/auditoria-resumo.txt`: scripts 35.879/35.879, refs_scripts 51.992/51.992; `auditoria-visual/r1/resumo.txt`: 0 erros | — | D | — | — |
| A06 | U04 | PARCIAL | DongColorSetup ligado (u04/spike.txt: 6 de 6 campos); céu cinza na captura r1 | Prova do efeito (neblina, céu e luz da zona) no navegador; depende de A17 | D | Baixo | Depois de A17, capturar dois tiles com cores de zona diferentes e comparar `RenderSettings.fogColor` lido no robô com o valor do original. |
| A07 | U04 | PARCIAL | commit a386350 (MapAttributeTable acha o Terrain); 0 NRE no r1 | Prova de altura de NPC, cura e veneno | D | Baixo | Com o robô com ações (B47), andar até uma área de veneno e ler o evento no log do servidor. |
| A08 | U04 | PARCIAL | Ep* ligados (`rodada-172911/auditoria-resumo.txt`, divergência 0) | Prova de jumppad, zipline, launcher, slope, plataforma | D na evidência | Baixo | Robô com ações (B47) num jumppad conhecido; prova pelo `PC_MOVE`/pedido de PlayerMovement no log. |
| A09 | U04 | PARCIAL | 959 prefabs externos, 4.950 refs trocadas (`rodada-172911/deduplicacao.txt`); `spike-particulas` só nos dados | Efeitos do mundo nunca vistos no navegador | H (aparência) | Médio | Captura do robô num ponto com EffectEmitterController e contagem de `particleCount>0` por console. |
| A10 | U04 | PARCIAL | BillboardNode/VisibleSwitch ligados (auditoria 0) | Prova visual | H | Baixo | Captura A/B com a câmera girando; juiz o RM. |
| A11 | U04 | PARCIAL | Combiner/CombineChildren ligados (auditoria 0) | Draw calls medidos | D | Baixo | Medir draw calls no robô antes e depois do Start dos Combiner. |
| A12 | U04 | PARCIAL | TerrainDetailManager ligado no objeto do terreno (a386350) | Opções do Terrain do 2.x (distâncias) não aplicadas; depende de A13 | D | Baixo | Ler as opções do script Terrain do 2.x e aplicar no `Terrain` na conversão (vai no grupo S5). |
| A13 | U13 | PENDENTE | `S5Tile.cs:1202-1281` sem `detailPrototypes`/`SetDetailLayer` | Grama: 89 terrenos, 1.672 protótipos | H | Médio (custo de FPS e aparência) | Spike em 1 tile com `detailPrototypes` + `SetDetailLayer`; A/B do RM; depois os 170. |
| A14 | U13 | PARCIAL | 33e084d: material do terreno com o shader original traduzido e `_LightMap` (`S5Tile.cs:1270-1273`); build `rodada-211440` em andamento; `terreno-rosa/diagnostico.txt` ainda mostra Nature/Terrain/Diffuse | Prova no navegador e juízo do RM; ver A31 | H | Médio (170 tiles) | Esperar a rodada em curso; robô com captura no mesmo ponto do r1; A/B com o RM. |
| A15 | U08 | PENDENTE | `Inicio.unity`: `m_AmbientMode: 0`, céu `fileID 10304` (padrão do Unity) | Ambiente Flat 0,2 e céu nulo como no mainData | D | Baixo (muda brilho geral) | Em `MontaInicio`, copiar o RenderSettings do mainData; prova: valor lido = original. |
| A16 | U05 | RESOLVIDO | `S5Tile.cs:624-629`; 1 `!u!45` em Inicio.unity; `auditoria-visual/r1/resumo.txt`: 0 NRE | — | D | — | — |
| A17 | U05 | PARCIAL | Fontes resolvidas por `FonteDe`; `PorCaminho/Tutorial.resourceFile/tutorialassets/skybox.mat.mat` com `m_Shader fileID 7` (Legacy Diffuse); `material sem shader original: ?: 2` | Skybox, Skybox_FreeZone e SwordTrail com shader embutido do 2.x | D | Baixo | Em `MaterialDe`, mapear RenderFX/Skybox → `Skybox/6 Sided` com as 6 texturas e `_Tint`; prova: os 2 materiais com o shader certo e `_Tint` mudando no robô. |
| A18 | U05 | RESOLVIDO | `S5Tile.cs:631-632`; `rodada-172911/inicio-relatorio.txt`: FlareLayer 1, GUILayer descartado 1 | — | D | — | — |
| A19 | U05 | PENDENTE | `S5Tile.cs:566-576` (Camera) não lê `m_TargetTexture`; nenhum conversor de RenderTexture | Dexter_Hologram 512² (tutorial) | D | Baixo | Criar a RenderTexture com o tamanho original e ligar ao `targetTexture` da câmera na conversão. |
| A20 | U05 | PARCIAL | `S5Tile.cs:390-396` (`SetAnimationEvents`); 2.556 eventos gravados (`rodada-172911/conversao-bundles.txt`) | Prova do `end` encadeando animação no navegador; só `stringParameter` copiado | D | Baixo | Robô com ações: emote ou NPC; contar chamadas de `pEndAnimation` por log. |
| A21 | U05 | PENDENTE | `ClipCurves.BuildFloats` sem chamador (grep em `Editor/S5`) | Curvas de material de 593 clipes | D | Baixo | Chamar `BuildFloats` em `ClipeDe` com `typeof(Renderer)`; métrica nova na auditoria (curvas por clipe). |
| A22 | U05 | PENDENTE | `conversao-bundles.txt`: "textura não resolvida: 3313" | Separar slot vazio de falta de dado | D | Nenhum (só contador) | Contar slot vazio à parte em `TexturaDe`. |
| A23 | U05 | PENDENTE | `inicio-relatorio.txt`: "arquivos externos faltando: unity default resources"; malha não resolvida 1 (Inicio) e 14 (bundles) | 3 malhas embutidas do 2.x | D | Baixo | Mapear as malhas embutidas para as primitivas do Unity 6 por nome; prova: malha não resolvida = 0. |
| A24 | U02 | RESOLVIDO | `rodada-172911/auditoria-resumo.txt`: MeshFilter 211.172/211.172 | — | D | — | — |
| A25 | U08 | PENDENTE | `InputManager.asset:114,130`: Mouse X/Y sensibilidade 0,1 (original 0,03) | Igualar ao mainData (junto com B19) | D | Baixo (sensação da câmera) | Script que copia os 13 eixos do mainData; prova: valor = original. |
| A26 | U14 | PENDENTE | perfil `scripts/migracao/completo.env` criado (19b5141), nunca rodado | 139 resourceFiles | D | Médio (tempo e disco) | Rodar `scripts/migrar.sh completo` depois do grupo S5; P1 + P2 + robô. |
| A27 | U14 | PENDENTE | build zona-livre: 38 cenas-tile | 132 tiles da zona paga; 32 tiles fora do teto | D | Médio | Mesma rodada do A26. |
| A28 | U14 | PENDENTE | depende de A26 | Áudio dos 139 bundles | D | Baixo | Mesma rodada do A26; métrica áudios N de N. |
| A29 | fechado | RESOLVIDO | Fechado sem ação no CONTRATO (classes de 0 bytes) | — | D | — | — |
| A30 | U05 | RESOLVIDO | `ConversorDeBundles.cs:371-373` (`ArquivoDaTextura`); `rodada-172911/amostra.txt`: 150/150 | — | D | — | — |
| C01 | U05 | RESOLVIDO | Skybox na câmera (A16); `auditoria-visual/r1/resumo.txt`: 0 erros (antes 115 NRE) | — | D | — | — |
| C01b | U03 | RESOLVIDO | Medido por leitura no inventário; câmera atrás do avatar na captura r1 | — | H | — | — |
| C02 | N01 | PARCIAL | `auditoria-visual/r1/resumo.txt`: 0 NRE no caminho login → mundo parado | NRE nos outros caminhos (combate, janelas, tutorial) | D na contagem | Baixo | Fila de erros do robô com ações (B47), um grupo por vez. |
| C03 | U07 | RESOLVIDO | `rodada-211109/shaders-pedidos.txt`: "shadow" incluído; `auditoria-visual/r1/resumo.txt`: 0 erros (sem "Failed preloading") | — | D | — | — |
| C04 | U07 | RESOLVIDO | `shaders-pedidos.txt`: 29 pedidos; faltam só BaseMap e BlendPass (traduzidos em 33e084d) e 1 nome que não existe no original | Conferir P2 na rodada em curso | D | — | — |
| C05 | U11 | PARCIAL | commit e40821c (`Compat/FontesBitmap.cs`); `auditoria-visual/r1/resumo.txt`: 0 avisos de fonte (antes 12.345 em rm-4) | Juízo do RM (forma e tamanho); kerning não aplicado | H | Baixo | A/B do RM em login, chat e HUD; ver C06. |
| C06 | U06 | PARCIAL | `S5Tile.cs:904` copia `m_LineSpacing`; nos 24 `Font` gravados: `m_FontSize 0`, `m_AsciiStartOffset 0`, `m_ConvertCase 0`; kerning ausente | Kerning, AsciiStartOffset, ConvertCase do original; `m_FontSize` não persiste | D | Baixo | Copiar os 3 campos do original e conferir por leitura do arquivo gravado (não da memória). |
| C07 | U06 | RESOLVIDO | Skins convertidas (contagem nesta auditoria): 1.018 estilos = 498 originais + 26×20 vazios; 399 nomes distintos = 399 do original; 418 fundos distintos, todos com alvo `!u!28` existente (165 em outro arquivo, 253 no mesmo) | Ver cada janela (N03) | D | — | — |
| C08 | U09 | RESOLVIDO | `ConversorDeBundles.cs:360` (`autoSyncPersistentDataPath = true`); sem aviso de JS_FileSystem_Sync no `auditoria-visual/r1/resumo.txt` | — | D | — | — |
| C09 | U12 | PARCIAL | `Compat25.cs:123-138` ainda carrega na hora; a travada de 36 s caiu por outra causa (94fb945: contêineres de 64 objetos; robô 8–12 s até o mundo) | Carga assíncrona real; picos de 200 ms na carga (r1) | D | Alto (ordem de inicialização) | Spike isolado depois do grupo de build; métrica: nenhuma trava > 100 ms e 0 erro novo. |
| C10 | U17 | PENDENTE | `Compat25.cs:250-262` (APROXIMAÇÃO) | Fórmula de atenuação do 2.x | H | Médio | Curva custom com a fórmula do 2.x; gabarito: valores calculados; juiz: teste. |
| C11 | U17 | PENDENTE | `Compat25.cs:265-269` (APROXIMAÇÃO), uso em `AvatarUtil.cs:702` | Teste dentro de janela | H | Baixo | Abrir a janela que chama `AvatarUtil` e comparar o retângulo com o esperado. |
| C12 | U13 | PENDENTE | `Compat25.cs:171-200` reescrito | Comparar malha com a regra do 2.x | H | Baixo | Teste no editor: malha da sombra contra `SampleHeight` em 100 pontos. |
| C13 | U13 | PENDENTE | `Compat25.cs:225-229`: `LightmapsDeTerreno` sem escritor; o lightmap fica só no material (`_LightMap`); textura importada com `isReadable=false` | Cor da sombra do ator pelo lightmap (`ActorShadowCaster.cs:342,446`) | D | Baixo | Na carga do tile, registrar `Terrain.materialTemplate.GetTexture("_LightMap")`; gravar o lightmap legível na conversão. |
| C14 | U17 | PARCIAL | Todos os `SetTexturePivot` passam `Vector2.zero` (`cnGUINanocom.cs:1473-1599`): o stub equivale; `MiniMapRender` traduzido com `_DecalTex`; minimapa desenha na captura r1 | Juízo do RM | H | Baixo | A/B do minimapa com o RM. |
| C15 | U07 | PENDENTE | `ImageEffects.cs:19,33-39`: BlitCopy e outros 6 caem em `Hidden/Internal-Colored` | Portar os 8 shaders de código-fonte | D | Baixo | Traduzir os 8 com `tools/shaders/traduz.py`; prova: aviso "shader de código-fonte sem equivalente" = 0. |
| C16 | U17 | PENDENTE | riscos.py U07; sem revisão | 43 usos de `active`/`SetActiveRecursively` | H | Médio | Revisar cada uso contra a semântica do 2.5; um teste por padrão. |
| C17 | U15 | PENDENTE | `DongLoader.cs:877-880` | Descarregar cena e bundle | D | Médio | Junto do U15, com métrica de memória ao cruzar 20 tiles. |
| C18 | U10 | PARCIAL | 170 prefabs convertidos; build zona-livre com 38 cenas | Cenas da zona paga | D | Médio | Perfil `completo` (A26). |
| C19 | U12 | PENDENTE | `Compat25.cs:240-246`: atraso do LateAwake ignorado | Medir ordem de inicialização | H | Médio | Junto do C09, no mesmo spike. |
| C20 | U16 | PARCIAL | `Compat/ParticleEmitter.cs:24-43` repassa `emit` e energia | Tamanho, velocidade e taxa mudados em execução | D | Baixo | Repassar minSize/maxSize, velocidades e minEmission/maxEmission no `Update`; prova: valores do ParticleSystem = campos. |
| C21 | U16 | PENDENTE | `Compat/GUIText.cs`: só campos | Desenho do FPS (só depuração) | D | Nenhum | Aceitar (só HUDFPS usa) ou desenhar por OnGUI; decidir no N03. |
| C22 | U16 | PENDENTE | `Compat/MovieTexture.cs`: stub | Vídeo do cnMoviePlayer | D | Baixo | Conferir se a versão tem vídeo; sem vídeo, fechar como ausência. |
| C23 | U05 | PARCIAL | GUILayer e FlareLayer resolvidos (A18) | RenderTexture (A19) | D | Baixo | Ver A19. |
| C24 | U16 | PENDENTE | `ConversorDeBundles.cs:394-396`: PageOut, HomePage, PayPage só registram | Sair do jogo e voltar à página | D | Baixo | Implementar PageOut na página (recarregar ou tela de saída); prova pelo robô. |
| C25 | U16 | PENDENTE | `Thread.Sleep` em `GameFrame.cs:1034`, `cnGUINanocom.cs:2230,2279,2329,2365`, `CnLoginMode.cs:916` | Bloqueia a página no WebGL | D | Médio (fluxo de saída e login) | Troca por espera sem bloqueio em `tools/compat/trocas.py`; prova: robô sem trava > 1 s. |
| C26 | N03 | PENDENTE | Sem teste | Trava do cursor com gesto | D | Baixo | Robô com clique (B47) e leitura de `document.pointerLockElement`. |
| C27 | U16 | PENDENTE | `Reporter.cs:337`: envia para fusionfall.com | Desligar o envio | D | Nenhum | Endereço vazio ou relativo; prova: 0 pedido externo no robô. |
| C28 | U16 | PENDENTE | `CnServerSelectionMode.cs:153,158` | OpenURL para site morto | D | Nenhum | Registrar e não abrir; prova: robô. |
| C29 | U16 | PENDENTE | Sem medida | Tamanho do PlayerPrefs | D | Baixo | Medir `localStorage`/IDBFS no robô após uma sessão. |
| C30 | U16 | PARCIAL | Provado no M1 (pacotes do login ao PC_MOVE) | Ida das 566 structs | D | Baixo | Teste de `StructureToPtr` das 566 no IL2CPP (mesmo verificador do PtrToStructure). |
| C31 | L03 | RESOLVIDO | commit 5adc834; `l03-ferramentas/resultados.md` | — | D | — | — |
| C32 | U16 | PENDENTE | Sem `link.xml` em `client/Assets` | Reflexão e SendMessage sob o linker | D | Médio | `link.xml` preservando Assembly-CSharp*; prova: build e robô sem erro novo. |
| C33 | U16 | PENDENTE | `AssetLoader.cs:1628`, `AssetData.cs:162` sem prova | System.IO no caminho Web | D | Baixo | Ler o caminho Web e provar que não chama; ou robô. |
| C34 | U17 | PENDENTE | Sem teste | CharacterController, degrau, rampa | H | Médio | Robô com ações em rampas e degraus conhecidos; juiz o RM. |
| C35 | N03 | PENDENTE | `auditoria-visual/r1/resumo.txt`: 80× "AudioContext was not allowed to start" (robô sem gesto) | Primeiro som depois do gesto | D | Baixo | Robô com clique (B47); prova: AudioContext `running`. |
| C36 | N03 | PENDENTE | Sem teste | Acento no chat e TextField | D | Baixo | Robô digita texto com acento; prova: chat no log do servidor. |
| B01 | U09 | RESOLVIDO | `ConversorDeBundles.cs:347-367` (página escala com faixas); `auditoria-visual/r1/resumo.txt`: canvas visível dentro da janela 1020×638 | — | D | — | — |
| B02 | U09 | PARCIAL | `defaultWebScreen` 1020×638 (`ConversorDeBundles.cs:381`); `auditoria-visual/r1/resumo.txt`: canvas 850×638 (4:3) e log "Setting resolution 1024 768" 3× | O jogo troca para 1024×768 (B04) | D | Baixo | Resolver B04. |
| B03 | U09 | PARCIAL | `config.devicePixelRatio = 1` (`ConversorDeBundles.cs:360`) | Medir com DPR 2 | D | Baixo | Robô com `--janela` e DPR 2; prova: buffer = 1020×638. |
| B04 | U09 | PENDENTE | `auditoria-visual/r1/resumo.txt`: "Setting resolution 1024 768 to Windowed" 3× | Desviar `SetResolution` no WebGL (o Web Player do 2.5 o ignorava em janela) | D | Baixo | Troca em `cnOption`/`GlobalManager` só no WebGL; prova: canvas 1020×638 no robô. |
| B05 | U09 | PARCIAL | Troca de texto com verificação (`Troca` lança exceção se o modelo mudar) | Modelo versionado em `Assets/WebGLTemplates` | D | Baixo | Mover a página para um modelo próprio; prova: página igual byte a byte à atual. |
| B06 | N03 | PENDENTE | Sem teste | Tela cheia e trava do cursor | D | Baixo | Robô com gesto (B47). |
| B07 | U18 | PARCIAL | `FF_DEV=0` gera build final (`scripts/publica-rm.sh`); build de trabalho é dev | Perfis Original e Melhorado (B11) | D | Baixo | Fechar com B11. |
| B08 | U18 | RESOLVIDO | commit 4b51bac: build final chega ao mundo em 8,5 s; wasm 33,0 MB, data 25,3 MB (`derived/webgl-rm/Build`) | — | D | — | — |
| B09 | U18 | PENDENTE | `exceptionSupport` FullWithoutStacktrace no final | Medir custo | D | Baixo | Medir tamanho e FPS com os dois modos; decidir por número. |
| B10 | U09 | PENDENTE | `ConversorDeBundles.cs:411-416`: `autologin.json` com login e senha de teste em `derived/webgl-rm/` e `derived/webgl-trabalho/`, servido por HTTP | Tirar da pasta pública | D | Baixo | Servir a credencial só do `tools/infra/servidor.py` para 127.0.0.1, fora da pasta do build. |
| B11 | U18 | PENDENTE | `find`: não existe | Dois perfis, mesmo código | D | Baixo | Depois do Marco B (regra de foco). |
| B12 | U08 | PENDENTE | `ProjectSettings.asset:15-16`: DefaultCompany/client | Grigon/FusionFall | D | Baixo (muda a pasta do cache e do PlayerPrefs) | Script U08 lê do mainData; prova: valor = original. |
| B13 | L02 | RESOLVIDO | `l02-infra/resultados.md` critério 3 (gzip negociado) | — | D | — | — |
| B14 | L02 | RESOLVIDO | `l02-infra/resultados.md` critérios 1–11 | — | D | — | — |
| B15 | U15 | PENDENTE | `derived/webgl-rm/bundles`: 531 MB só na zona livre | Medir LZMA x LZ4 e duplicação | D | Médio | U15, depois do U14. |
| B16 | U15 | PENDENTE | `Compat25.cs:103`: o bundle pedido usa a versão original do jogo, não o hash do manifesto; `webGLDataCaching: 1` | O navegador do RM pode servir bundle velho depois de cada reconversão (o robô usa perfil novo e não vê) | D | Baixo | Usar `man.GetAssetBundleHash(nome)` também no bundle pedido; prova: hash muda → novo download. |
| B17 | U08 | PENDENTE | `ProjectSettings.asset:89`: runInBackground 0 (original 1) | Sessão cai com a aba em segundo plano | D | Baixo | U08; prova: robô com a aba escondida 90 s sem desconexão no log do servidor. |
| B18 | U08 | PENDENTE | `AudioManager.asset:9`: Doppler 1 (original 0) | Pôr 0 | D | Baixo | U08. |
| B19 | U08 | PENDENTE | `InputManager.asset`: eixos divergentes | 13 eixos do mainData | D | Baixo | U08 (junto de A25). |
| B20 | U08 | PENDENTE | `QualitySettings.asset:7`: `m_CurrentQuality 5` (Ultra); original Good | Nível Good | D | Médio (sombra, filtro e LOD mudam a imagem) | U08 sozinho num build, com captura antes e depois. |
| B21 | U08 | PENDENTE | Ver A15 (`Inicio.unity` AmbientMode 0) | Flat 0,2 sem skybox | D | Baixo | Junto de A15. |
| B22 | U17 | PENDENTE | `DynamicsManager.asset:11`: sleep 0,005 | Calibrar | H | Baixo | U17; gabarito: fórmula do PhysX 2. |
| B23 | fechado | RESOLVIDO | Fechado sem ação no CONTRATO | — | D | — | — |
| B24 | N04 | PENDENTE | Sem medida | Pico de memória em 20 tiles | D | Baixo | Robô lê `performance.memory` e o heap do wasm. |
| B25 | U15 | PENDENTE | `Compat25.cs:116` (Dispose vazio) | Descarga de bundle | D | Médio | U15. |
| B26 | U15 | PENDENTE | Sem medida | DXT sem S3TC (Safari) | D | Médio | U15/N04 no Safari. |
| B27 | U12 | PARCIAL | Igual a C09: travada caiu (94fb945; r1 0 travadas > 100 ms depois de estável) | Carga ainda síncrona | D | Alto | Ver C09. |
| B28 | U12 | PENDENTE | `webGLThreadsSupport: 0` | ShaderVariantCollection | D | Baixo | Coleção de variantes; métrica: picos na primeira vista. |
| B29 | N04 | PENDENTE | Sem medida válida | Travada ao cruzar tile | D | Baixo | Robô com ações andando 3 tiles. |
| B30 | U01 | RESOLVIDO | commit e51a3b4; `u01-comando-unico/resultados.md` | — | D | — | — |
| B31 | U02 | RESOLVIDO | `rodada-172911/auditoria-resumo.txt`: `versao_conversor` igual | — | D | — | — |
| B32 | U19 | PENDENTE | Sem cache por hash | Conversão incremental | D | Médio | U19, depois do U15. |
| B33 | U10 | RESOLVIDO | `rodada-172911/auditoria-resumo.txt`: divergência 0 | — | D | — | — |
| B34 | U01 | RESOLVIDO | `rodada-145544/fases.tsv`: build pulado com P1 falho | — | D | — | — |
| B35 | U01 | RESOLVIDO | `rodada-172911/amostra.txt`: 150/150 (classes 48, 115 e 156 sem comparação) | — | D | — | — |
| B36 | U01 | RESOLVIDO | Pasta datada por rodada (`Migracao.cs:22-24`) | — | D | — | — |
| B37 | U01 | RESOLVIDO | `fases.tsv` com segundos | — | D | — | — |
| B38 | L01 | RESOLVIDO | commit 421cd47; `l01-robo/resultados.md` | Ações (ver B47) | D | — | — |
| B39 | N01 | PARCIAL | `auditoria-visual/r1/resumo.txt`: 0 erros no login → mundo parado | Erros nos outros caminhos | D | Baixo | Igual a C02. |
| B40 | N04 | PENDENTE | Sem prova | Safari e Firefox | D | Baixo | Robô nos três navegadores (N04). |
| B41 | L02 | RESOLVIDO | `l02-infra/resultados.md`: gzip em 127.0.0.1 | — | D | — | — |
| B42 | L02 | PARCIAL | `tools/infra/infra.py`; `l02-infra/resultados.md` | Subir e parar do OpenFusion e das pontes não provados | D | Baixo | Rodar `infra.py parar/subir --so openfusion,pontes` numa janela sem jogador. |
| B43 | RM | DECISÃO DO RM | CONTRATO §5 (padrão: não até o Marco A2) | Decisão do RM | D | — | — |
| B44 | RM | DECISÃO DO RM | `docs/PENDENCIAS.md` (PID 49743 nas portas 23000/23001) | Decisão do RM | D | — | — |
| B45 | RM | DECISÃO DO RM | `run/openfusion/config.ini:111` accountlevel=1; `auditoria-visual/r1/resumo.txt`: "(GM) Testeqok" | Nível da conta do RM | D | — | — |
| B46 | L02 | PARCIAL | `config.ini:28` dbsaveinterval=60; `travada/rm-4/resumo.txt`: "Saving 1 players to DB" (uma gravação) | Medir o intervalo de 60 s | D | Nenhum | Ler o log do servidor por 3 min com um jogador e contar as gravações. |
| J01 | N02 | PENDENTE | Robô só prova login → mundo parado (5 tipos de pacote, `auditoria-visual/r1/resumo.txt`) | Só `?auto=1` provado; login digitado, LOGIN_FAIL e PC_EXIT_DUPLICATE não | D na evidência; H na aparência | Baixo | Depois do B47: um cenário do robô por sistema, com o evento esperado no log do servidor. |
| J02 | N02 | PENDENTE | Robô só prova login → mundo parado (5 tipos de pacote, `auditoria-visual/r1/resumo.txt`) | Criação e seleção só pelo arnês (`S6/F1Mundo.cs`) | D na evidência; H na aparência | Baixo | Depois do B47: um cenário do robô por sistema, com o evento esperado no log do servidor. |
| J03 | N02 | PENDENTE | Robô só prova login → mundo parado (5 tipos de pacote, `auditoria-visual/r1/resumo.txt`) | Tutorial nunca rodou (personagem do robô já tem TutorialFlag) | D na evidência; H na aparência | Baixo | Depois do B47: um cenário do robô por sistema, com o evento esperado no log do servidor. |
| J04 | U14 | PARCIAL | Zona livre: materiais nulos 0 e scripts 0 de divergência (`rodada-172911/auditoria-resumo.txt`); 38 tiles no build | 132 tiles da zona paga; UnloadDong sem prova | D | Médio | Perfil completo (A26) + C17. |
| J05 | N02 | PENDENTE | Robô só prova login → mundo parado (5 tipos de pacote, `auditoria-visual/r1/resumo.txt`) | Pulo e gatilhos Ep* sem prova | D na evidência; H na aparência | Baixo | Depois do B47: um cenário do robô por sistema, com o evento esperado no log do servidor. |
| J06 | N02 | PENDENTE | Robô só prova login → mundo parado (5 tipos de pacote, `auditoria-visual/r1/resumo.txt`) | Mobs e combate nunca vistos | D na evidência; H na aparência | Baixo | Depois do B47: um cenário do robô por sistema, com o evento esperado no log do servidor. |
| J07 | N02 | PENDENTE | Robô só prova login → mundo parado (5 tipos de pacote, `auditoria-visual/r1/resumo.txt`) | Nanos sem prova; 4 de 40 modelos (P08) | D na evidência; H na aparência | Baixo | Depois do B47: um cenário do robô por sistema, com o evento esperado no log do servidor. |
| J08 | N02 | PENDENTE | Robô só prova login → mundo parado (5 tipos de pacote, `auditoria-visual/r1/resumo.txt`) | Missões sem prova. O `case` ausente de `REP_PC_SET_CURRENT_MISSION_ID` também falta no original (grep: só a struct e o define); não é defeito de migração | D na evidência; H na aparência | Baixo | Depois do B47: um cenário do robô por sistema, com o evento esperado no log do servidor. |
| J09 | N02 | PENDENTE | Robô só prova login → mundo parado (5 tipos de pacote, `auditoria-visual/r1/resumo.txt`) | Itens, inventário e banco sem prova | D na evidência; H na aparência | Baixo | Depois do B47: um cenário do robô por sistema, com o evento esperado no log do servidor. |
| J10 | N02 | PENDENTE | Robô só prova login → mundo parado (5 tipos de pacote, `auditoria-visual/r1/resumo.txt`) | Vendedores e combinação sem prova | D na evidência; H na aparência | Baixo | Depois do B47: um cenário do robô por sistema, com o evento esperado no log do servidor. |
| J11 | N02 | PENDENTE | Robô só prova login → mundo parado (5 tipos de pacote, `auditoria-visual/r1/resumo.txt`) | Troca sem prova | D na evidência; H na aparência | Baixo | Depois do B47: um cenário do robô por sistema, com o evento esperado no log do servidor. |
| J12 | N02 | PENDENTE | Robô só prova login → mundo parado (5 tipos de pacote, `auditoria-visual/r1/resumo.txt`) | Grupo sem prova | D na evidência; H na aparência | Baixo | Depois do B47: um cenário do robô por sistema, com o evento esperado no log do servidor. |
| J13 | N02 | PENDENTE | Robô só prova login → mundo parado (5 tipos de pacote, `auditoria-visual/r1/resumo.txt`) | Amigos sem prova | D na evidência; H na aparência | Baixo | Depois do B47: um cenário do robô por sistema, com o evento esperado no log do servidor. |
| J14 | N02 | PENDENTE | Robô só prova login → mundo parado (5 tipos de pacote, `auditoria-visual/r1/resumo.txt`) | Email sem prova | D na evidência; H na aparência | Baixo | Depois do B47: um cenário do robô por sistema, com o evento esperado no log do servidor. |
| J15 | N02 | PENDENTE | Robô só prova login → mundo parado (5 tipos de pacote, `auditoria-visual/r1/resumo.txt`) | Chat sem prova de digitação (caixa desenha na captura r1) | D na evidência; H na aparência | Baixo | Depois do B47: um cenário do robô por sistema, com o evento esperado no log do servidor. |
| J16 | N02 | PENDENTE | Robô só prova login → mundo parado (5 tipos de pacote, `auditoria-visual/r1/resumo.txt`) | Transporte sem prova | D na evidência; H na aparência | Baixo | Depois do B47: um cenário do robô por sistema, com o evento esperado no log do servidor. |
| J17 | N02 | PENDENTE | Robô só prova login → mundo parado (5 tipos de pacote, `auditoria-visual/r1/resumo.txt`) | Corridas sem prova | D na evidência; H na aparência | Baixo | Depois do B47: um cenário do robô por sistema, com o evento esperado no log do servidor. |
| J18 | N02 | PENDENTE | Robô só prova login → mundo parado (5 tipos de pacote, `auditoria-visual/r1/resumo.txt`) | Ovos e buffs sem prova | D na evidência; H na aparência | Baixo | Depois do B47: um cenário do robô por sistema, com o evento esperado no log do servidor. |
| J19 | N02 | PENDENTE | Robô só prova login → mundo parado (5 tipos de pacote, `auditoria-visual/r1/resumo.txt`) | Música e som sem prova; AudioContext bloqueado sem gesto (C35); PastMusic na zona paga | D na evidência; H na aparência | Baixo | Depois do B47: um cenário do robô por sistema, com o evento esperado no log do servidor. |
| J20 | N02 | PARCIAL | HUD, minimapa, barra rápida e caixa do chat desenham (captura r1) | 54 janelas sem prova | D na evidência; H na aparência | Baixo | N03 com robô com ações. |
| J21 | N02 | PENDENTE | Robô só prova login → mundo parado (5 tipos de pacote, `auditoria-visual/r1/resumo.txt`) | Comandos de GM sem prova | D na evidência; H na aparência | Baixo | Depois do B47: um cenário do robô por sistema, com o evento esperado no log do servidor. |
| J22 | N02 | PENDENTE | Robô só prova login → mundo parado (5 tipos de pacote, `auditoria-visual/r1/resumo.txt`) | Saída: ExternalCall só registra (C24) | D na evidência; H na aparência | Baixo | Depois do B47: um cenário do robô por sistema, com o evento esperado no log do servidor. |
| I01 | N03 | PENDENTE | Estilos das skins convertidos (C07: 1.018 = 498 + 26×20); 0 "Unable to find style" no r1 | Carga; abrir, usar e fechar sem prova | D na evidência; H na aparência | Baixo | N03: o robô abre cada janela, conta exceções e grava captura; juiz da aparência o RM. |
| I02 | N03 | PENDENTE | Estilos das skins convertidos (C07: 1.018 = 498 + 26×20); 0 "Unable to find style" no r1 | Launcher, EULA, servidor (OpenURL morto, C28); abrir, usar e fechar sem prova | D na evidência; H na aparência | Baixo | N03: o robô abre cada janela, conta exceções e grava captura; juiz da aparência o RM. |
| I03 | N03 | PARCIAL | Estilos das skins convertidos (C07: 1.018 = 498 + 26×20); 0 "Unable to find style" no r1 | Login desenha (f1-4a-login); digitação não provada; abrir, usar e fechar sem prova | D na evidência; H na aparência | Baixo | N03: o robô abre cada janela, conta exceções e grava captura; juiz da aparência o RM. |
| I04 | N03 | PENDENTE | Estilos das skins convertidos (C07: 1.018 = 498 + 26×20); 0 "Unable to find style" no r1 | Seleção; abrir, usar e fechar sem prova | D na evidência; H na aparência | Baixo | N03: o robô abre cada janela, conta exceções e grava captura; juiz da aparência o RM. |
| I05 | N03 | PENDENTE | Estilos das skins convertidos (C07: 1.018 = 498 + 26×20); 0 "Unable to find style" no r1 | Criação; abrir, usar e fechar sem prova | D na evidência; H na aparência | Baixo | N03: o robô abre cada janela, conta exceções e grava captura; juiz da aparência o RM. |
| I06 | N03 | PARCIAL | Estilos das skins convertidos (C07: 1.018 = 498 + 26×20); 0 "Unable to find style" no r1 | HUD e minimapa desenham na captura r1; abrir, usar e fechar sem prova | D na evidência; H na aparência | Baixo | N03: o robô abre cada janela, conta exceções e grava captura; juiz da aparência o RM. |
| I07 | N03 | PARCIAL | Estilos das skins convertidos (C07: 1.018 = 498 + 26×20); 0 "Unable to find style" no r1 | Barra rápida desenha na captura r1; abrir, usar e fechar sem prova | D na evidência; H na aparência | Baixo | N03: o robô abre cada janela, conta exceções e grava captura; juiz da aparência o RM. |
| I08 | N03 | PARCIAL | Estilos das skins convertidos (C07: 1.018 = 498 + 26×20); 0 "Unable to find style" no r1 | Caixa do chat desenha na captura r1; digitação não; abrir, usar e fechar sem prova | D na evidência; H na aparência | Baixo | N03: o robô abre cada janela, conta exceções e grava captura; juiz da aparência o RM. |
| I09 | N03 | PENDENTE | Estilos das skins convertidos (C07: 1.018 = 498 + 26×20); 0 "Unable to find style" no r1 | Nomes e balões; abrir, usar e fechar sem prova | D na evidência; H na aparência | Baixo | N03: o robô abre cada janela, conta exceções e grava captura; juiz da aparência o RM. |
| I10 | N03 | PENDENTE | Estilos das skins convertidos (C07: 1.018 = 498 + 26×20); 0 "Unable to find style" no r1 | Mensagens do sistema; abrir, usar e fechar sem prova | D na evidência; H na aparência | Baixo | N03: o robô abre cada janela, conta exceções e grava captura; juiz da aparência o RM. |
| I11 | N03 | PENDENTE | Estilos das skins convertidos (C07: 1.018 = 498 + 26×20); 0 "Unable to find style" no r1 | Interação com NPC (fala); abrir, usar e fechar sem prova | D na evidência; H na aparência | Baixo | N03: o robô abre cada janela, conta exceções e grava captura; juiz da aparência o RM. |
| I12 | N03 | PENDENTE | Estilos das skins convertidos (C07: 1.018 = 498 + 26×20); 0 "Unable to find style" no r1 | Missões; abrir, usar e fechar sem prova | D na evidência; H na aparência | Baixo | N03: o robô abre cada janela, conta exceções e grava captura; juiz da aparência o RM. |
| I13 | N03 | PENDENTE | Estilos das skins convertidos (C07: 1.018 = 498 + 26×20); 0 "Unable to find style" no r1 | Mapa do mundo; abrir, usar e fechar sem prova | D na evidência; H na aparência | Baixo | N03: o robô abre cada janela, conta exceções e grava captura; juiz da aparência o RM. |
| I14 | N03 | PENDENTE | Estilos das skins convertidos (C07: 1.018 = 498 + 26×20); 0 "Unable to find style" no r1 | Transporte; abrir, usar e fechar sem prova | D na evidência; H na aparência | Baixo | N03: o robô abre cada janela, conta exceções e grava captura; juiz da aparência o RM. |
| I15 | N03 | PENDENTE | Estilos das skins convertidos (C07: 1.018 = 498 + 26×20); 0 "Unable to find style" no r1 | Inventário; abrir, usar e fechar sem prova | D na evidência; H na aparência | Baixo | N03: o robô abre cada janela, conta exceções e grava captura; juiz da aparência o RM. |
| I16 | N03 | PENDENTE | Estilos das skins convertidos (C07: 1.018 = 498 + 26×20); 0 "Unable to find style" no r1 | Troca, loja, banco; abrir, usar e fechar sem prova | D na evidência; H na aparência | Baixo | N03: o robô abre cada janela, conta exceções e grava captura; juiz da aparência o RM. |
| I17 | N03 | PENDENTE | Estilos das skins convertidos (C07: 1.018 = 498 + 26×20); 0 "Unable to find style" no r1 | E-mail; abrir, usar e fechar sem prova | D na evidência; H na aparência | Baixo | N03: o robô abre cada janela, conta exceções e grava captura; juiz da aparência o RM. |
| I18 | N03 | PENDENTE | Estilos das skins convertidos (C07: 1.018 = 498 + 26×20); 0 "Unable to find style" no r1 | Loja paga; abrir, usar e fechar sem prova | D na evidência; H na aparência | Baixo | N03: o robô abre cada janela, conta exceções e grava captura; juiz da aparência o RM. |
| I19 | N03 | PENDENTE | Estilos das skins convertidos (C07: 1.018 = 498 + 26×20); 0 "Unable to find style" no r1 | Combinação; abrir, usar e fechar sem prova | D na evidência; H na aparência | Baixo | N03: o robô abre cada janela, conta exceções e grava captura; juiz da aparência o RM. |
| I20 | N03 | PENDENTE | Estilos das skins convertidos (C07: 1.018 = 498 + 26×20); 0 "Unable to find style" no r1 | Nanos; abrir, usar e fechar sem prova | D na evidência; H na aparência | Baixo | N03: o robô abre cada janela, conta exceções e grava captura; juiz da aparência o RM. |
| I21 | N03 | PENDENTE | Estilos das skins convertidos (C07: 1.018 = 498 + 26×20); 0 "Unable to find style" no r1 | Opções (resolução, B04); abrir, usar e fechar sem prova | D na evidência; H na aparência | Baixo | N03: o robô abre cada janela, conta exceções e grava captura; juiz da aparência o RM. |
| I22 | N03 | PENDENTE | Estilos das skins convertidos (C07: 1.018 = 498 + 26×20); 0 "Unable to find style" no r1 | Guia; abrir, usar e fechar sem prova | D na evidência; H na aparência | Baixo | N03: o robô abre cada janela, conta exceções e grava captura; juiz da aparência o RM. |
| I23 | N03 | PENDENTE | Estilos das skins convertidos (C07: 1.018 = 498 + 26×20); 0 "Unable to find style" no r1 | Corrida; abrir, usar e fechar sem prova | D na evidência; H na aparência | Baixo | N03: o robô abre cada janela, conta exceções e grava captura; juiz da aparência o RM. |
| I24 | N03 | PENDENTE | Estilos das skins convertidos (C07: 1.018 = 498 + 26×20); 0 "Unable to find style" no r1 | Sair, ressurreição (ExternalCall, C24); abrir, usar e fechar sem prova | D na evidência; H na aparência | Baixo | N03: o robô abre cada janela, conta exceções e grava captura; juiz da aparência o RM. |
| I25 | N03 | PENDENTE | Estilos das skins convertidos (C07: 1.018 = 498 + 26×20); 0 "Unable to find style" no r1 | GUIText e cnMoviePlayer (C21, C22); abrir, usar e fechar sem prova | D na evidência; H na aparência | Baixo | N03: o robô abre cada janela, conta exceções e grava captura; juiz da aparência o RM. |
| I26 | N03 | DECISÃO DO RM | 7 ferramentas de teste do bloco D | Decidir se ficam fora do teto | D | — | — |
| P01 | U05 | PARCIAL | Igual a A20 (2.556 eventos nos 1.915 clipes convertidos) | Prova no navegador | D | Baixo | Ver A20. |
| P02 | U05 | PENDENTE | Igual a A21 (`BuildFloats` sem chamador) | Curvas de material | D | Baixo | Ver A21. |
| P03 | N02 | PARCIAL | Avatar vestido e parado na captura r1 | Andar e aditivas `height`/`shape` | H | Baixo | Robô com ações: andar 5 s com captura. |
| P04 | fechado | RESOLVIDO | Fechado sem ação no CONTRATO (ausente também no original) | — | D | — | — |
| P05 | fechado | RESOLVIDO | Fechado sem ação no CONTRATO (já migrado e medido) | — | D | — | — |
| P06 | N02 | PENDENTE | Prefabs existem (zonalivre.py); nenhum mob visto | Mobs no navegador | D na evidência | Baixo | Robô vai até um mob conhecido e lê NPC_ENTER no log. |
| P07 | N02 | PENDENTE | 156 tipos com prefab; nenhum NPC provado | NPCs e HNPCLook | D na evidência | Baixo | Igual a P06. |
| P08 | U14 | PENDENTE | `ResourceLocator.cs:76-160`; Nano.resourceFile só no perfil completo | 36 de 40 modelos de nano | D | Médio | Perfil completo (A26). |
| P09 | N02 | PENDENTE | 11 convertidos; sem prova | Veículos | D na evidência | Baixo | N02. |
| P10 | U07 | RESOLVIDO | Toon e Skin traduzidos (`ShadersOriginais`, 173 shaders); `shaders-pedidos.txt` sem falta; avatar com shader original na captura r1 | — | D | — | — |
| P11 | fechado | RESOLVIDO | Fechado sem ação no CONTRATO | — | D | — | — |
| P12 | N02 | PENDENTE | 22 materiais sem textura já no original | Conferir se aparecem brancos | H | Nenhum | N02: captura; se branco igual ao original, fechar. |
| P13 | L04 | RESOLVIDO | commit 5adc834; `l04-xdt/resultados.md` | — | D | — | — |
| P14 | fechado | RESOLVIDO | Fechado sem ação no CONTRATO | — | D | — | — |
| P15 | N02 | PENDENTE | Nunca rodou | Tutorial ponta a ponta | D na evidência | Médio (backup do banco) | Conta nova com TutorialFlag 0; backup do banco; robô com ações. |
## 2. Itens novos achados na leitura do código

| ID | Pacote sugerido | Estado | Evidência | O que falta | Tipo | Risco ao corrigir | Como corrigir com segurança |
|---|---|---|---|---|---|---|---|
| A31 | U13 | PENDENTE (HIPÓTESE) | `S5Tile.cs:1236-1249` recompõe os pesos do terreno (w_i = a_i·Π(1−a_j)); o shader original traduzido soma os alfas crus (`Lightmap-FirstPass.shader` frag; `Lightmap-AddPass.shader:14` `Blend One One`) | Com o shader original, os pesos deviam ser os alfas do 2.5 sem recomposição; diverge onde 3+ camadas se sobrepõem | H | Médio (cor do chão nos 170 tiles) | Spike em 1 tile: alfas crus x recompostos, A/B do RM no mesmo ponto; só então reconverter. |
| A32 | U05 | PENDENTE (HIPÓTESE) | `PorCaminho/.../skybox.mat.mat` tem `m_Name: skybox.mat`; áudio gravado como `vo/…wav.ogg` (clipe com nome `…wav`); A30 só tratou texturas (`ConversorDeBundles.cs:114-117`) | Nome do material, áudio e prefab gravados por caminho = nome do arquivo, não o `m_Name` original; o jogo compara `clip.name` (`cntutorialscript.cs:264`) e `material.name` (`cnPlayerCamera.cs:332`) | D | Baixo | Primeiro confirmar: ler o `m_Name` original de `skybox.mat` e de um `.wav` com `tools/varredura/original/le25.py`. Se divergir, gravar o arquivo com o nome original, como A30, e a amostra passa a comparar o nome. |
| C37 | U16 | PENDENTE | `auditoria-visual/r1`: 10× "Trying to get length of sound which is not loaded yet" | `AudioClip.length` = 0 antes da carga; no 2.5 o clipe chegava carregado | D (causa H) | Baixo | Importar os clipes convertidos com `preloadAudioData` e sem carga em segundo plano; prova: aviso = 0. |
| C38 | U17 | PENDENTE | `tools/shaders/traduz.py:91-94`: `state.light[i].ambient` = 0 e atenuação aproximada; passes viram `LightMode Vertex` (`:438-441`) | Semântica da luz nos shaders traduzidos sem gabarito | H | Médio (brilho de avatar, NPC e objetos) | Gabarito do RM (A/B) num ponto fixo, uma variável por rodada (ambiente, depois atenuação). |
| B47 | L01 | PENDENTE | `robo/robo.mjs` e `robo/cdp.mjs` sem `Input.dispatchKeyEvent`/`dispatchMouseEvent` | O robô não anda, não clica e não digita; nenhuma prova de N02/N03 é possível | D | Nenhum (fora de `client/`) | Ações por DevTools (tecla, clique, texto) com roteiro em arquivo; prova: `PC_MOVE` e `SEND_FREECHAT` no log do servidor. |
| B48 | U01 | PENDENTE | `AuditoriaConservacao.cs` (métricas da linha `nomes`): sem texturas por propriedade, curvas de material, eventos de animação, partículas, material com shader original, Skybox, Light e Camera | "0 divergência" não cobre A03, A20, A21 e partículas; a fase tiles não grava na bancada os contadores do conversor (só `conversao.tsv`), então "textura com erro" e "shader sem porte" dos tiles não aparecem | D | Baixo | Somar as métricas; rodar só a fase auditoria (~20 s); divergência nova vira item. |
| B49 | U18 | PENDENTE | `scripts/publica-rm.sh` publica o build do RM sem conferir P1/P3 do build de trabalho (só a fase build) | Regra 3 do CONTRATO (o build do RM só muda depois de P1, P2, P3) | D | Baixo | Exigir `fases.tsv` com P1 ok e um `resumo.txt` do robô com P3 passou antes de copiar. |
| A33 | U02 (emenda E5) | PENDENTE | `S5Tile.cs:1186-1190` decodifica para RGBA32; `ConverteMundo.cs` `Comprime` recomprime em DXT; `ConversorDeBundles.cs:130-136` grava PNG | Textura descomprimida e recomprimida: o P1b (hash canônico, E5) falha por construção | D | Médio (todas as texturas; tamanho dos bundles) | Copiar os blocos DXT originais para `Texture2D` no formato original (`LoadRawTextureData`); prova: P1b por textura. |
| B50 | U01 (emenda E5) | PENDENTE | CONTRATO §9 E5 (portão P1b); `Migracao.cs` não tem fase de hash canônico | Os itens marcados RESOLVIDO por contagem (P1) ainda não passaram no P1b | D | Baixo | Fase `hash` no comando único, por classe, com o original decodificado pelo Leitor25; começar por malha e clipe. |

## 3. Ordem segura de correção

### Custos e regras

| Onde a mudança cai | O que precisa rodar | Tempo medido |
|---|---|---|
| `Editor/S5`, `Plugins/Leitor25` ou `Editor/Fase1/ConverteMundo.cs` (entram no hash `VersaoConversor.cs`; `MontaInicio` também mora no `ConverteMundo.cs`) | tiles + bundles + auditoria + amostra + build | tiles 299–453 s; bundles 1.440–1.833 s; total ≈ 30–40 min (`rodada-162944`, `rodada-172911`) |
| `Editor/Fase1/ConversorDeBundles.cs` fora do `Compila` (nomes, importação) | bundles + auditoria + amostra + build (a versão dos tiles não muda) | ≈ 25–30 min |
| Código de execução (`Scripts`, `Plugins/FusionFall`, `Compat`), `ProjectSettings`, página (`ConversorDeBundles.Compila`) | só build | 12–55 s |
| `Editor/Fase3/AuditoriaConservacao.cs` | só a fase auditoria | 16–28 s |
| `robo/`, `tools/` | nenhum Unity | — |

1. Um Unity por vez. Com o Unity aberto, prepare a mudança em `derived/pendente/` e instale entre duas rodadas.
2. Um grupo determinístico (D) junta só itens da mesma natureza num build, cada um com métrica própria, para a regressão ficar atribuível. Um item heurístico (H) roda sozinho, com uma variável por rodada e no máximo 3 rodadas.
3. Prova de todo grupo: portões da rodada e depois `node robo/robo.mjs` com captura no mesmo ponto do r1. Compare com o `--base` do r1 para achar erro novo.
4. O build do RM só muda depois de P1, P2 e P3 do build de trabalho (B49).
5. Faça backup do banco antes de qualquer teste que muda personagem (tutorial, combate, itens).

### Grupos, nesta ordem

| Ordem | Grupo | Itens | Custo | Prova |
|---|---|---|---|---|
| 0 | **Sem Unity (paralelo a tudo)** | B47 (ações do robô), B49 (publicação confere P1/P3), B10, parte do servidor (credencial servida só pelo `servidor.py`, fora da pasta do build); a parte do `Compila` vai no grupo 2b | 0 | `PC_MOVE` e chat no log do servidor; `curl` do `autologin.json` no build = 404 |
| 1 | **Auditoria mais larga, só leitura** | B48 (métricas novas: textura por propriedade, curvas, eventos, partículas, Skybox; contadores da fase tiles na bancada) e B50 (fase P1b de hash canônico sobre o convertido atual) | 1 rodada de auditoria (~20 s) mais a fase hash (tempo não medido) | Lista real das divergências antes das rodadas de 40 min; pode rebaixar itens RESOLVIDO; cada divergência vira item |
| 2a | **Só build: valores do U08** | B17, B12, B18, B19 + A25 | 1 build (~1 min) | Valor lido = mainData; robô com a aba escondida 90 s sem queda |
| 2b | **Só build: página e resolução** | B04 + B02, B10 (o `Compila` deixa de gravar `autologin.json`), C24, B16 | 1 build (~1 min) | Robô: canvas 1020×638; `autologin.json` = 404; hash do bundle no pedido |
| 2c | **Só build: código de execução** | C20, C25, C27, C28, C32, C15 | 1 build (~1 min) | Robô: 0 erro novo, nenhuma trava > 1 s, 0 pedido externo |
| 3 | **Só build, imagem** | B20 (qualidade Good), sozinho | 1 build | Captura antes e depois no mesmo ponto; juiz o RM |
| 4 | **Reconversão completa, determinística** | A17 (céu), A15 + B21 (ambiente da Inicio), A19, A21 + P02, A22, A23, C06, C13 (lightmap legível), C37 (áudio pré-carregado), A32 só se a leitura do `m_Name` confirmar | 1 rodada completa (~40 min) | P1 com as métricas do grupo 1; amostra com nome; robô: `_Tint` do céu muda, aviso de som = 0, malha não resolvida = 0 |
| 5 | **Hash canônico (E5)** | A33 (blocos DXT originais) e o que o P1b do grupo 1 apontar | 1 rodada completa (~40 min) + fase hash | P1b = 0 por classe; tamanho dos bundles medido |
| 6 | **Terreno, heurístico, uma variável por rodada** | A14 (já na rodada em curso), depois A31 (pesos crus), depois A13 (grama), depois A12 | 1 rodada completa por variável | A/B do RM no mesmo ponto e exposição |
| 7 | **Zona paga** | A26, A27, A28, P08, J04, C18 | `scripts/migrar.sh completo` (181 resourceFiles contra 42; tempo não medido) | P1, P1b, P2; robô numa área paga |
| 8 | **Carga assíncrona** | C09 + B27, C19, B28 | Só build, mas risco alto: spike isolado | Nenhuma trava > 100 ms; 0 erro novo; 10 rodadas seguidas no mundo |
| 9 | **Jornada e janelas (trilha N)** | J01–J22, I01–I25, P03, P06, P07, P09, P12, P15, A06–A11, A20 + P01, C02, B39, C26, C35, C36, B06, C34 | Só robô, depois do grupo 0 | Um cenário por sistema; evento esperado no log do servidor; captura para o RM |
| 10 | **Heurísticos do motor** | C10, C11, C12, C14, C16, C38, B22, C05 (juízo) | Só build, um por rodada | Gabarito da fórmula do 2.x ou A/B do RM |
| 11 | **Memória, tamanho e navegadores** | B15, B25, B26, C17, B24, B29, B40, B09, B11, B07, B05, B03, B32, B42 | Depois do grupo 7 | Métricas do U15 e N04 |
