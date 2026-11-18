# Plano — FusionFall no navegador, com gráficos melhorados

Revisão de 2026-11-17, a pedido do RM ("estamos perdidos"); Parte 1 refeita no mesmo dia a partir do inventário completo. A versão anterior está no git (commit `39bef73`), com a lista granular dos assets e os spikes da Fase 0.

## Por que esta revisão

Em 2026-11-16, três frentes andaram juntas: tela de login, entrada no mundo e prévia de melhoria. Nenhuma fechou. Esta revisão separa o trabalho em três partes, nesta ordem de prioridade:

1. **Migração:** o jogo original inteiro no navegador, com o visual fiel.
2. **Catálogo de melhorias:** tudo o que eu consigo fazer sozinho, com o efeito e o custo de cada item.
3. **Plano de melhoramento:** a ordem das melhorias, com prova de cada uma.

**Regra de foco:** a Parte 3 começa quando o Marco B da migração passar (mundo inteiro jogável). Antes disso, uma melhoria entra só se o RM pedir.

## Decisões do RM que continuam valendo

- Unity 6 com build Web. O cliente original é portado, não reescrito.
- Só o OpenFusion próprio, sem alteração (no Mac agora, na VPS depois).
- Arte do modo melhorado: o original realçado, com o mesmo visual cartoon.
- Um código e dois perfis de build: **Original** (fiel ao visual de 2010) e **Melhorado** (camada gráfica). Os dois perfis usam o mesmo servidor e as mesmas contas.
- Conversão dos assets no editor (ADR-0001).
- Processo determinístico: código que converte, executa e valida por amostragem (pedido de 2026-11-16).
- Cada tarefa começa com um estudo escrito, só de leitura, antes da execução (pedido de 2026-11-16).

## Arquitetura

```
Navegador (cliente original portado para Unity 6 Web)
   │  WebSocket: porta TCP + 100 (23200 login, 23201 shard)
Ponte websockify (só repassa bytes)
   │  TCP 23100 e 23101
OpenFusion oficial, sem alteração

Arquivos originais (SHA-256 do manifesto)
   → motor de conversão no editor (ConversorDeBundles)
   → um bundle Unity 6 por arquivo original, com o caminho original como nome de carga
   → HTTP com cache
```

O código decompilado define o comportamento. As mudanças ficam em três lugares:

- a camada de compatibilidade (`Compat25`), com a API do Unity 2.5 sobre o Unity 6;
- as trocas conferidas por contagem (`tools/compat/trocas.py`);
- o transporte WebSocket.

## Estado real (inventário de 2026-11-17)

Seis inventários feitos por subagentes, só com leitura e medição, estão em `tests/bench/2026-11-17-inventario/`. Os itens têm IDs por área: A (assets), C (código e motor), B (build, página e pipeline), J (jornada e rede), I (interface) e P (personagens e tutorial). Cada item traz a evidência e o estado: MEDIDO, HIPÓTESE ou NÃO MEDIDO.

### O que já está migrado e provado

| Peça | Prova |
|---|---|
| Servidor OpenFusion oficial local e ponte WebSocket | S1, S3 |
| Código do cliente compila no Unity 6.3 (editor e WebGL) | S4 |
| Rede: cifra (20.000 pacotes), leitura de 566 de 566 structs, login automático, shard, `PC_ENTER_SUCC`, `LOADING_COMPLETE`, `PC_MOVE` e `PC_STOP` | M1 |
| Tela de login original desenha no navegador | f1-4a-login |
| Avatar vestido e andando no tile 12_03 | M1 |
| Configurações de tempo, física, tags e camadas iguais ao original | RISCOS, build.md |
| Bundles por caminho (42 de 181): 21.613 assets, 0 sem asset; texturas, áudio e scripts sem perda | assets.md |
| Shaders: 168 de 188 traduzidos e compilando | spike-shaders |
| Partículas: 682 de 682 emissores convertidos (prova no navegador pendente) | escala-particulas-2.log |

### Os defeitos que o RM vê hoje, com a causa

