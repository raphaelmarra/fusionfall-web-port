# Plano — FusionFall no navegador, com gráficos melhorados

## Contexto

O RM quer o FusionFall 100% no navegador, com tudo o que o original tem e gráficos melhores. O servidor OpenFusion fica intacto. O projeto anterior reescreveu o cliente em Three.js e foi apagado, porque o tempo investido não melhorou o jogo. Este plano evita esse erro: **portamos o jogo original em vez de reescrever**. Cada etapa começa com um spike pequeno, com critério de corte escrito antes, e só cresce depois da prova.

## Decisões do RM (2026-11-16)

- Motor: Unity 6 com build Web. O RM ativa a licença Personal uma vez no Unity Hub. Depois disso, eu opero o Unity só por linha de comando.
- Servidores: só um OpenFusion próprio (no Mac agora, na VPS depois).
- Gabarito: primeiro tento o cliente original no Mac. Se falhar, valido por hash dos dados e pergunto ao RM.
- Arte do modo melhorado: o original realçado, com o mesmo visual cartoon.
- Duas versões ao mesmo tempo (2026-11-16): um código só, com dois perfis de build. **Original** (estável, visual de 2010 fiel, versões com tag, endereço próprio como `/original`) e **Melhorado** (camada gráfica em desenvolvimento, endereço próprio como `/beta`). Os dois usam o mesmo servidor e as mesmas contas. Correção de lógica, rede ou asset vale para os dois; só o visual difere. Alternativa descartada: duas cópias do código, porque dobraria cada correção.

## Enquadramento (regra 11, aprovado pelo RM)

- **Objetivo principal:** FusionFall beta-20100104 jogável 100% no navegador, com o cliente original portado para Unity 6 Web, gráficos melhorados e o OpenFusion oficial sem alteração.
- **Pronto quando:** os 7 critérios de sucesso passam no navegador, com prova por comando e captura de tela. O primeiro ponto de controle é o Marco 1.
- **Fora do escopo:** servidores públicos, versão Academy (beta-20111013), mudança no OpenFusion ou nos arquivos originais, conteúdo novo, publicação na VPS sem nova decisão do RM.
- **Limite da mudança:** só escrevo em `/Users/rm/Projects/fusionfall`, fora de `vendor/` e `game-assets/`. Instalação, licença e VPS pedem aprovação do RM na hora.

## Arquitetura alvo

```
Navegador (cliente Unity 6 Web)
   │  WSS /login  e  WSS /shard
Ponte WebSocket→TCP (só repassa bytes; um pacote inteiro por escrita)
   │  TCP 23000 e 23001
OpenFusion oficial, sem alteração

Assets: originais (SHA-256 do manifesto) → [a decidir no S0 e no S5: converter fora do jogo para AssetBundles do Unity 6, ou ler os originais em execução] → HTTP com cache
```

Regras de construção:

1. O código decompilado define o comportamento. As mudanças ficam em dois lugares: uma camada de compatibilidade, que expõe as APIs do Unity 2.5 sobre o Unity 6, e o transporte WebSocket.
2. Cada dado derivado registra o SHA-256 do arquivo original e o ID do objeto de origem.
3. A melhoria gráfica fica numa camada separada, com a chave "original / melhorado".
4. O servidor manda o IP do shard e troca esse IP por `127.0.0.1` quando a conexão vem da própria máquina. Por isso o cliente ignora esse IP e usa a rota `/shard` da ponte.

## Lista de portabilidade

**Regra:** a lista é gerada por script, nunca escrita à mão (regra 7 da Constituição).

- `scripts/gerar-checklist.py` lê três fontes: o código do cliente decompilado, os handlers do servidor e os bundles de assets.
- O script grava `docs/paridade/checklist.json` e um resumo em Markdown.
- Cada item tem um de quatro estados: **pendente**, **portado**, **provado no navegador** ou **fora do teto**. "Fora do teto" marca o que o servidor não trata, por exemplo os 505 − 125 tipos de pacote que o cliente cita e o OpenFusion ignora.
- O cliente, em modo de teste, registra o evento de prova de cada bloco (coluna "Prova"). Esse registro muda o item para **provado no navegador**.

As contagens abaixo são uma foto medida em 2026-11-16. Elas dimensionam o trabalho; o arquivo gerado é a fonte. As classes do cliente servem só para dimensionar e não viram item da lista.

