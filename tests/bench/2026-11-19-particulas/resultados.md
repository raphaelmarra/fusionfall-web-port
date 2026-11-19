# Resultados — partículas: curvas do FusionFall, rastro da espada e auditoria

Três rodadas, o limite da regra 13. Nada foi gravado em `client/`, `vendor/`, `game-assets/` nem `derived/webgl-*`. Patch em `derived/pendente/particulas/`.

## Veredito por critério

| # | Critério | Resultado | Evidência |
|---|---|---|---|
| A1 | Calibração 7/104/10101 | PASSOU | `spike/rodada2.txt` |
| A2 | ID 200 | PASSOU no Unity 6: `unity_builtin_extra` 200 = `Legacy Shaders/Particles/Additive`. Para o 2.5 é inferência: o Unity 6 manteve os IDs 7, 104 e 10101 que o conversor já usa | idem |
| B1 | Shader novo compila e `Shader.Find` o devolve | PASSOU | idem |
| B2 | Render comparado (gama) | PASSOU: 255,187,245 (esperado 255,185,243); 65,47,62 (64,46,61); 0,0,0. O embutido do Unity 6 dá 255,186,244. A troca atual (`Legacy Shaders/Diffuse`) dá 120,133,151 | idem |
| C1 | Módulos ligados | PASSOU nos 7 casos | idem |
| C2 | Tamanho por eixo = curva original | PASSOU: 21 de 21 medições | idem |
| C3 | `ConformToScale(2)` | PASSOU: 7 de 7 | idem |
| C4 | Ângulo = curva original ± 2° | PASSOU: 12 de 12, diferença 0° | idem |
| C5 | `SetupUVTiles` (PS[579], 20 quadros) | PASSOU: modo Sprites, 20 retângulos lidos de volta. O quadro mostrado por idade e o UV renderizado não foram medidos | idem |
| C6 | Escala do objeto | MEDIDO: `scalingMode` Local (padrão) dobra o tamanho com `localScale` 2; Shape não muda | idem |
| C7 | Nenhuma exceção | PASSOU | `rodada2.txt`, `rodada3.txt` |
| E1–E7 | Conversor com o patch, dados originais (rodada 3; critérios escritos depois do cenário, no script `spike/SpikeE2E.cs.txt`) | PASSOU: curvas iguais chave a chave em 4 de 4; tamanho e ângulo iguais ao original; `SwordTrailMaterial` → `Particles/Additive` com `_TintColor` (1; 0,727; 0,954; 1) | `spike/rodada3.txt` |

## O que as rodadas mostraram

1. **Rodada 1:** 2 falhas, ambas do teste. A idade medida passava 1 % da pedida (passo acumulado em float). O `ConformToScale` original multiplica só o valor das chaves, não as tangentes, então a curva escalada não é 2 × a original. O compat reproduz isso porque copia as chaves.
2. **Rodada 2:** idade real da partícula e esperado avaliado na curva que o jogo produz. 0 falhas.
3. **Rodada 3:** conversor real (`S5Tile` com o patch) num projeto descartável que copia `Plugins`, `Editor` e `Scripts`. Primeira execução: 0 partícula, porque o conversor pendura o prefab num pai desativado (é a causa provável do `Emit` zerado no spike de 2026-11-17). Com o objeto ativo na raiz, 0 falhas.

## Provado × hipótese

- **Provado (Unity 6):** o repasse dá exatamente o tamanho, o ângulo e os quadros das curvas originais; o ID 200 é o `Particles/Additive`; o shader novo dá o pixel calculado; o conversor com o patch lê as curvas e o material.
- **Hipótese (semântica do Unity 2.5, sem o motor original para comparar):** H1 tamanho = curva × tamanho do `Emit`; H2 altura vazia = largura; H3 rotação = ângulo por idade (e o sentido do giro); H4 quadros de `uvTiles` em intervalos iguais e ancorados no canto superior esquerdo. H1 não muda o resultado nos dados: todo controlador com curva emite com tamanho 1.
- **Hipótese (shader):** o texto do `Particles/Additive` do 2.5 é reconstrução. A base é o `particle_blendSrcalphaOne` do jogo, o `_TintColor` salvo e a malha do rastro, que tem cor de vértice e não tem normal. O render do shader novo é igual ao do embutido do Unity 6.
- **Não feito:** reconversão e prova no navegador. O efeito só aparece depois de aplicar o patch e reconverter.