| Sintoma | Causa | Estado | Itens |
|---|---|---|---|
| Área rosa no chão | Causa NÃO PROVADA. A captura do M1 (10:55) já mostrava o rosa antes da conversão parcial (11:41), e o 12_03 tem 0 materiais nulos. Suspeitos: terreno de 17 camadas e shaders pedidos por nome fora do build | HIPÓTESE | A01b, C04 (diagnóstico no U03) |
| Tiles vizinhos sem geometria | Uma conversão parcial (só o 12_03) apagou dois contêineres compartilhados; 169 tiles ficaram com 44.989 materiais e 44.651 malhas nulos | MEDIDO | A01 |
| Câmera errada | O conversor descarta o `Skybox` da câmera, e o script da câmera falha a cada quadro (MEDIDO). Esse trecho aplica neblina e céu, mas não move a câmera: a queixa visual segue sem causa; suspeito, o corte da página | HIPÓTESE (aparência) | C01, C01b, B01 |
| Imagem deslocada e com zoom | A página fixa 1024×768 e centraliza fora da janela; o original usa 1020×638 | MEDIDO | B01, B02, B03 |
| Botões e janelas sem a arte | O conversor lê o campo errado dos estilos; 293 texturas de fundo não convertidas | MEDIDO | C07, I (todas) |
| Texto com fonte genérica e milhares de avisos | Fontes de 2010 são só imagem; o Unity 6 pede o arquivo da fonte | MEDIDO (origem) | C05, C06 |
| Travada de cerca de 36 s ao entrar | Carga de bundle síncrona no `PedidoDeAsset` | HIPÓTESE (causa) | C09, B27 |

### O que falta migrar (números medidos)

- **Conteúdo:** 80 de 351 arquivos do manifesto servidos (23%). Zona paga: 0 de 271 (132 tiles, Nano, PastMusic, World_shared_part1–5). Cenas de tile: 38 de 170 (J04, A26, A27).
- **Tiles:** 169 de 170 prefabs são anteriores às correções de 17/11 (B31). Nenhum dos 35.879 scripts de jogo dos tiles está ligado: percursos, jumppads, ziplines, corridas, efeitos, billboards, cores da zona, altura de NPC (A05–A12). O conversor dos tiles não grava malha de colisor, malha de pele nem clipe (A02).
- **Animação:** 2.556 eventos (`end`, `sound`, `particle`) e as curvas de material de 277 clipes se perdem; sem o `end`, ataques e cinemáticas do tutorial não encadeiam (P01, P02).
- **Terreno:** sem lightmap (170 de 170) e sem grama (89 terrenos) (A13, A14).
- **Interface:** 498 estilos e 293 texturas das 26 skins; fontes (I01–I26, C05–C07).
- **Compatibilidade:** shaders pedidos por nome fora do build (C03, C04, C15); carga assíncrona (C09); descarga de tile e bundle (C17, B25); 30 itens menores (C10–C36).
- **Página e build:** escala, build de produção, compressão, servidor HTTP, perfis Original e Melhorado, 6 configurações diferentes do original (B01–B21).
- **Jornada:** dos 22 sistemas, só login automático e movimento estão provados pelas telas; criação e tutorial só pelo arnês. 299 pacotes no teto ainda sem prova (J01–J22).

### Correções no conhecimento anterior

- O tutorial roda para todo personagem novo; `docs/MAPA-DO-CLIENTE.md:102` estava errado (J, P15).
- "Textura não resolvida 3313" não é dado perdido: são slots nulos no original e uma contagem em dobro (A22).
- `tools/varredura/inventario_dados.py` marca partículas e MeshCollider como "sem conversor" (dado velho); `scripts/gerar-checklist.py` corta o "s" dos nomes de pacote; a lista de portabilidade não marca o que o M1 provou e não lista 19 janelas desenhadas por outros scripts.

## Plano consolidado e simplificado (2026-11-18)

**O que o estudo concluiu (`tests/bench/2026-11-18-estudo-rea/`):** não existe porte público do FusionFall, nem emulador do Unity Web Player, nem fluxo pronto de porte por engenharia reversa. Nenhuma ferramenta externa substitui o nosso motor (o AssetRipper exige Unity 3.5 ou mais novo e o uTinyRipper está parado). Nenhuma skill do catálogo serve. **Decisão: manter o caminho atual.** O que simplifica o trabalho é cortar o que já está provado e atacar os defeitos por medição.

**Descartado por medição:**
- Fog dos shaders: os 29 shaders com HLSL têm `multi_compile_fog` e `UNITY_APPLY_FOG`; os 144 de função fixa recebem a neblina do Unity 6.
- Distância de visão: o código do jogo já define 300 (câmera), 175 (objetos), 130 (pequenos) e 80 (detalhe) por `cnOption`; a `MainCamera` convertida tem `clear 1`, perto 0,15 e longe 300 como no original.
- Lightmap de cenário: as 203 cenas originais não têm lightmap nos materiais. Só o terreno tem, e já usa o shader original com `_LightMap`.