| Bloco | O que entra | Tamanho medido | Prova no navegador |
|---|---|---|---|
| A. Rede e sessão | Login, seleção e criação de personagem, troca de chaves, entrada no shard, keepalive | Login: 10 pacotes tratados, 13 enviados. Shard: 115 tratados, 175 enviados | Pacote enviado e resposta recebida sem erro |
| B. Sistemas de jogo | Movimento, combate, mobs, nanos, missões, itens, vendedores, troca, grupo, amigos, email, chat, transporte, warps, ovos, corridas, buffs, comandos de GM | 20 subsistemas no servidor | Cada pacote tratado pelo servidor exercitado em jogo real |
| C. Sistemas só do cliente | Física e colisão (`CharacterController`), câmera, tutorial, minimapa e mapa, veículos, animação de NPC e avatar, música e som, efeitos | Cerca de 30 classes de gerenciador, 37 de efeito, 26 de som e 25 de câmera | Sistema ativado em jogo, sem exceção no console |
| D. Interface | 17 janelas `CnGui` (login, servidor, criação, seleção, chat, grupo, nano, monstro, dicas de carregamento etc.) e os menus em OnGUI | 17 janelas mais os menus | Janela aberta, usada e fechada, sem exceção |
| E. Assets | As 16 categorias da tabela granular abaixo | 202 tiles, 161 `DongResources`, 21 pacotes compartilhados; 1,9 GB descomprimidos | A prova de cada categoria, na tabela abaixo |
| F. Recursos do motor a substituir | `Socket`/`Thread` → WebSocket; `Marshal.PtrToStructure` (verificar no IL2CPP); `ParticleEmitter` → `ParticleSystem`; `MovieTexture` (nenhum vídeo nos assets: só remover a referência no código); `Terrain` 2.5 → 6; shaders D3D9 compilados → URP; efeitos de imagem (Blur, ColorCorrection, ContrastStretch, EdgeDetect) → pós-processamento URP; `WWW` → `UnityWebRequest`; `ExternalCall` → plugin JS; script UnityScript (10 KB) → C# | 10 tipos de substituição | Substituto chamado em jogo, sem exceção |
| G. Infraestrutura | Ponte WSS, servidor de assets com cache, respostas de `/assetInfo.php` e `/loginInfo.php` (o cliente original pede as duas), criação de conta | 4 peças | Peça usada no fluxo do Marco 1 |

### Lista granular dos assets (medida em 2026-11-16)

Medição: os 384 arquivos foram lidos em memória. Os 587 arquivos serializados internos abriram sem falha, e cada objeto declara o próprio tipo. Em 64 desses arquivos falta a descrição dos tipos; os nomes vieram dos outros arquivos, e o S5 confirma. O `gerar-checklist.py` repete esta contagem e passa a ser a fonte.

| # | Categoria | O que existe (medido) | Como migra | Prova |
|---|---|---|---|---|
| 1 | Objetos e cenas | 563.811 objetos; 203 cenas (202 tiles e a cena de login) | Importador nativo, com a mesma hierarquia | Contagem por cena igual à do original |
| 2 | Malhas | 51.358 malhas; 144.986 renderizadores | Importador nativo | Hash de vértices, índices, UVs e cores de vértice |
| 3 | Personagens com esqueleto | 8.007 malhas com esqueleto | Importador com ossos e bind poses | Controle positivo em bind pose; hash de pesos e bind poses |
| 4 | Animação | 8.291 clipes; 24.169 componentes de animação legada | Animação legada do Unity 6 | Clipe toca; hash das curvas |
| 5 | Texturas | 11.630 texturas (2.771 ícones, 1.810 de personagens) | Mesmos pixels; ampliação só no modo melhorado | Hash dos pixels decodificados |
| 6 | Materiais e cores | 9.090 materiais (cor, textura e parâmetros salvos) | Material URP com os mesmos valores | Valores iguais aos do original |
| 7 | Shaders | 188 shaders em 21 famílias (contagem do `gerar-checklist.py`): toon, toon com contorno, pele, "normal" com variações de mistura, partícula, brilho (glow), película (OilyFilm), holograma, água, sombra, estrela, minimapa, terreno | Um shader URP por família; as variações de mistura viram opção do material | A/B visual com o gabarito |
| 8 | Luz, cor e ambiente por cena | 203 ajustes de cena (luz ambiente, neblina com cor e densidade, skybox, halo, flare) e 203 conjuntos de lightmaps. Há só 1 luz em tempo real no jogo inteiro | No modo original, ambiente, neblina e lightmaps iguais. Sombras e luz novas só no modo melhorado | Valores conferidos por cena; A/B visual |
| 9 | Terreno | 170 terrenos (altura, mistura de texturas, grama e detalhes, lightmap do terreno); 202 colisores de terreno | Terrain do Unity 6 | Hash da altura; A/B visual |
| 10 | Partículas | 682 sistemas legados (emissor, animador e renderizador com animação de UV) | Conversão para `ParticleSystem` | Efeito toca; A/B lado a lado |
| 11 | Efeitos de tela | Glow, Grayscale, ColorCorrection, ContrastStretch, Blur e EdgeDetect, citados no código | Pós-processamento URP | A/B visual |
| 12 | Som e música | 12.716 áudios, entre eles as músicas de lobby, passado e futuro | Áudio do Unity Web | Toca no navegador, com a mesma duração |
| 13 | Física e colisão | 64.878 colisores de malha, 4.776 esferas, 1.984 corpos rígidos, 3 controladores de personagem, 202 colisores de terreno | Física do Unity 6 | O personagem anda pelos tiles sem atravessar chão nem paredes |
| 14 | Scripts nos objetos | 44.708 componentes de script de 147 classes, com campos salvos | Ligados às classes recompiladas | Campos preenchidos (S5) |
| 15 | Câmeras, fontes e textos | 26 câmeras, 24 fontes, 4 textos, 1 render texture (minimapa), 1 skybox | Importador nativo | Tela de login e minimapa iguais ao gabarito |
| 16 | Configurações do projeto | Entrada, tags e camadas, física, qualidade, tempo, player | Recriadas no projeto Unity 6 | Valores conferidos |

