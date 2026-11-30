# Active Context

> ONDE ESTAMOS AGORA. O agente lê este arquivo no início de TODA sessão e o atualiza no fim.
> Manter curto (máx. ~30 linhas) — detalhes vão para progress.md, ADRs e postmortems.

**Última atualização:** 2026-11-19
**Versão atual:** nenhuma (Fase 0 concluída; Fase 1 em estudo antes do passo 4)

## Foco atual

Plano aprovado pelo RM em 2026-11-16: `docs/PLANO.md`. Portar o cliente original (C# do `main.unity3d`) para Unity 6 Web, com ponte WebSocket→TCP na frente do OpenFusion intacto. Em execução: Fase 0 (spikes S0 a S6).

## Decisões do RM

- Unity 6 aceito; o RM ativa a licença Personal no Unity Hub.
- Só OpenFusion próprio (Mac agora, VPS depois).
- Gabarito: tentar o cliente original no Mac; se falhar, hash dos dados e gabarito visual do RM.
- Arte do modo melhorado: o original realçado.
- Duas versões: um código, dois perfis de build (Original estável e Melhorado em desenvolvimento), dois endereços, mesmo servidor.

## Últimos registros

- Último ADR: ADR-0001 aceita (converter assets no editor)
- Último postmortem: nenhum
- Última release: nenhuma

## Estado da Fase 0 (2026-11-16)

- S1 passou: OpenFusion em `run/openfusion`, portas 23100/23101 (as 23000/23001 estão com um servidor antigo).
- S0 passou em parte: leitor v6 do OpenFusion-Pocket reaproveitável; escolha entre converter e ler em execução aberta até o S5; cliente decompilado em `derived/beta-20100104/src-u6/` (referência do Unity 6: 1.034 tipos desconhecidos).
- S3 passou: login pelo navegador via websockify (`robo/`).
- S2 adiado (Wine só se for realmente necessário).
- Lista de portabilidade: `python3 -I scripts/gerar-checklist.py` → `docs/paridade/` (981 itens, 791 no teto).
- Unity 6.3 LTS (`6000.3.28f1`) com módulo Web instalado; telemetria do CLI desligada.

- S4 etapa A passou: `dotnet build tools/s4/Tudo.csproj` → 1.101 erros, todos em grupos com correção (438 atalhos `UnityUpgradable`, 362 cascatas, 188 artefatos do decompilador, 33 carga assíncrona, 80 APIs removidas). Fonte: `derived/beta-20100104/src-cs9b/`.

- Licença Unity Personal ativa e termos aceitos (2026-11-16).
- S4 passou: os três assemblies do cliente (C#, first pass e UnityScript) compilam no Unity 6.3 com 0 erros, nos alvos editor e WebGL. Caminho: `scripts/decompilar.sh` → cópia para `client/` → `tools/compat/trocas.py` → editor com `-accept-apiupdate`. Camada em `client/Assets/Plugins/FusionFall/Compat25.cs`.

- S5 fechado: critérios 1, 2, 3, 6 e 7 passaram; 4 com ressalvas (shader de terreno); 5 com a estrutura aberta, mas 32 tiles dependem de 36 bundles ausentes da versão (pendência do RM).
- Leitor v6 do OpenFusion-Pocket (MIT) em `client/Assets/Plugins/Leitor25/`; índice de bundles por `scripts/indexar-bundles.py`.

- Fase 1 em andamento: cifra sem vazamento (equivalência em 20.000 pacotes); login → criação de personagem → shard → `PC_ENTER_SUCC` pelo navegador com a rede original (`F1Mundo`).
- Mundo em bundles: 170 tiles convertidos, 4.114 texturas únicas (eram 10.957), 443 bundles / 287 MB; `CarregadorDeTiles` carrega e descarrega por distância. Medição de travadas inconclusiva (painel escondido); refazer com o painel visível.

## Agora (2026-11-19)

**Fila de migração:** docs/FILA.md (32 itens numerados, estado e prova por item). O laço (/goal + /loop) executa um item por volta e atualiza a tabela.

**Plano de auditoria:** docs/AUDITORIA.md (camadas A–K, auditorias novas C1, D1, E1, F1, G1, H1; decisões R1–R4 do RM).

**TUDO PAUSADO pelo RM (~21h10).** Parados: loop da FILA, 3 investigações (terreno, carga do mundo, censo do motor; parciais em tests/bench/2026-11-19-terreno-render, -carga-mundo, -censo-motor) e a rodada completa 205300 (só a fase tiles avançou). Infra local e do internacional seguem no ar. Retomar só quando o RM pedir: reler este arquivo, depois rodar o completo e publicar na 23312.

**Modo simples (RM, 21h):** só o defeito que o RM vê; prova por captura; mensagens curtas.

**PAUSA pedida pelo RM (21h):** quando as 3 investigações (terreno, carga do mundo, censo do motor) terminarem, relatar e parar o loop da FILA até o RM pedir para retomar.

**Plano simples (RM, 21h):** investigar o motor (terreno, carga do mundo, censo do motor; 3 subagentes), corrigir por lote, publicar o completo na 23312. Perfil completo 205300 rodando.

**Fila (docs/FILA.md):** provados 1, 2, 4, 5, 6, 7, 10, 24, 35. Perfil completo 205300 rodando (derived/webgl-completo3); ao fim: publicar na 23312 (Build/ e bundles/, manter ffPortas, sem autologin) e provar 3, 8, 9, 11. Próximo lote de bundles leva a 2ª tentativa do item 3 (MontaInicio). Itens abertos novos: 33 (login lento intermitente), 34 (destaque do mouse com textura errada), 35 (NRE na cena de abertura do tutorial). Item 6: 2ª tentativa (um Play) em teste.

**Pipeline otimizado (fbacfa6, f636750; correção de shader em 32 s pela fase `shaders,build`):** bundle "shaders" compartilhado e fase incremental `shaders` (scripts/migrar.sh <perfil> shaders,build). Lote aplicado: qualidade, grupo 1, shaders. Rodada da zona livre 163310 rodando (run/rodada-zl/saida.txt); depois medir a incremental e provar os itens 1–9 da FILA.

**Grupo 1 pronto (derived/pendente/grupo1/aplica.py, testado em cópia):** runInBackground, executionOrder 1 do MY STUFF, Thread.Sleep→Dorme, PlayerPrefs com Save, autologin sem laço. Aplicar depois da rodada, junto com derived/pendente/qualidade. Grupo 2 (shaders da água e névoa) com subagente em derived/pendente/shaders.

**Distância (aprovado):** patch pronto em derived/pendente/qualidade/aplica.py; aplicar com o Unity parado depois da rodada, build do player, ler a linha [sistema].

**Névoa: causa provada (tests/bench/2026-11-19-nevoa/cenario.md).** Os bundles das 23312/23314 (06:31) saíram antes do patch de `m_FogStripping` (06:49) e só têm a variante sem névoa. Correção: rodada completa de bundles com o patch. Diagnóstico temporário já removido. Fila do RM: brilho, retângulo rosa, mini mapa (novo). **Rodada completa iniciada às 15:04 (tests/bench/2026-11-19-rodada-150412, saída derived/webgl-completo2, log em run/rodada-completa2/saida.txt; NÃO editar client/ até o FIM).** Depois: publicar na 23312 (trocar Build/ e bundles/, manter ffPortas e sem autologin) e conferir névoa, água, SETTINGS, rosa, mini mapa (shader MiniMapRender: alfa vem do _DecalTex) e brilho.

**«Network Close» no internacional: RESOLVIDO (tests/bench/2026-11-19-ponteiro/cenario.md).** Causa: ponteiro com sinal no `_FFWS_Envia` acima de 2 GB; correção `ptr >>>= 0` (ec91dc6). Sessão do RM na 23312: 141 de 150 envios corrigidos, 0 errados, sem queda. Próximo pedido do RM: comparar com o original a distância de visão (original: câmera 300, objetos 75–175, névoa por posição via DongLoader.GetPositionColor), o brilho (GlowEffect.filterColor por posição) e o retângulo rosa (shader com erro).

**Servidor internacional (sessão 4: o servidor público não caiu, só fechou a conexão ~1 s após o 2º abate; controles pendentes: conta nova, outra rede, launcher oficial; a infraestrutura local e o registrador foram religados desacoplados; antes: o servidor público reseta o shard após combate; ver tests/bench/2026-11-19-internacional/hipoteses.md; antes travou por OOM de 2 GB; build novo com 4096 MB na 23312, RM testando; rodada completa reiniciada às ~11h em segundo plano (bundles→build, já com 4096 MB; parar se o teste do RM mostrar que a memória ainda falta); registrador de pacotes em run/infra/tap-internacional.jsonl):** pontes 23300/23301 → play.dexlabs.systems:23000/23001 no ar (127.0.0.1); página derived/webgl-int no ar em http://127.0.0.1:23312/ (cópia do build da 23311 com o mapa de portas no framework.js) e chega à tela de login original; falta o login do RM; o patch do jslib entra no client/ depois da rodada.

**Perfil completo publicado na 23311 e jogável** (tests/bench/2026-11-19-completo): sem OOM, 0 caminhos sem asset, monstro da zona paga visível no tile dele. Patches aplicados (692e856). Spike da zona livre passou em TODOS os portões (rodada 064909). Em andamento: rodada completa com todos os patches (iniciada ~7h50); depois publicar na 23311 e repetir as provas (inventário, SETTINGS, névoa, água, efeitos, brilho, veículo, tutorial). Os painéis não dão para provar na zona livre: a ressurreição leva à zona do passado. Antes: (holograma-e-padrao, particulas, rotacao-e-fatfactor, camada-azul só o bool[], portoes, clipes, riscos, nevoa), adaptar a ordem de desenho do inventário pela ordem de execução, nova rodada completa e repetir as provas que falharam (névoa, água, efeitos, inventário, brilho, veículo, tela preta no 2º login do tutorial). Listas: tests/bench/2026-11-18-descoberta/lista-unica.md e os resultados de 2026-11-19-*.

## Próximos passos

Plano revisto em 2026-11-17 (`docs/PLANO.md`): Parte 1 migração (M1 a M8, marcos A, B e C), Parte 2 catálogo de 18 melhorias, Parte 3 rodadas R1 a R8. Regra de foco: melhorias só depois do Marco B, salvo pedido do RM.

1. M1 PASSOU (Marco A): no mundo pelo navegador, com movimento no servidor (`tests/bench/2026-11-17-m1-mundo/`). Abertos: travadas longas (carga síncrona), shaders toon e área rosa, 163 NullReferenceException, fontes e skins.
2. Ações preventivas de `docs/RISCOS-DO-PORTE.md` CONCLUÍDAS (2026-11-17). Tradutor de shaders PRONTO (168 compilando, materiais ligados). Conversor de partículas: spike passou nos dados; ESCALA em andamento (2ª conversão completa, após corrigir referências em classe aninhada). Depois: provar efeitos no navegador, shader de terreno; depois o comando único (351 arquivos, 170 tiles, build) e a fila de erros.
3. M2: motor nos grupos PaidZone.
3. M3: portar as 18 famílias de shader (2 de 188 feitos), com o gabarito que o RM escolher.

Riscos registrados: aproximações do Compat (M5); prévia do Melhorado mostrou só clareamento (A/B passa a ter exposição igual).

**Contrato de execução (2026-11-17, aprovado):** `docs/CONTRATO.md` manda na migração. U01 PASSOU (`scripts/migrar.sh [perfil] [fases]`). Em paralelo: L01–L04 por subagentes. Meta do RM (/goal): jogo 100% no navegador, migrado sem melhorias; aceite = conteúdo byte a byte (P1b). Build jogável: http://127.0.0.1:23311/?auto=1. Em andamento: rodada do terreno original (33e084d). Próximo: aplicar derived/pendente/aplica-hash.py, aplica-fontes2.py, aplica-materiais.py; rodada completa com fase hash; robô com ações (`--acoes`). Auditoria item por item: tests/bench/2026-11-17-situacao/situacao.md.

## Bloqueios / dúvidas abertas

Licença do Unity e servidor antigo nas portas 23000/23001 (`docs/PENDENCIAS.md`).

## Última atualização (2026-11-30)
- Rodada completa concluída (2026-11-29-rodada-235024): todas as fases ok.
- Build publicado em derived/webgl-rm; servidor em http://127.0.0.1:23311/.
- PR #1 aberto: https://github.com/raphaelmarra/fusionfall-web-port/pull/1
- FILA: 9 provados, 3/8/9 em andamento, 11-32 pendentes.
- Bloqueios: verificação visual por navegador para fechar 3,8,9,11-32.