**Causas medidas de luz e brilho, em correção:**
1. Luz ambiente: original chapada em 0,2; a nossa cena usava céu padrão (B21).
2. Qualidade gráfica: original no nível "Good" (textura total, sombra dura a 100, 2 luzes por pixel); o nosso, no nível 5 de outro conjunto (B20). Patch `QualidadeOriginal.cs`.
3. Cor de vértice perdida em 92 de 795 malhas (corrigida na rodada atual).
4. Textura: recompressão em DXT (corrigida: bytes originais; 11.262 de 11.262 iguais no hash).

**Ordem granular (cada passo só avança com a prova anterior verde):**
1. Rodada 3 passa nos portões P1, P1b e amostra (8 materiais da rodada 2 corrigidos).
2. Aplicar `QualidadeOriginal.cs`; build; robô confere 0 erro no console.
3. Portão visual P4: comparar a captura do jogo com o original no mesmo ponto de câmera, por região (céu, chão, distância), com diff tolerante.
4. Grama do terreno, shader do rastro da espada, texto nas falas (fontes), partículas na tela.
5. Zona paga, nanos e músicas (perfil `completo`).
6. Provas de jogo pelo robô com `--acoes`: login digitado, tutorial, combate, nano, missão, itens, chat, transporte.
7. Carga assíncrona, memória, Safari e Firefox, senha de teste fora da pasta pública.

**Decisão do RM que destrava o passo 3:** o gabarito visual. Opções: (a) o RM manda capturas do original em pontos conhecidos; (b) o RM aprova instalar o Wine para rodar o cliente original neste Mac; (c) o RM julga A/B lado a lado. Sem uma delas, o passo 3 só mede números (cor ambiente, distância), não a imagem.

## Parte 1 — Migração

**Migrado** significa isto: todo sistema que o OpenFusion trata funciona no navegador, com o visual do original, nos navegadores atuais.

A execução segue o contrato `docs/CONTRATO.md`: pacotes, tipo de cada um (determinístico ou heurístico), trilhas, ordem obrigatória, portões, marcos e decisões do RM. O script `tools/contrato/confere.py` prova que cada item do inventário está em um pacote.

## Parte 2 — Catálogo de melhorias que eu consigo fazer

A imagem do FusionFall é limitada pelos próprios assets: modelos de poucos polígonos, texturas de 256 a 512 pixels e shaders de cor chapada. Luz e pós-processamento por cima disso mudam o clima, mas não o detalhe. A prévia de 2026-11-16 mostrou isso: o que mais apareceu foi o clareamento. Este catálogo dá mais peso ao que muda o detalhe.

| # | Melhoria | O que muda na tela | Como (por código) | Custo |
|---|---|---|---|---|
| 1 | Resolução nativa e Retina | Imagem nítida em tela grande | Renderizar na resolução do monitor, e não em 1024×768 | Baixo |
| 2 | Antisserrilhamento | Bordas sem serrilhado | MSAA ou FXAA | Baixo |
| 3 | Filtro anisotrópico e mipmaps | Chão nítido à distância | Configuração das texturas | Baixo |
| 4 | Interface em alta resolução | Janelas e textos nítidos em tela grande | Matriz de escala no OnGUI e fontes recriadas em tamanho maior | Médio |
| 5 | Luz por pixel nos shaders | Volume nas superfícies | Os shaders traduzidos na migração ganham uma versão Melhorada com luz por pixel e borda de luz (rim light), no estilo toon | Médio |
| 6 | Relevo gerado das texturas | Pedra, madeira e tecido com relevo | Mapas de normal gerados por código a partir de cada textura | Médio |
| 7 | Texturas ampliadas por IA (2× a 4×) | Detalhe real no chão, na pedra e na roupa | Ampliador local, como o Real-ESRGAN. **Precisa de instalação aprovada pelo RM** | Médio |
| 8 | Sol por zona com sombra em tempo real | Personagens e NPCs com sombra no chão | Uma luz direcional por zona, com sombra só no que se move. O cenário já traz a sombra pintada no lightmap | Médio |
| 9 | Oclusão de ambiente (SSAO) | Cantos e encontros com sombra suave e mais profundidade | Pós-processamento | Médio |
| 10 | Água nova | Reflexo, ondas e espuma no lugar da água chapada | Shader de água próprio | Médio |
| 11 | Céu e atmosfera por zona | Céu com gradiente e nuvens, neblina de altura | Céu procedural com a cor de cada zona | Baixo |
| 12 | Cor por zona preservada | Mais contraste sem perder a paleta | Tabela de cor (LUT) por zona e brilho só nos pontos de luz | Baixo |
| 13 | Distância de visão | Mais mundo visível | 5×5 tiles carregados e versões simplificadas dos tiles distantes | Alto |
| 14 | Grama e vegetação com vento | Cenário vivo | Detalhes do terreno com animação de vento | Médio |
| 15 | Partículas refeitas | Efeitos suaves, com mais quadros | A conversão de partículas da migração, com partículas suaves e rastros | Médio |
| 16 | Animação suave | Transições sem salto e pés no chão | Mistura de clipes mais longa e IK nos pés | Médio |
| 17 | Fluidez | 60 FPS ou mais estáveis | Instancing, batching, oclusão por tile e carga assíncrona real | Médio |
| 18 | Tela cheia e janela livre | Jogo em qualquer tamanho de janela | Página e layout | Baixo |

