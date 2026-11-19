# Plano de auditoria da migração

Pedido do RM (2026-11-19): revisar tudo o que foi migrado e listar tudo o que falta migrar. Meta: o jogo idêntico ao original.

Este plano junta as auditorias que já existem e cobre as lacunas que os defeitos de 19/11 mostraram. Ele não repete o contrato: `docs/CONTRATO.md` manda na execução, `docs/COBERTURA.md` guarda o inventário fechado do original e `docs/paridade/` guarda a lista de portabilidade.

## 1. Por que um plano novo

As auditorias de hoje conferem **dados**: assets por hash canônico e a árvore de cada tile campo a campo. Elas passam com 0 divergências. Mesmo assim, o RM achou defeitos que nenhuma delas pega:

| Defeito de 19/11 | Camada onde nasceu | Por que a auditoria de dados não pegou |
|---|---|---|
| «Network Close» | plataforma: ponteiro com sinal no plugin JS acima de 2 GB | o pacote estava certo na memória; a cópia saía errada |
| Névoa ausente | configuração do build: variantes de névoa descartadas | o shader e os dados de névoa eram iguais ao original |
| Distância de visão curta | API com outro valor no navegador: 1 núcleo | o código e a regra eram iguais ao original |
| SETTINGS vazio | conversor: `bool[]` gravado como nulo | a auditoria contava o campo nulo como «ok» |

Conclusão: dado igual não basta. O plano audita também a configuração, a API do motor, o valor em execução e a imagem.

## 2. Regra de prova

- **Oráculo:** a fonte que diz o certo. Na ordem de preferência: arquivo original (hash), código original aplicado aos dados originais, gabarito visual do original.
- **Pronto:** o comando de prova roda e mostra 0 divergências, ou cada divergência tem causa escrita e decisão do RM.
- **Sem oráculo:** o item fica «sem prova». Ele nunca vira «ok» por inspeção.
- **Descoberta:** cada camada tem um script que gera a lista a partir do original. A lista não depende de memória nem do RM (`descoberta fechada`).

## 3. Camadas, oráculo e estado

| # | Camada | Oráculo | Prova automática | Estado em 19/11 | Lacuna |
|---|---|---|---|---|---|
| A | Conteúdo: malhas, texturas, áudio, materiais, clipes | arquivos originais | fase `hash` (P1b) | zona livre: 74.491 de 74.548 iguais; 57 clipes divergem (rotação de textura, `_FatFactor`) | perfil completo (zona paga, nanos, músicas): rodada de 19/11 em andamento |
| B | Cena e tiles: objetos, componentes, campos dos scripts | `main.unity3d` e os 170 tiles originais | fases `auditoria` e `cena` | 0 divergências; 35.879 scripts e 51.992 referências iguais | o campo nulo contado como «ok» (caso `bool[]`): auditar por **valor**, não só por presença |
| C | Configuração do projeto e do build | managers do `mainData` (Graphics, Quality, Physics, Time, Input, Audio) e o que o 2.5 fazia sem opção | nenhuma completa (pacote U08 em parte) | névoa: provada a falha; memória 4 GB decidida | script novo C1 |
| D | Shaders: tradução, compilação, variantes e efeito | 188 shaders originais | nenhuma de variantes | 168 compilam; o do terreno só tem a variante sem névoa nos bundles antigos | scripts novos D1 e D2 |
| E | Código e API do motor | código original decompilado | `tools/compat/trocas.py` confere cada troca por contagem | trocas conferidas; itens «APROXIMAÇÃO» na `Compat25` sem gabarito | inventário E1 de toda API do Unity usada, com o comportamento no WebGL |
| F | Plataforma: rede, plugins JS, memória, arquivos salvos | protocolo do OpenFusion; o web player 2.5 | registrador `robo/tap-internacional.mjs`; escuta do `WebSocket.send` | ponteiro corrigido e provado na sessão do RM | auditoria F1 de todo plugin JS e de `PlayerPrefs` |
| G | Valores em execução | o código original aplicado aos dados originais e à máquina | nenhuma | névoa e distância lidas por registro temporário | sonda G1 permanente |
| H | Imagem | gabarito visual do original | robô com captura; contagem de magenta e de preto | sem gabarito; A/B só por comparação interna | gabarito H1 (decisão do RM) |
| I | Sistemas de jogo (jornada N02) | servidor OpenFusion e o comportamento do original | robô + log do servidor | 19 de 818 itens provados (`docs/paridade/RESUMO.md`); veículo, e-mail e corrida falham | jornada completa |
| J | Interface (N03) | layout e estilos originais | robô: 0 «Unable to find style», 0 exceção | MY STUFF coberto; mini mapa e retângulo rosa sem causa | janela por janela |
| K | Desempenho, memória e navegadores (N04) | metas do `docs/PLANO.md` | robô: FPS, travadas, heap | heap 3,2 GB no mundo todo; só Chrome medido | Safari e Firefox (aprovação do RM) |