Na medição, nenhum asset usa projetor, lens flare, vídeo, cubemap, rastro ou linha. O código cita `MovieTexture`, mas não há vídeo nos assets.

### O que a medição mudou nas etapas

| Dado medido | Mudança |
|---|---|
| 44.708 componentes de script guardam valores nas cenas | O S0 descarta rotas por glTF como caminho principal. O S5 testa primeiro a ligação dos scripts |
| 188 shaders se reduzem a 21 famílias | O porte dos shaders sai da Fase 3 e entra nas Fases 1 e 2 como migração base: 21 shaders URP com opções de mistura |
| 1 luz em tempo real no jogo; cor e brilho vêm de lightmaps, luz ambiente e neblina | O S5 e a Fase 1 importam esses três. Na Fase 3, a sombra nova vale só para o que se move, para não haver sombra dupla |
| Média de 2.100 objetos e 660 renderizadores por tile | O S6 testa 9 tiles vizinhos, não 1. O agrupamento do desenho entra na Fase 1 |
| 682 partículas, quase todas no pacote `Effects` | A conversão entra na Fase 2, junto com combate e nanos |
| Nenhum vídeo nos assets | A substituição de `MovieTexture` sai da lista; só a referência no código é removida |

## Fase 0 — Spikes (cada spike começa com um `cenario.md` escrito antes de rodar)

| # | Pergunta | Passa quando | Se falhar |
|---|---|---|---|
| S0 | Converter os assets fora do jogo ou ler os originais em execução? O que já existe resolve parte do trabalho? | Escolha registrada pelo critério: a opção que carrega um tile com fidelidade, preserva os componentes de script com os campos e cabe na memória do navegador. Avaliados: OpenFusion-Pocket (remake em Unity 2022 que lê os originais em execução), UnityPackFF, ff-unpack, FFSpy, ffproto. Rotas por glTF (ff-unpack, FFObjectPacks) não carregam scripts e servem só de controle visual. Cliente decompilado com o FFSpy (não depende do Unity) | Se nenhum candidato serve, construir o nosso, com uma frase de motivo |
| S1 | O OpenFusion compila e roda no Mac? | Login e shard escutam; nenhum arquivo novo ou alterado em `vendor/OpenFusion` | Usar o `Dockerfile` do próprio clone |
| S2 | O cliente original roda no Mac (Wine + ffrunner) contra o S1? | Entra no mundo; 10 telas capturadas em posições fixas | Gabarito por hash dos dados; perguntar ao RM |
| S3 | Uma página no navegador faz login pela ponte? | Recebe a lista de personagens. Na mesma sessão, os bytes nas duas pontas da ponte são iguais. A chave deriva da hora do servidor, por isso não se compara entre sessões | Trocar o websockify pelo websocat ou por uma ponte mínima própria |
| S4 | O C# decompilado compila no Unity 6? | Erros contados por categoria, e cada categoria tem correção na camada de compatibilidade; corrotinas conferidas entre FFSpy e ILSpy | ADR e reavaliação com o RM |
| S5 | Um personagem, um tile e a cena inicial reconstruídos conferem com o original? | Nesta ordem: (1) os componentes de script aparecem ligados às classes recompiladas, com os campos preenchidos; (2) controle positivo (bind pose) sólido e animação tocando; (3) tile com terreno, objetos, texturas, lightmaps, luz ambiente e neblina iguais aos valores salvos; (4) as famílias de shader desse tile portadas para URP; (5) `mainData` e `sharedassets0` (43 MB, cena inicial do login) carregam; (6) hash de vértices, ossos, curvas e pixels igual ao original; (7) um dos 32 tiles sem descrição de tipos (`Map_16_12` a `Map_23_15`) abre com as descrições emprestadas dos outros tiles | Trocar o extrator ou a opção escolhida no S0 |
| S6 | O build Web com login, personagem e 9 tiles vizinhos (3 × 3) roda bem? | Roda no Chrome e no Safari; ≥ 60 FPS no M5 Pro; draw calls e memória medidos e dentro do limite do navegador. Carga esperada pela média medida: cerca de 19 mil objetos e 6 mil renderizadores | Agrupar o desenho (static batching, SRP Batcher, instancing); reduzir a vizinhança carregada |