**Fora do meu alcance:** modelos ou personagens novos, animações novas, conteúdo novo, ray tracing e troca do estilo cartoon. Esses itens pedem arte feita por pessoas.

## Parte 3 — Plano de melhoramento

**Regras da prova:**

1. Uma melhoria por rodada, num tile de amostra, com o personagem no quadro.
2. **A/B honesto:** a mesma exposição e a mesma cor de zona nos dois lados. Assim aparece só a melhoria, e não um clareamento (lição da prévia de 2026-11-16).
3. As mesmas 5 posições fixas de câmera em toda rodada. O RM julga sem saber qual lado é qual.
4. A rodada passa quando o RM prefere o lado melhorado e o FPS fica dentro do limite. Só então a melhoria é aplicada pelo motor em todos os tiles.

**Decisão técnica antes da rodada R2 (ADR-0002):** a escolha do pipeline gráfico. A opção A é o pipeline atual, que já roda tudo. A opção B é o URP, com efeitos prontos e melhor desempenho, mas com os 188 shaders escritos de novo nele. Os shaders traduzidos na migração precisam ser portados de qualquer jeito, então a decisão sai de um spike que porta uma família nos dois pipelines e mede FPS e esforço.

| Rodada | Itens do catálogo | Por que nesta ordem |
|---|---|---|
| R1 | 1, 2, 3, 18 | Ganho imediato e barato, em todo o jogo |
| R2 | 5, 6 | Maior ganho de detalhe sem instalar nada. Aproveita os shaders traduzidos na migração |
| R3 | 8, 9 | Profundidade e personagens presos ao chão |
| R4 | 10, 11, 12 | Água e céu, os pontos mais fracos do original |
| R5 | 7 | Depende da instalação aprovada pelo RM |
| R6 | 4 | Interface nítida, depois do 3D |
| R7 | 15, 16 | Efeitos e animação, depois das partículas provadas no navegador (F3) |
| R8 | 13, 14, 17 | Distância e densidade, com o orçamento de FPS medido nas rodadas anteriores |

## Decisões que só o RM toma

1. **Ordem:** fechar a migração até o Marco B antes das melhorias (recomendado), ou intercalar.
2. **Gabarito visual** para os shaders: Wine, imagens do RM ou só a conta do programa original.
3. **Instalação** do ampliador de texturas por IA (R5).
4. Pendências antigas: o servidor antigo nas portas 23000 e 23001, e a captura do S3 no histórico (`docs/PENDENCIAS.md`).
5. **VPS e acesso público** (decisão posterior). Aviso: o conteúdo é propriedade da Cartoon Network. Em 2020, um remake de fãs parou após um pedido de remoção, e o acesso público aumenta esse risco.

## Critérios de sucesso (verificáveis no navegador)

1. **Paridade:** todo item dentro do teto da lista de portabilidade está "provado no navegador".
2. **Servidor preservado:** `vendor/OpenFusion` fica no commit oficial, sem alteração.
3. **Originais intactos:** o SHA-256 dos 384 arquivos confere com o manifesto antes e depois de cada fase.
4. **Fidelidade (perfil Original):** a amostragem confere os dados com os originais, e os shaders conferem com o gabarito visual escolhido pelo RM.
5. **Desempenho:** 60 FPS ou mais em 1080p no Mac do RM, no perfil Melhorado. Primeira carga em até 30 s, e as seguintes em até 10 s.
6. **Gráficos:** no A/B cego, o RM prefere o perfil Melhorado em 8 ou mais das 10 posições.
7. **Navegadores:** Chrome, Safari e Firefox atuais.

## Registro

- **Testes:** cada passo grava `tests/bench/<data>-<passo>/`, com `estudo.md` e `cenario.md` antes da execução e `resultados.md` depois.
- **Decisões e falhas:** decisão técnica vira ADR, e falha relevante vira postmortem.
- **Fim de sessão:** atualizo `memory_bank/activeContext.md` e `progress.md`.
- **Commits:** sempre em Conventional Commits.
