# ADR-0002 — Recursos padrão do Unity 2.5 vêm do Unity 6, pelo mesmo ID

- **Status:** aceito pelo RM em 2026-11-19
- **Data:** 2026-11-19
- **Origem:** `tests/bench/2026-11-19-holograma-e-padrao/resultados.md`

## Contexto

Alguns objetos originais apontam para o arquivo de recursos padrão do player 2.5 («library/unity default resources»). Dois casos foram medidos:

- a malha Plane (ID 10209), usada na estrela da fusão (`MainCamera/FusionStar/Plane`);
- as texturas de GUI 11001 a 11026, com 537 referências em 25 GUISkins (fundos de box, button, toggle, window, textField, textArea, slider e scrollbar).

Esse arquivo não existe no projeto. O web player 2.5 vem do submódulo `resources/ffrunner` do launcher oficial, e esse submódulo está vazio no clone.

## Opções

1. **Recurso interno do Unity 6 pelo mesmo ID.** O ID e o papel são iguais, e os 34 estados de estilo conferem com o 2.5. Os pixels e os vértices não podem ser comparados.
2. **Extrair do web player 2.5.** É a fonte fiel, mas exige baixar o submódulo, uma ação externa.
3. **Deixar nulo, como hoje.** Os estilos ficam sem fundo e a estrela fica sem malha. Isso diverge do original.

## Decisão

Opção 1. O conversor mapeia esses IDs dos recursos padrão do 2.5 para o recurso interno do Unity 6 com o mesmo ID.

## Consequências

- A auditoria de hash não cobre esses recursos, porque não há original para comparar. Eles ficam marcados como «equivalente do Unity 6» no relatório de cobertura.
- Se o web player 2.5 ficar disponível depois, a opção 2 substitui esta decisão. Nesse caso, esta ADR passa para «superseded».
