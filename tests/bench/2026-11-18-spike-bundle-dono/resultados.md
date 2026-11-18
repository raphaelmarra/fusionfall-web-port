# Resultados — spike bundle dono (2026-11-18)

**Veredito: PASSOU nos 4 critérios do `cenario.md`.**

Rodada: `tests/bench/2026-11-18-rodada-170920` (perfil zona-livre). Build gerado à parte com `scripts/migrar.sh zona-livre build`, porque os clipes conhecidos fazem a fase de hash pular o build.

| # | Critério | Resultado |
|---|---|---|
| 1 | 0 dependências fora do original | `dependências fora do original: 0` |
| 2 | `characterselection` abaixo de 405 MB | 8 bundles e 191 MB (antes: 32 bundles e 405 MB). `tutorial`: 3 bundles e 96 MB |
| 3 | Hash e cena sem piora | Textura 11.262, malha 48.407, material 9.579 e som 2.859, todos iguais. Cena 0 divergências. Só os 57 clipes já conhecidos divergem |
| 4 | Robô entra no mundo sem erro novo | Build de trabalho (23310): entrou aos 20 s. Build de lançamento (23311): entrou aos 17,5 s. Os únicos erros são do modelo `Mob/fusion_eduardo.kfm`, que está na zona paga e já era conhecido |

Captura `robo-trabalho/captura-01-evento.png`: Peach Creek Commons com texturas, minimapa, interface e chat como antes.

## Causa confirmada

No original, o `m_Container` de um resourceFile pode apontar para objetos guardados no arquivo de outro bundle. Exemplo: `DongResources_06_06` lista `map/ep/ep_fusion_engien.nif`, e o objeto está no arquivo interno do `Tutorial`. O conversor antigo dava o asset ao primeiro bundle que listava o caminho. Esse bundle podia ser `DongResources_02_04`, e então os outros bundles passavam a depender dele.

## Próximo passo

Rodar a rodada completa com a regra do bundle dono. Depois, testar o login e o combate com o modelo do monstro.
