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
