# Pendências

Itens que dependem do RM ou de outro sistema. Item resolvido vai para "Resolvidas", com a data e a resposta (regra 1).

## Abertas

- **2026-11-16 — Hook de enquadramento não acha o texto declarado.** O hook `~/agent_core_team/hooks/pre-write-enquadramento.sh` bloqueou três escritas do plano, mesmo com os quatro campos já escritos ao RM. No registro da sessão, os blocos de texto com os campos não apareceram até o fim do turno; outros blocos de texto apareceram. A causa não está provada. O RM aprovou o enquadramento pelo diálogo de perguntas. Dono: hub `agent_core_team`.
- **2026-11-16 — Licença e termos do Unity.** Estado medido: termos do Editor `6000.3.28f1` não aceitos; sem login; nenhuma licença ativa. O RM abre o Unity Hub, faz login, aceita os termos e ativa a licença Personal gratuita. Bloqueia a etapa B do S4 e o build Web. A etapa A do S4 já rodou sem licença.
- **2026-11-16 — Captura do S3 com conta de teste.** `tests/bench/2026-11-16-s3-ponte-login/captura/sessao.3` foi commitada (`1198193`) com o login e a senha de uma conta de teste que só existe no banco local. Capturas novas ficam fora do git. Padrão provisório: manter o histórico (regra 1). Decisão do RM: manter ou limpar o histórico.
- **2026-11-16 — Wine e gabarito (S2) adiados.** O RM só aprova o Wine se o gabarito for realmente necessário. Padrão provisório: fidelidade provada por hash dos dados; gabarito visual fornecido pelo RM quando preciso.
- **2026-11-16 — Servidor antigo ainda rodando.** PID 49743, `./bin/fusion` do projeto anterior, iniciado em 2026-11-10, a partir de `/Users/rm/Projects/OpenFusion` (pasta já apagada). Ocupa as portas 23000 e 23001. Padrão provisório: o servidor novo usa 23100 e 23101. Decisão do RM: parar ou manter o processo antigo.

## Resolvidas

- **2026-11-16 — Instalações da Fase 0.** Resposta do RM: aprovados os clones para leitura, as ferramentas pequenas (ilspycmd ou FFSpy, UnityPy, websockify) e o Unity Hub com Unity 6 Web. Wine recusado, salvo necessidade real.
