# Pendências

Itens que dependem do RM ou de outro sistema. Item resolvido vai para "Resolvidas", com a data e a resposta (regra 1).

## Abertas

- **2026-11-16 — Hook de enquadramento não acha o texto declarado.** O hook `~/agent_core_team/hooks/pre-write-enquadramento.sh` bloqueou três escritas do plano, mesmo com os quatro campos já escritos ao RM. No registro da sessão, os blocos de texto com os campos não apareceram até o fim do turno; outros blocos de texto apareceram. A causa não está provada. O RM aprovou o enquadramento pelo diálogo de perguntas. Dono: hub `agent_core_team`.
- **2026-11-16 — Captura do S3 com conta de teste.** `tests/bench/2026-11-16-s3-ponte-login/captura/sessao.3` foi commitada (`1198193`) com o login e a senha de uma conta de teste que só existe no banco local. Capturas novas ficam fora do git. Padrão provisório: manter o histórico (regra 1). Decisão do RM: manter ou limpar o histórico.
- **2026-11-16 — Wine e gabarito (S2) adiados.** O RM só aprova o Wine se o gabarito for realmente necessário. Padrão provisório: fidelidade provada por hash dos dados; gabarito visual fornecido pelo RM quando preciso.
- **2026-11-16 — Servidor antigo ainda rodando.** PID 49743, `./bin/fusion` do projeto anterior, iniciado em 2026-11-10, a partir de `/Users/rm/Projects/OpenFusion` (pasta já apagada). Ocupa as portas 23000 e 23001. Padrão provisório: o servidor novo usa 23100 e 23101. Decisão do RM: parar ou manter o processo antigo.
- **2026-11-16 — 32 tiles sem conteúdo na beta-20100104.** Os tiles `Map_16_12` a `Map_23_15` apontam para 36 bundles que não existem nos 384 arquivos da versão (ex.: `customassetbundle-13c673…` em 32 tiles). Pelas coordenadas, devem ser instâncias (covis, áreas fechadas). Decisão do RM: aceitar fora do teto, procurar os bundles em outra versão do CDN (download novo) ou conferir no jogo original se essas áreas abriam. **Fato novo (2026-11-16):** o manifesto do cliente original (`CachingManifest`, 351 arquivos) não lista esses 32 tiles, então o cliente original nunca os pede. Padrão provisório: fora do teto.
- **2026-11-19 — Curva repetida na mesma ligação (8 clipes).** Oito clipes do 2.5 trazem o mesmo osso duas vezes. A auditoria e o patch `derived/pendente/clipes` ficam com a última curva. Em 128 de 286 ligações, essa regra fica com um trecho de 2 chaves e descarta a curva completa, sobretudo em `dodge` e `dodgeupper`. Prova: `tests/bench/2026-11-19-clipes/resultados.md`. Padrão provisório: a última curva (hash igual). Decisão do RM: manter a regra ou conferir no gabarito visual do 2.5 e trocar.

## Resolvidas

- **2026-11-16 — ADR-0001.** Aprovada pelo RM: converter os assets fora do jogo, no editor.
- **2026-11-16 — Licença e termos do Unity.** O RM fez login com `unity auth login` e autorizou os aceites. Rodados: `unity license activate --personal --accept-eula` e `unity terms accept 6000.3.28f1`. Estado: Unity Personal `Assigned`; termos `accepted`.
- **2026-11-16 — Instalações da Fase 0.** Resposta do RM: aprovados os clones para leitura, as ferramentas pequenas (ilspycmd ou FFSpy, UnityPy, websockify) e o Unity Hub com Unity 6 Web. Wine recusado, salvo necessidade real.
