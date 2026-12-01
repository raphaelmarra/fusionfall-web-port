# Sequência otimizada — Migração FusionFall

Objetivo: fechar a migração com o máximo de paralelismo permitido pelo contrato (um Unity por vez).

## Regra de ouro
- Um único processo Unity por vez (CONTRATO, regra 1).
- Tudo fora do Unity (leitura, patches, docs, PR) pode rodar em paralelo via subagentes.

## Fase 0 — Leitura paralela (sem Unity, sem tocar client/)
Subagentes em paralelo:
1. Investigar retângulo rosa (item 21): bundle/shader do skybox nano planet.
2. Investigar carga do mundo (item 11): carga síncrona no PedidoDeAsset.
3. Investigar censo do motor: classes vazias/emuladas restantes.
4. Auditar fila vs inventário: mapear IDs A/C/B/J/I/P para itens da FILA.

## Fase 1 — Patches (preparar em derived/pendente/, Unity parado)
Aplicar em lote (aplica.py de cada grupo), idempotente:
- grupo1 (runInBackground, executionOrder, Dorme, Prefs, autologin)
- qualidade (QualidadeOriginal.cs)
- nevoa, particulas, shaders, clipes, rotacao, camada-azul, holograma, portoes, riscos
- grupo3 (MontaInicio item 3)

## Fase 2 — Rodada única do Unity (serial)
- Uma rodada completa (perfil completo, todas as fases) com todos os patches aplicados.
- Portão terreno (P1c) fora do Unity entre bundles e auditoria.

## Fase 3 — Publicação
- scripts/publica-rm.sh completo (build de produção em derived/webgl-rm).
- Servir em 23311.

## Fase 4 — Provas determinísticas (serial por item, reutilizar build)
- Item 3: captura do inventário com 3 painéis (MY STUFF).
- Item 8: A/B de densidade de névoa.
- Item 9: D1 nos bundles novos (0 falta de FOG_EXP2) + captura.
- Item 11: auditoria hash 0 divergências + robô na zona paga.

## Fase 5 — PR e merge
- Abrir PR no GitHub com a rodada (commit Conventional Commits).
- Merge após portão verde.

## Critério de parada
- Se um item passar de 1h sem avanço medido, marcar bloqueado e seguir.
- Máximo 2 tentativas por item.
