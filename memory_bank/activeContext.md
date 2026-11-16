# Active Context

> ONDE ESTAMOS AGORA. O agente lê este arquivo no início de TODA sessão e o atualiza no fim.
> Manter curto (máx. ~30 linhas) — detalhes vão para progress.md, ADRs e postmortems.

**Última atualização:** 2026-11-16
**Versão atual:** nenhuma

## Foco atual

Plano aprovado pelo RM em 2026-11-16: `docs/PLANO.md`. Portar o cliente original (C# do `main.unity3d`) para Unity 6 Web, com ponte WebSocket→TCP na frente do OpenFusion intacto. Em execução: Fase 0 (spikes S0 a S6).

## Decisões do RM

- Unity 6 aceito; o RM ativa a licença Personal no Unity Hub.
- Só OpenFusion próprio (Mac agora, VPS depois).
- Gabarito: tentar o cliente original no Mac; se falhar, hash dos dados e gabarito visual do RM.
- Arte do modo melhorado: o original realçado.
- Duas versões: um código, dois perfis de build (Original estável e Melhorado em desenvolvimento), dois endereços, mesmo servidor.

## Últimos registros

- Último ADR: nenhum (a ADR-0001 sai no fim da Fase 0)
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

- S5 em andamento (`tests/bench/2026-11-16-s5-assets-reconstruidos/`): critérios 1 (bind pose) e 2 (esqueleto e animação) passaram. Tile `Map_11_09` montado com `S5.Tile` (terreno, 739 malhas, texturas, neblina pela fórmula do `cnPlayerCamera`). Chão do terreno corrigido (mistura em camadas do Unity 2.5, resolução única da referência, shader difuso). Lightmap do terreno e manchas brancas ficam para o shader de terreno próprio da Fase 1. Prévia A/B pouco representativa (materiais provisórios).
- Leitor v6 do OpenFusion-Pocket (MIT) em `client/Assets/Plugins/Leitor25/`; índice de bundles por `scripts/indexar-bundles.py`.

## Próximos passos

1. Shader de terreno próprio (lightmap e manchas brancas), junto com o porte dos shaders.
2. S5 critérios 3, 5, 6 e 7: scripts ligados, tile sem descrição de tipos, cena de login, hash.
3. S6: build Web com login, personagem e 9 tiles.
4. Fase 1, passo 1: transporte WebSocket no lugar de `Socket`/`Thread`.

Riscos registrados: 30 usos de `GameObject.active` (semântica de hierarquia mudou desde o Unity 2.x); aproximações marcadas em `Compat/Compat25.cs`.

## Bloqueios / dúvidas abertas

Licença do Unity e servidor antigo nas portas 23000/23001 (`docs/PENDENCIAS.md`).
