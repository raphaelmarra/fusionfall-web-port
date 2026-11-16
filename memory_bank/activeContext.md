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

## Próximos passos

1. S1: OpenFusion local numa cópia em `run/openfusion`.
2. S0: avaliar OpenFusion-Pocket, UnityPackFF, ff-unpack, FFSpy, ffproto; decompilar o cliente; nascer o `scripts/gerar-checklist.py`.
3. S2 e S3 em paralelo; depois S4, S5 e S6.

## Bloqueios / dúvidas abertas

Instalações e downloads pedem aprovação do RM (`docs/PENDENCIAS.md`).