## Auditoria do conversor contra o original (item 3, só leitura)

Contagens em `medicao/audita.txt`, `extra.txt`, `modos.txt` e `lin.txt`, sobre os 682 trios. "Afeta" = acontece nos dados; "latente" = 0 nos dados. Linhas de `client/Assets/Editor/S5/S5Tile.cs` antes do patch.

| Campo | Linha | Situação | Alcance |
|---|---|---|---|
| Stretch (modo de render) | 580-583 | HIPÓTESE FORTE de erro: os dados têm só 0, 4 e 5; o conversor trata 4 como vertical e 5 como billboard. Nomes do modo 4: shockwave, snare, portal, blackhole; do 5: game_icon, hologram (rain aparece nos dois). Enum legado lembrado, sem fonte no disco: 4 horizontal, 5 vertical | afeta 130 (62 + 68) |
| Rotação (`m_RotationCurve`) | 571-598 | IGNORADO (corrigido no patch) | afeta 218 |
| Largura e altura | 571-598 | IGNORADO (corrigido no patch) | afeta 604 e 84 |
| Escala do objeto (`scalingMode`) | 464 | APROXIMADO: Local dobra o tamanho com a escala do objeto (C6); o jogo já escala em `ConformToScale`. Proposta: `Shape` | afeta todo efeito com escala ≠ 1 |
| Teto de partículas | 491 | APROXIMADO: calculado pelo emissor (50 × 3 + 10 = 160), não pela emissão real do controlador | afeta 11 |
| Emissão e energia | 488, 494-502 | SEM EFEITO: os 682 emissores têm `m_Emit` falso e valores padrão; quem emite é o controlador, com `lifeTime` e `initialSize` | 0 |
| Herança de velocidade | 520-521 | HIPÓTESE: 0,05 em `Initial` nos 682; não se sabe se o 2.5 somava isso ao `Emit` explícito | afeta 682 em movimento |
| Velocidade do emissor e `tangentVelocity` | 511-522 | latente (somaria ao `Emit`, porque `velocityOverLifetime` vale para toda partícula) | 0 |
| Elipsoide | 504-509 | sem efeito pela documentação (`EmitParams` com posição ignora a forma, `applyShapeToPosition` falso); não medido | 682 |
| Cor animada | 539-546 | mapeamento direto: 5 cores em 0, ¼, ½, ¾ e 1 vezes a cor branca do `Emit`; não comparado com render do 2.5 | 682 |
| Crescimento (`sizeGrow`) | 547-553 | latente; aproximação linear | 0 |
| Força | 554-560 | mapeamento direto (aceleração no mundo), unidade não comparada; `rndForce` sem `randomized` é latente | 192 |
| Amortecimento | 561-564 | latente (todos = 1) | 0 |
| Eixos de rotação e `stopSimulation` | 565 | latente | 0 |
| UV Animation | 587-596 | tiles e ciclos copiados (600 ciclos só com vida 600); `frameOverTime` padrão e ordem dos quadros na grade não medidos | 82 |
| Mistura do material | 1289-1320 | 677 materiais usam um shader que existe em `ShadersOriginais` (mesmo nome); 5 em arquivo externo não conferidos | 682 |
| Só o 1º material | 586 | latente (nenhum tem mais de 1) | 0 |

## Notas da evidência

- O número "598 de 598 com `initialSize` 1" está em `medicao/cruza.txt` (o cenário cita `cruza2.txt` por engano).
- `medicao/__pycache__` ficou na pasta: a remoção foi negada pela permissão.
- O `conversao-bundles.txt` da rodada 130544 não cita o rastro: o `SwordTrailMaterial` está no `sharedassets0`, convertido pela cena (`client/Assets/Convertido/Recursos/sharedassets0.assets.asset`, `m_Name: 'SwordTrailMaterial [?]'`, shader fileID 7 = `Legacy Shaders/Diffuse`). Nos bundles, 9.061 de 9.061 materiais já têm shader original.