## 4. Auditorias novas

Cada uma gera lista, compara com o oráculo e falha com divergência. Todas entram como fase do `scripts/migrar.sh` ou como passo do robô.

- **C1 — Configuração.** Lê cada manager do `mainData` original e compara com `client/ProjectSettings`, valor a valor. Depois lista o que o build do Unity 6 faz e o 2.5 não fazia: remoção de variantes (névoa, lightmap, instancing), compressão, memória, cor linear ou gama, ordem de execução. Cada diferença precisa de razão escrita.
- **D1 — Variantes nos bundles.** Para cada shader em cada bundle (UnityPy, `m_PlayerSubPrograms`), lista as palavras-chave compiladas e as compara com as que o jogo liga em execução (`fog`, lightmap, `multi_compile` declarados). Falha se falta variante. Esse teste teria pego a névoa.
- **D2 — Shader quebrado em execução.** O robô conta os pixels magenta e os objetos com o shader de erro em cada tile.
- **E1 — Inventário de API.** Lista cada chamada a `UnityEngine.*` no código decompilado e a classifica em quatro grupos: igual, trocada pela `Compat25`, aproximada e com comportamento diferente no WebGL. Exemplos já achados: `SystemInfo` (1 núcleo), `Thread.Sleep` (volta na hora), `Application.platform`, `Screen`, `PlayerPrefs`, `Input`, `Time`. Item do último grupo sem decisão bloqueia o «pronto».
- **F1 — Plugins JS e ponteiros.** Cada `DllImport("__Internal")` e cada `.jslib`: ponteiro sem sinal (`>>> 0`), tamanho e liberação. A prova roda com o heap acima de 2 GB.
- **G1 — Sonda de valores.** Linha no console no início e a cada troca de zona: qualidade escolhida, distâncias de câmera e de camadas, `RenderSettings` (névoa, luz ambiente), skybox, brilho, `QualitySettings`, `Time.fixedDeltaTime` e física. O oráculo é o cálculo do código original com os dados originais da mesma posição. A sonda fica numa camada própria, fora do código original.
- **H1 — Gabarito visual.** Exige decisão do RM (seção 7). Com ele, cada item visual vira um A/B medido em pixels e deixa de ser julgado a olho.

## 5. O que falta migrar (lista de hoje)

Fonte: `tests/bench/2026-11-18-descoberta/lista-unica.md`, provas de 19/11 e `docs/PENDENCIAS.md`. A auditoria refaz esta lista por script; esta tabela só é o ponto de partida.

