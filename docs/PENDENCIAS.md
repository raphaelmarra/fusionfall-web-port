# Pendências

Itens que dependem do RM ou de outro sistema. Item resolvido vai para "Resolvidas", com a data e a resposta (regra 1).

## Abertas

- **2026-11-16 — Hook de enquadramento não acha o texto declarado.** O hook `~/agent_core_team/hooks/pre-write-enquadramento.sh` bloqueou três escritas do plano, mesmo com os quatro campos já escritos ao RM. No registro da sessão, os blocos de texto com os campos não apareceram até o fim do turno; outros blocos de texto apareceram. A causa não está provada. O RM aprovou o enquadramento pelo diálogo de perguntas. Dono: hub `agent_core_team`.
- **2026-11-16 — Licença do Unity.** Depois da instalação do Unity Hub, o RM faz login no Hub para ativar a licença Personal. Bloqueia o S4.
- **2026-11-16 — Wine e gabarito (S2) adiados.** O RM só aprova o Wine se o gabarito for realmente necessário. Padrão provisório: fidelidade provada por hash dos dados; gabarito visual fornecido pelo RM quando preciso.
- **2026-11-16 — Servidor antigo ainda rodando.** PID 49743, `./bin/fusion` do projeto anterior, iniciado em 2026-11-10, a partir de `/Users/rm/Projects/OpenFusion` (pasta já apagada). Ocupa as portas 23000 e 23001. Padrão provisório: o servidor novo usa 23100 e 23101. Decisão do RM: parar ou manter o processo antigo.

## Resolvidas

- **2026-11-16 — Instalações da Fase 0.** Resposta do RM: aprovados os clones para leitura, as ferramentas pequenas (ilspycmd ou FFSpy, UnityPy, websockify) e o Unity Hub com Unity 6 Web. Wine recusado, salvo necessidade real.
