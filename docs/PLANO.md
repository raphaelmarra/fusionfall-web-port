# Plano — FusionFall no navegador, com gráficos melhorados

Revisão de 2026-11-17, a pedido do RM ("estamos perdidos"). A versão anterior está no git (commit `39bef73`), com a lista granular dos assets e os spikes da Fase 0.

## Por que esta revisão

Em 2026-11-16, três frentes andaram juntas: tela de login, entrada no mundo e prévia de melhoria. Nenhuma fechou. Esta revisão separa o trabalho em três partes, nesta ordem de prioridade:

1. **Migração:** o jogo original inteiro no navegador, com o visual fiel.
2. **Catálogo de melhorias:** tudo o que eu consigo fazer sozinho, com o efeito e o custo de cada item.
3. **Plano de melhoramento:** a ordem das melhorias, com prova de cada uma.

**Regra de foco:** a Parte 3 começa quando o Marco B da migração passar (mundo jogável). Antes disso, uma melhoria entra só se o RM pedir.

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

## Estado real (medido em 2026-11-17)

| Peça | Estado | Prova |
|---|---|---|
| Rede: transporte WebSocket, cifra, login e shard | Pronto | Login → criação de personagem → shard → `PC_ENTER_SUCC` pelo navegador |
| Motor de conversão por caminho original | Pronto para 4 dos 7 grupos do manifesto | 22.234 caminhos, 0 sem asset, 185 bundles (520 MB). Amostragem: modelos 30/30, texturas 30/30, áudio 30/30, tabelas 14/14 |
| Tiles como bundles de cena | 38 de 170 gerados | Grupos Tutorial e FreeZone. Ainda não carregados no navegador |
| Cena inicial e tela de login | Pronto | Tela de login original completa no navegador |
| Entrada no mundo pelo jogo original | Falta | Login automático pronto, ainda não executado |
| Grupos PaidZone (7 arquivos) e PaidZoneComplete (264) | Falta | Mesmo motor |
| Shaders | 2 de 188 portados | Os outros usam aproximações do Unity. Por isso a água sai branca e o terreno tem manchas |
| Partículas legadas | 0 de 682 | Sem conversão |
| Sistemas de jogo provados no navegador | 15 de 791 itens | `docs/paridade/RESUMO.md` |

## Parte 1 — Migração

**Migrado** significa isto: todo sistema que o OpenFusion trata funciona no navegador, com o visual do original, nos navegadores atuais.

Cada passo tem um estudo escrito antes, um `cenario.md` com os critérios e um `resultados.md` com a saída dos comandos.

| # | Passo | Pronto quando |
|---|---|---|
| M1 | **Mundo:** login automático, entrada no tile 12_03 e caminhada | O avatar aparece no 12_03. O cliente envia `LOADING_COMPLETE` e recebe a resposta. O teclado move o avatar, e o servidor registra a posição nova. O `DongLoader` carrega e descarrega tiles |
| M2 | **Zona paga:** motor nos grupos PaidZone e PaidZoneComplete | Os 7 + 264 arquivos convertidos, com 0 sem asset. Os 132 tiles da zona paga como cena. Um tile da zona paga carregado no navegador |
| M3 | **Shaders:** as 18 famílias (188 shaders) portadas | Cada família tem um shader que reproduz a conta do programa original (ARB ou D3D9 guardado no asset), como já foi feito com o brilho e o cinza. Terreno com lightmap e sem manchas. Água, toon com contorno, pele, OilyFilm, holograma, minimapa e partículas |
| M4 | **Partículas:** 682 sistemas legados viram `ParticleSystem` | O conversor mapeia o emissor, o animador e o renderizador. A amostragem confere quantidade, cor, tamanho e textura. O efeito toca no navegador |
| M5 | **Compatibilidade:** as aproximações registradas | O `PedidoDeAsset` carrega de forma assíncrona de verdade. A atenuação de áudio, o `GUIClip`, o `GetSubMesh` e os 30 usos de `GameObject.active` estão conferidos. O `UnloadDong` descarrega a cena. O nome `Terrain_XX_YY` liga os vizinhos |
| M6 | **Jornada completa:** tutorial, criação de personagem, combate, nanos, missões, itens, vendedores, chat, amigos, grupo, email, troca, transporte, corridas, ovos e música | Cada item da lista de portabilidade passa a "provado no navegador", com evento registrado e captura |
| M7 | **Motor e build:** conversão incremental e validação contínua | Uma rodada que só muda um bundle leva poucos minutos (hoje, uns 25). O validador por amostragem cobre todas as classes, materiais inclusive. O tempo por fase fica registrado |
| M8 | **Desempenho e navegadores** | 60 FPS ou mais no Mac do RM. Primeira carga em até 30 s. Nenhuma trava acima de 100 ms ao cruzar tiles. Chrome, Safari e Firefox |

**Marcos:**

