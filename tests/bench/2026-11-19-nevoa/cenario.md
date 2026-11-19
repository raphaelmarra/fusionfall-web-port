# Névoa ausente (2026-11-19)

Pedido do RM: a distância do mundo carregado está pior que no original.

## Fatos antes da rodada

- O original corta a câmera a 300 m e os objetos entre 75 e 175 m (`cnOption.cs`). Ele esconde o corte com névoa exponencial por posição: `DongLoader.GetPositionColor` → `RenderSettings.fogDensity = fogDepth * 0.01` (`cnPlayerCamera.cs`).
- Valor original do tile Map_05_05: cor da névoa (0,500; 0,771; 0,500), densidade 0,01, brilho (0,871; 0,976; 0,842).
- Os 170 `DongColorSetup` estão nos bundles convertidos (auditoria das rodadas de 19/11).
- A remoção de variantes de névoa está em modo manual e mantém os três modos (`GraphicsSettings.asset`).
- Na captura do RM, os morros ao longe aparecem nítidos: não há névoa visível.

## Critério (antes de rodar)

Registro `[nevoa]` no console, uma linha a cada 5 s.
- `fog=False` ou `prof=0` → a névoa não é ligada: a causa está nos dados de cor por região.
- `fog=True` e densidade ≈ 0,01 com a cena sem névoa na captura → a névoa é ligada, mas os shaders não a desenham.

## Resultado da rodada 1 (23314, conta local, posição ≈ 4291, 4948)

- `fog=True`, modo exponencial ao quadrado, densidade 0,0079 (profundidade 0,79), cor (0,904; 1,000; 0,937), câmera a 200 m, brilho ligado (`rodada-nevoa.txt`).
- A névoa é ligada com valores da ordem do original. A primeira hipótese (dados de cor por região) está derrubada.
- Cor média do chão na captura: perto (87, 95, 57), meio (115, 130, 60), horizonte (134, 150, 97). A névoa esperada a 200 m deixaria o horizonte perto de (220, 245, 225).
- Inconclusivo: ou os shaders desenham pouca névoa, ou o chão visível acaba bem antes de 200 m.

## Teste A/B (rodada-x10)

Mesmo build com a densidade ×10, só na 23314. Critério:
- chão do horizonte fica quase branco → os shaders desenham a névoa; o problema é a distância do mundo carregado;
- chão continua verde → os shaders não desenham a névoa.

## Resultado do A/B (rodada-x10)

- Densidade 0,079: a 30 m a névoa deveria cobrir 99% da cor. Chão no meio da tela: (115, 130, 59), igual à rodada sem ×10. Personagem igual. **Os shaders não desenham a névoa.**

## Causa provada

- O shader do terreno no bundle `mundo` (`derived/webgl-mem/bundles`, igual ao da 23312) declara `FOG_LINEAR`, `FOG_EXP` e `FOG_EXP2`, mas só tem a variante compilada sem palavra-chave (leitura com UnityPy, `m_PlayerSubPrograms`).
- Os bundles foram gerados às 06:31. O patch que passou `m_FogStripping` de 0 (automático) para 1 (manual, mantém os três modos) entrou às 06:49 (692e856). No modo automático, o Unity descarta a névoa porque a cena `Inicio` não tem névoa.
- Correção: gerar de novo os bundles com o patch (rodada completa pendente). Nenhuma mudança de código é necessária.
- O diagnóstico temporário saiu de `cnPlayerCamera.cs`.