| Grupo | Item | Estado |
|---|---|---|
| Conteúdo | zona paga, nanos e músicas (perfil completo) | rodada de 19/11 em andamento |
| Conteúdo | 57 clipes: rotação de textura e `_FatFactor` por índice | falta |
| Conteúdo | rastro da espada (shader interno 200) | trocado por aproximação |
| Conteúdo | holograma do Dexter (`RenderTexture` de destino) | patch aplicado, sem prova |
| Render | névoa | causa provada; corrige com a rodada |
| Render | distância de visão | patch de núcleos pronto (`derived/pendente/qualidade`). A E1 mostrou que ele sozinho não chega à melhor qualidade: os 200 m medidos implicam memória de vídeo < 512 MB ou memória < 2000 MB informadas pelo Unity. A linha `[sistema]` decide; decisão do RM se a memória precisar de valor estimado |
| Render | ondas da água | o subshader `WATER_SIMPLE` do `ffWater` foi comentado pelo Unity na importação (montagem manual, `ffWater.shader:115-232`); nenhum shader do build declara `WATER_*` (D1). Falta traduzir esse subshader |
| Render | brilho | sem prova |
| Render | sombra dos personagens | aproximação |
| Render | retângulo rosa e mini mapa | causa a medir |
| Render | partículas: largura, altura e quadros de UV | patch aplicado, sem prova |
| Interface | SETTINGS (`bool[]`) | corrige com a rodada (a provar) |
| Interface | MY STUFF coberto | o `GameFrame` liga os painéis na ordem dos componentes; o `executionOrder -1` vai no sentido errado. Proposta: `executionOrder 1` (`derived/pendente/grupo3/resultados.md`) |
| Interface | fontes pelo TextCore | aproximação |
| Sistemas | veículo | o teste não passou pelo caminho de equipar: loja e `/equipitem` recusam veículo no original, e o robô soltou fora do avatar. Refazer o teste (`derived/pendente/grupo3/resultados.md`) |
| Sistemas | tela preta no 2º login do tutorial | defeito do roteiro de teste: o `autologin.js` repete `Play` a cada 3 s e refaz a entrada no tutorial. Corrigir o roteiro |
| Sistemas | e-mail e corrida | falham ou sem causa |
| Sistemas | 799 itens da lista de portabilidade sem prova | falta a jornada |
| Som | música por zona, som 3D e volume | sem prova; som 3D aproximado |
| Render | névoa em 65 shaders dos bundles (3.848 objetos) | causa provada (D1); o player já tem a névoa; corrige com a rodada |
| Render | 7 shaders com programa próprio sem névoa (inclui `shadow`) | tradutor; a medir (C1, D1) |
| Configuração | `runInBackground` 0 no convertido, 1 no original | divergência sem razão (C1, `ProjectSettings.asset:89`) |
| Configuração | nível de qualidade «WebPlayer» do original (sombra 150, antisserrilhado 2) | qual nível o web player usava: a medir (C1) |
| Configuração | 27 divergências da C1 sem decisão; 26 diferenças de build do Unity 6 | `tests/bench/2026-11-19-auditoria-c1/resultados.md` |
| API | `PlayerPrefs` sem `Save` (44 usos): opções podem se perder ao fechar a aba | teste de recarga (E1, F1) |
| API | `GameObject.active` e `SetActiveRecursively` (36 usos): pai inativo desliga os filhos | a medir (E1) |
| API | `Screen.lockCursor` (87 usos): o navegador só trava o cursor depois de clique | a medir no giro de câmera (E1) |
| API | `ExternalCall` (15 usos): sair, voltar ao site e retorno de login só registram no console | decidir o comportamento da página (E1) |
| API | 3 `Thread.Sleep` sem `Compat25.Dorme`; as 3 `Dorme` são edição manual sem regra | regra no `trocas.py` (E1) |
| API | 34 membros no grupo «diferente no WebGL» (22 supostos) | `tests/bench/2026-11-19-auditoria-e1/resultados.md` |
| Plataforma | `_JS_GetRandomBytes` do Unity sem `>>> 0` | contador numa sessão acima de 2 GB (F1) |
| Plataforma | 4 `StringToCoTaskMemAnsi` sem liberar no login | vazamento pequeno (F1) |
| Fora do teto | 32 tiles de instâncias ausentes da versão; curvas repetidas em 8 clipes | decisão do RM |

## 5.1 Estado das auditorias novas (19/11)

| Auditoria | Script | Resultado |
|---|---|---|
| C1 | `tools/auditoria/c1_configuracao.py` | 357 itens; 297 iguais; 27 divergências sem decisão |
| D1 | `tools/auditoria/d1_variantes.py` | 84 shaders nos bundles; 65 sem a variante de névoa; player completo |
| E1 | `tools/auditoria/e1_api.py` | 800 membros; 34 diferentes no WebGL sem tratamento |
| F1 | `tools/auditoria/f1_plugins.py` | plugin do jogo protegido; 1 suspeita no runtime do Unity |

## 6. Ordem de execução

1. **Scripts determinísticos primeiro:** C1, D1, E1 e F1. Eles só leem arquivos, não precisam do navegador e rodam em paralelo com a rodada completa.
2. **Rodada completa** com as correções que os scripts acharem.
3. **Sonda G1 e robô:** os 170 tiles, com captura, magenta, erros do console e valores em execução.
4. **Jornada (I) e interface (J)** pelo robô, com o log do servidor como evidência.
5. **Imagem (H)** com o gabarito, se o RM aprovar a fonte.
6. **Desempenho e navegadores (K).**

Em cada passo, a divergência vira item com ID e volta para a lista da seção 5. O «pronto» só sai com as camadas A a K sem divergência sem decisão.

## 7. Decisões do RM

| # | Decisão | Opções |
|---|---|---|
| R1 | Fonte do gabarito visual (H1) | capturas do RM; vídeos da época; baixar o web player 2.5 (o submódulo `resources/ffrunner` do launcher oficial; ação externa) |
| R2 | Testes em Safari e Firefox (K) | aprovar ou adiar |
| R3 | Curvas repetidas em 8 clipes | manter a última curva ou conferir no gabarito |
| R4 | 32 tiles ausentes da versão | fora do teto ou procurar em outra versão do CDN |