- **Marco A:** M1 passa. Mundo com o avatar andando.
- **Marco B:** M1, M2 e M3 passam. O mundo inteiro, com o visual fiel.
- **Marco C:** M1 a M8 passam. Migração completa.

**Gabarito visual (pendência do RM):** a fidelidade dos shaders (M3) precisa de imagens do jogo original para comparar. O hash não cobre shaders. Há três opções: o cliente original no Mac pelo Wine, imagens fornecidas pelo RM ou a conta do programa original como única referência.

## Parte 2 — Catálogo de melhorias que eu consigo fazer

A imagem do FusionFall é limitada pelos próprios assets: modelos de poucos polígonos, texturas de 256 a 512 pixels e shaders de cor chapada. Luz e pós-processamento por cima disso mudam o clima, mas não o detalhe. A prévia de 2026-11-16 mostrou isso: o que mais apareceu foi o clareamento. Este catálogo dá mais peso ao que muda o detalhe.

| # | Melhoria | O que muda na tela | Como (por código) | Custo |
|---|---|---|---|---|
| 1 | Resolução nativa e Retina | Imagem nítida em tela grande | Renderizar na resolução do monitor, e não em 1024×768 | Baixo |
| 2 | Antisserrilhamento | Bordas sem serrilhado | MSAA ou FXAA | Baixo |
| 3 | Filtro anisotrópico e mipmaps | Chão nítido à distância | Configuração das texturas | Baixo |
| 4 | Interface em alta resolução | Janelas e textos nítidos em tela grande | Matriz de escala no OnGUI e fontes recriadas em tamanho maior | Médio |
| 5 | Luz por pixel nos shaders | Volume nas superfícies | As 18 famílias portadas (M3) ganham uma versão Melhorada com luz por pixel e borda de luz (rim light), no estilo toon | Médio |
| 6 | Relevo gerado das texturas | Pedra, madeira e tecido com relevo | Mapas de normal gerados por código a partir de cada textura | Médio |
| 7 | Texturas ampliadas por IA (2× a 4×) | Detalhe real no chão, na pedra e na roupa | Ampliador local, como o Real-ESRGAN. **Precisa de instalação aprovada pelo RM** | Médio |
| 8 | Sol por zona com sombra em tempo real | Personagens e NPCs com sombra no chão | Uma luz direcional por zona, com sombra só no que se move. O cenário já traz a sombra pintada no lightmap | Médio |
| 9 | Oclusão de ambiente (SSAO) | Cantos e encontros com sombra suave e mais profundidade | Pós-processamento | Médio |
| 10 | Água nova | Reflexo, ondas e espuma no lugar da água chapada | Shader de água próprio | Médio |
| 11 | Céu e atmosfera por zona | Céu com gradiente e nuvens, neblina de altura | Céu procedural com a cor de cada zona | Baixo |
| 12 | Cor por zona preservada | Mais contraste sem perder a paleta | Tabela de cor (LUT) por zona e brilho só nos pontos de luz | Baixo |
| 13 | Distância de visão | Mais mundo visível | 5×5 tiles carregados e versões simplificadas dos tiles distantes | Alto |
| 14 | Grama e vegetação com vento | Cenário vivo | Detalhes do terreno com animação de vento | Médio |
| 15 | Partículas refeitas | Efeitos suaves, com mais quadros | A conversão do M4, com partículas suaves e rastros | Médio |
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

**Decisão técnica antes da rodada R2 (ADR-0002):** a escolha do pipeline gráfico. A opção A é o pipeline atual, que já roda tudo. A opção B é o URP, com efeitos prontos e melhor desempenho, mas com os 188 shaders escritos de novo nele. Os shaders do M3 precisam ser portados de qualquer jeito, então a decisão sai de um spike que porta uma família nos dois pipelines e mede FPS e esforço.

| Rodada | Itens do catálogo | Por que nesta ordem |
|---|---|---|
| R1 | 1, 2, 3, 18 | Ganho imediato e barato, em todo o jogo |
| R2 | 5, 6 | Maior ganho de detalhe sem instalar nada. Aproveita os shaders do M3 |
| R3 | 8, 9 | Profundidade e personagens presos ao chão |
| R4 | 10, 11, 12 | Água e céu, os pontos mais fracos do original |
| R5 | 7 | Depende da instalação aprovada pelo RM |
| R6 | 4 | Interface nítida, depois do 3D |
| R7 | 15, 16 | Efeitos e animação, depois das partículas convertidas (M4) |
| R8 | 13, 14, 17 | Distância e densidade, com o orçamento de FPS medido nas rodadas anteriores |

## Decisões que só o RM toma

1. **Ordem:** fechar a migração até o Marco B antes das melhorias (recomendado), ou intercalar.
2. **Gabarito visual** para os shaders (M3): Wine, imagens do RM ou só a conta do programa original.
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
