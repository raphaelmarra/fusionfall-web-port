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
- S4 etapa B parcial: projeto `client/` (Unity 6.3) com o código decompilado; o atualizador de API levou o first pass de 371 para 78 erros (`c1a8712`). O código principal só compila depois do first pass.

## Próximos passos

1. Camada de compatibilidade para os 78 erros do first pass (`client/Assets/Plugins/FusionFall/Compat25.cs` e trocas locais), depois medir o código principal.
2. Testar o FFSpy contra os 122 delegates quebrados.
3. S5 e S6.

## Bloqueios / dúvidas abertas

Licença do Unity e servidor antigo nas portas 23000/23001 (`docs/PENDENCIAS.md`).
