# Cenário — holograma do Dexter, shaders Realtime do terreno e recursos padrão do 2.5

Escrito ANTES dos spikes (2026-11-19). Unity em batch roda em `client/`: nada em `client/`, `vendor/`, `game-assets/` e `derived/webgl-*` é alterado. Patches em `derived/pendente/holograma-e-padrao/`.

## Item 1 — holograma (câmera → RenderTexture)

Fatos já medidos nos originais (UnityPy, `main.unity3d`):
- 1 RenderTexture: `sharedassets0.assets#571` «Dexter_Hologram», 512×512, profundidade 2.
- 26 câmeras; só `sharedassets0#1363` («DexterScene/Camera») tem `m_TargetTexture` = #571. As outras 25 têm PathID 0.
- Referentes de #571: câmera #1363, material #899 «Hologram» (`_MainTex`) e o MonoBehaviour #1455 `cnDexterShipEventScene.DexterRT`.
- Convertido hoje (`client/Assets/Convertido/Inicio.unity`): `DexterRT: {fileID: 0}` e `m_TargetTexture: {fileID: 0}`.

Critérios do patch:
1. `case 20` lê `m_TargetTexture` só quando PathID ≠ 0 e liga `camera.targetTexture` à RenderTexture convertida (mesma instância do cache `rendertexturas`).
2. Campo de MonoBehaviour do tipo `Texture` passa por `QualquerTexturaDe` (hoje cai em `TexturaDe`, que não lê a classe 84).
3. `aplica.py` idempotente: asserts de contagem; segunda execução não muda bytes.
Aceite depois da reconversão (não roda agora): `Inicio.unity` com `DexterRT` e `m_TargetTexture` ≠ 0 e apontando para a mesma RenderTexture do `_MainTex` do material Hologram.

## Item 2 — `Hidden/TerrainEngine/Splatmap/Realtime-*`

Causa a provar: o tradutor declara `float4 _PPLAmbient;` (de `Local 0, [_PPLAmbient]`); o atualizador do Unity troca o nome por `UNITY_LIGHTMODEL_AMBIENT`, e a declaração redefine um nome interno.
Critérios:
1. Tradutor novo traduz `_PPLAmbient` para `UNITY_LIGHTMODEL_AMBIENT` sem declarar uniforme.
2. `diff -r` entre todos os shaders gerados pelo tradutor antigo e pelo novo: só os 4 Realtime (First, Add, Blend, Unfiltered) mudam.
3. Projeto descartável: os 4 novos compilam sem «Shader error» para Metal (import) e para WebGL (bundle em `BuildTarget.WebGL`).
4. Controle negativo: os 4 atuais de `client/` pelo mesmo procedimento produzem «Shader error».
5. O import não reescreve os 4 novos (bytes iguais, sem «Upgrade NOTE»).
Fora da prova: que o terreno renderiza igual ao original (passes com LightMode legado).

## Item 3 — recursos padrão («library/unity default resources»)

Só leitura. Perguntas: há fonte fiel local (cliente ou launcher)? O que faz o Plane (#10209)? Quais GUISkins e estilos usam 11001-11026 e o jogo desenha esses estilos?
Medição no Unity 6 (projeto descartável): IDs e nomes dos recursos internos equivalentes. Pixels e malha do 2.5 não estão disponíveis: igualdade é hipótese.
