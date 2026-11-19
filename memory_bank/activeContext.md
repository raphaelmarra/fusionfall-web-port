# Active Context

> ONDE ESTAMOS AGORA. O agente lê este arquivo no início de TODA sessão e o atualiza no fim.
> Manter curto (máx. ~30 linhas) — detalhes vão para progress.md, ADRs e postmortems.

**Última atualização:** 2026-11-18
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

## Agora (2026-11-18)

Rodada do perfil completo (tests/bench/2026-11-18-rodada-130544, 3h20): textura, malha, material e som 100% iguais ao original; cena 0 divergências em 403.704 objetos; 83 clipes divergem (secundários). 43 caminhos sem asset são `nano/*.nif` (classe 1029), que o código não pede.

**OOM do completo:** causa medida e corrigida na zona livre (spike bundle dono, PASSOU). Regra: o asset referenciado fica no bundle dono do arquivo original; os outros bundles recebem cópia. Novo portão: dependências entre resourceFiles que o original não tinha falham a fase de bundles. A rodada completa 174316 foi parada (tiles com alfa vazio). Correção do chão provada e publicada na 23311 (zona livre). Grama de detalhe e sombra corrigidas e publicadas (prova da grama no navegador pendente; envio do /warp pelo robô falhou). Água corrigida (compila; prova visual pendente). Rodada completa 202341: OOM e chão resolvidos; regressão de cópias de prefab corrigida. Em andamento: fases bundles→build do perfil completo de novo (tests/bench/2026-11-19-rodada-032208, fim previsto ~6h30; sem resultado às 4h53). Defeitos novos a investigar: tela preta com 27 NRE no 2º login durante o tutorial; equipar veículo sem ITEM_MOVE; névoa sem variantes no build (m_FogStripping). Patches prontos em derived/pendente: holograma-e-padrao, particulas, rotacao-e-fatfactor (com céu), camada-azul (usar só a parte do bool[]; depth via ordem de execução, a medir), portoes (fase terreno no migrar.sh), clipes (última curva por ligação), riscos (Dorme e link.xml). Provas no navegador feitas: som, NPC/missão e /warp passam; efeitos de golpe/nano invisíveis, inventário e SETTINGS sob camada azul, grama falta na 23311 (bundles antigos). Em paralelo, 4 agentes: provas no navegador (23311), e patches em derived/pendente/ (rotacao-e-fatfactor, particulas, holograma-e-padrao) para aplicar depois da rodada. Frentes paralelas (2026-11-19 madrugada, sem tocar client/): camada azul, partículas (stretch e escala), rotação (céu), provas de sistemas (conta 2), provas visuais (conta 3), riscos técnicos, clipes, portões de terreno (tools/terreno/confere.py), gabarito visual do original. Recursos padrão do 2.5: Unity 6 pelo mesmo ID (ADR-0002, a implementar). Patches prontos para aplicar depois da rodada: holograma-e-padrao, particulas, rotacao-e-fatfactor. Em andamento: rodada completa com bundle dono e correção do chão (tests/bench/2026-11-18-rodada-192015, iniciada às 19h29). Próximo depois dela: grama de detalhe (lista única). Lista única do que falta: `tests/bench/2026-11-18-descoberta/lista-unica.md`. Pendente de medir: o `DownloadGroup` original mantém todo bundle baixado aberto.

Porta 23311: build de lançamento da zona livre com a regra do bundle dono (17h55); robô entra no mundo aos 17,5 s. Defeito achado e corrigido no `tools/infra/servidor.py`: o cache gzip servia o `.gz` de outra versão do arquivo depois de uma troca de pasta.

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