Notas:

- **Ordem:** S0 → S1 → S2 e S3 em paralelo → S4 → S5 → S6. De S0 a S3, nada depende do Unity.
- **Lista de portabilidade:** o script `gerar-checklist.py` nasce no S0, alimentado pelo cliente decompilado e pelos handlers do servidor.
- **S1:** o CMake grava `bin/` e `version.h` dentro do código-fonte. Por isso o build roda numa cópia local (`git clone vendor/OpenFusion` para `run/openfusion`, mesmo commit), nunca dentro de `vendor/`.
- **S3:** a página de teste vira depois o robô de protocolo dos testes automáticos.
- **S4 (resultado de 2026-11-16):** passou com o `ilspycmd` e a configuração `AnonymousMethods=false`; o FFSpy não foi necessário. As corrotinas saem como máquinas de estado em C# válido, sem `yield return`. Os três assemblies do jogo compilam no Unity 6.3 com zero erros, também com o alvo WebGL. Caminho em `scripts/decompilar.sh` e `tools/compat/trocas.py`.
- **S5, extrator:** o AssetRipper só declara suporte a partir do Unity 3.5, e o jogo é 2.5. O extrator principal é o UnityPackFF ou o UnityPy, com um importador nativo no editor do Unity.
- **S5, campos dos scripts:** cenas e prefabs guardam os campos dos scripts do jogo. Antes de importar, verificar se os arquivos serializados da versão 6 trazem a descrição desses campos.
- **S5, hash:** o hash é medido na leitura de volta, dentro do editor, sem compressão nem otimização de malha. Ele é calibrado antes num controle positivo. O hash não cobre os shaders reescritos nem o terreno; esses dois precisam de prova visual.
- **Resultado do S0 (2026-11-16):** o leitor v6 do OpenFusion-Pocket (MIT) é reaproveitável nas duas opções. A escolha entre converter e ler em execução fica aberta até o S5. Critério que decide: qual opção faz as chamadas `AssetBundle` e `LoadLevel` do código original devolverem objetos com os scripts ligados. Detalhes em `tests/bench/2026-11-16-s0-existente-e-decompilacao/resultados.md`.
- **Depois da Fase 0:** a arquitetura vira a ADR-0001, e o RM aprova.

## Fase 1 — Primeiro marco (o caminho mais curto até jogar)

**Marco 1:** no navegador, crio conta, crio personagem, passo pelo tutorial, entro no mundo e ando por vários tiles, com o OpenFusion intacto.

Passos:

1. Trocar `Socket` e `Thread` do código original por transporte WebSocket no laço principal.
2. Fazer a camada de compatibilidade só para o que o marco usa.
3. Carregar e descarregar tiles e recursos conforme a distância, pelo caminho escolhido no S0. O mundo tem 1,9 GB e não cabe na memória de uma vez.
4. Portar as famílias de shader que os tiles do Marco 1 usam. Os shaders fazem parte da migração base, porque o modo original também precisa deles.
5. Importar os lightmaps, a luz ambiente e a neblina de cada cena. Sem eles, o tile aparece com cor e brilho errados.
6. Agrupar o desenho desde o início. Cada tile tem em média 2.100 objetos e 660 renderizadores.
7. Rodar o importador inteiro por script, sem passo manual: são 587 arquivos serializados.

## Fase 2 — Paridade total

- Portar os sistemas na ordem da jornada do jogador: tutorial → movimento e mundo → combate e mobs → missões → nanos → itens e vendedores → chat, amigos, grupo, email e troca → transporte (Skyway, sliders, warps) → corridas → ovos e buffs → música e som.
- As 682 partículas legadas estão quase todas no pacote `Effects`. A conversão delas entra junto com combate e nanos, onde os efeitos aparecem.
- As famílias de shader que faltam entram conforme as cenas que as usam.
- A lista de portabilidade mede o progresso.
- Teto do escopo: o que o OpenFusion trata. Uma função que o servidor não implementa fica fora.

