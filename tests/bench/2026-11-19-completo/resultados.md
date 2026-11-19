# Perfil completo no navegador (2026-11-19)

Rodada `tests/bench/2026-11-19-rodada-032208` (bundles até build) sobre os tiles da rodada `2026-11-18-rodada-202341`.

| Portão | Resultado |
|---|---|
| Caminhos | 87.676 com asset; **0 sem asset** (antes 8.629) |
| Dependências fora do original | 0; `characterselection` com 8 bundles e 191 MB (antes 178 bundles e 1.569 MB) |
| Hash | textura 15.023, malha 61.054, material 14.965 e som 12.716 iguais; 83 clipes divergem (patches prontos) |
| Cena | 0 divergências |
| Amostra | 0 divergências (antes 12) |

## Navegador

- **23310 (trabalho):** entrou no mundo aos 19,6 s, **sem OOM**.
- **23311 (lançamento, publicado com o perfil completo):** entrou aos 17,1 s.
- **Monstro da zona paga:** `mob/fusion_eduardo.kfm` existe só em `DongResources_14_14` e `DongResources_15_15`. O jogo carrega os DongResources pela proximidade do personagem. Por isso, em Peach Creek, a invocação pelo GM dá «invalid.resourceFile», o mesmo que faria no original. Com `/warp 14 14` e `/summon 1 1`, o Fusion Eduardo aparece com modelo e textura, ataca e derrota o personagem (`robo-14-14/captura-03-summon-14-14.png`).
