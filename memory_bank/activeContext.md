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

**O build completo NÃO roda:** OOM aos 15 s no login. Causa medida: a deduplicação pôs cada asset num só bundle, e os `*.resourcefile` passaram a depender uns dos outros (1.368 arestas recurso→recurso). O `WWWCached` carrega `GetAllDependencies`; `characterselection` puxa 178 bundles e 1.569 MB contra o teto de 2.048 MB. Sem as arestas recurso→recurso o fecho cai para 3 bundles e 47 MB. Próximo: spike na zona livre com cada resourceFile autossuficiente (como o original, decisão D2) e um portão de tamanho de fecho. Pendente de decidir: o `DownloadGroup` original mantém todo bundle baixado aberto (2,5 GB no completo), o que não cabe no navegador.

Porta 23311 restaurada às 16h58 com o build de TRABALHO da zona livre (13h00, console de desenvolvimento) e os bundles das 12h03; robô entra no mundo aos 15 s. O build de lançamento da zona livre se perdeu (sobrescrito). Defeito achado e corrigido no `tools/infra/servidor.py`: o cache gzip servia o `.gz` de outra versão do arquivo depois de uma troca de pasta.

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
