# Resultados — correção do chão (2026-11-18)

**Veredito: PASSOU nos 4 critérios do `cenario-correcao.md`.** A rodada foi `tests/bench/2026-11-18-rodada-181438`, perfil zona livre.

| # | Critério | Resultado |
|---|---|---|
| 1 | Nenhum tile com alfa padrão onde o original tem mistura | 20 tiles com alfa pintado (antes 0). Os 18 com alfa padrão têm **1 camada só no original**, conferido com UnityPy: 11 em DongResources e 7 no Tutorial. |
| 2 | Hash e cena sem piora | Textura 11.262, malha 48.407, material 9.579 e som 2.859 iguais ao original. Cena 0 divergências. Só os 57 clipes conhecidos divergem. Dependências fora do original: 0. |
| 3 | O robô entra no mundo | Entrou em 23310 aos 20,6 s, e também em 23311. Os únicos erros são do `Mob/fusion_eduardo.kfm`, da zona paga, e já eram conhecidos. |
| 4 | Estrada visível em Peach Creek | `robo-correcao/captura-01-evento.png`: a praça redonda de asfalto aparece na frente da casa, onde antes só havia grama. `captura-02`: estrada com a borda da calçada. |

O verificador `tools/terreno/alfas-nos-bundles.py` ainda conta os tiles de uma camada como «padrão». O próximo passo é compará-lo com o original e torná-lo uma conferência da rodada.