## Fase 3 — Melhoria gráfica: o original realçado

| Melhoria | Como |
|---|---|
| Resolução nativa, tela larga, HiDPI | Interface OnGUI escalada por matriz |
| Luz e sombra | O jogo não tem luz em tempo real nos tiles. Entra uma luz direcional nova por zona. A sombra em tempo real vale só para o que se move (personagens, mobs, veículos), porque os lightmaps já trazem a sombra do cenário pintada; assim não há sombra dupla. Depois: oclusão de ambiente, bloom, correção de cor, antialiasing |
| Estilo preservado | As 21 famílias de shader, já portadas nas Fases 1 e 2, ganham aqui as melhorias, sem mudar o visual cartoon |
| Texturas | Ampliação por IA local (derivada), mipmaps, filtro anisotrópico, compressão para web |
| Distância de visão | LOD e carregamento de tiles mais distantes |
| Efeitos | Partículas reconstruídas, céu e água novos |
| Fluidez | 60 FPS ou mais, sem travar quadros |

- Base: WebGL2. O WebGPU só entra com o WebGL2 estável e se a medição mostrar ganho.
- Fora do que é viável: ray tracing, personagens remodelados, animações novas, troca do estilo cartoon.
- Cada melhoria passa por um teste A/B nas mesmas 10 posições fixas, com julgamento cego do RM.

## Fase 4 — VPS (decisão posterior do RM)

A ponte, o OpenFusion e os arquivos estáticos vão para a VPS, com WSS e TLS. O RM decide se o acesso é privado ou público.

Aviso: o conteúdo é propriedade da Cartoon Network. Em 2020, um remake de fãs (FusionFall Legacy) parou após um pedido de remoção da Cartoon Network. Acesso público aumenta esse risco.

## Critérios de sucesso (todos verificáveis no navegador)

1. **Paridade:** na lista de portabilidade, todo item fora do estado "fora do teto" está como "provado no navegador". A jornada completa da Fase 2 roda do início ao fim.
2. **Servidor preservado:** `vendor/OpenFusion` fica no commit oficial, sem arquivo novo ou alterado. Se o S2 passar, o cliente original e o cliente web jogam no mesmo servidor ao mesmo tempo.
3. **Originais intactos:** o SHA-256 dos 384 arquivos confere com o manifesto antes e depois de cada fase (`scripts/baixar-assets.py`).
4. **Fidelidade (modo original):** os dados reconstruídos conferem por hash com os originais. As telas, os shaders e o terreno conferem com o gabarito visual. Se o S2 falhar, o RM fornece o gabarito visual, como ofereceu.
5. **Desempenho:** no M5 Pro, o modo melhorado roda a ≥ 60 FPS em 1080p. A primeira carga leva ≤ 30 s, e as seguintes ≤ 10 s. Nenhuma trava passa de 100 ms ao cruzar tiles.
6. **Gráficos:** no A/B cego, o RM prefere o modo melhorado em ≥ 8 das 10 posições.
7. **Navegadores:** o jogo roda no Chrome, no Safari e no Firefox atuais.

## Instalações (aprovação do RM no início da execução)

- Unity Hub e Unity 6 (a versão LTS mais recente) com o módulo Web. A licença Personal só ativa com o login do RM no Hub.
- FFSpy ou `ilspycmd`, UnityPackFF ou UnityPy (no Python do `uv`: o Python assinado do sistema recusa extensões nativas, lição do projeto anterior).
- websockify e Wine (para o S2).

## Registro e verificação

- Cada spike grava `tests/bench/2026-11-XX-<spike>/` com o `cenario.md` antes e o `resultados.md` depois, com a saída do comando.
- Arquitetura aprovada vira ADR. Spike reprovado vira postmortem. No fim de cada sessão, atualizo `memory_bank/activeContext.md` e `progress.md`.
- Pendência do hub: o hook `pre-write-enquadramento.sh` bloqueou a escrita do plano mesmo com o enquadramento declarado no texto. No registro da sessão, os blocos de texto com os quatro campos não apareceram até o fim do turno. A causa não está provada. Este sintoma vai para `docs/PENDENCIAS.md`.
- Prova do Marco 1: o fluxo completo no browser pane, com captura de tela, contra o OpenFusion local.
- Prova da paridade: o resumo gerado da lista de portabilidade.
- Commits em Conventional Commits.
