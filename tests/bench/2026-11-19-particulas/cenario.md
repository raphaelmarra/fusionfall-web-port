# Cenário — partículas: curvas do FusionFall, rastro da espada e auditoria

Escrito antes da primeira rodada do spike. Projeto descartável no scratchpad; nada em `client/`.

## Estudo (medido, só leitura; scripts e saídas em `medicao/`)

- 682 trios legados no original: 675 em `Effects.resourceFile`, 7 em `Tutorial.resourceFile` (`todos.txt`).
- O typetree do `ParticleRenderer` (classe 26) do Unity do FusionFall tem `m_WidthCurve`, `m_HeightCurve` e `m_RotationCurve`. `uvTiles` não é serializado: só o `ParticleEmitterController.SetupUVTiles` grava, a partir de `textureKeys`.
- Uso real: 604 com largura, 84 com altura, 218 com rotação, 1 com `textureKeys` (PS[579], 20 retângulos que não formam grade).
- Todas as chaves têm tempo de 0 a 1 e tangentes lineares (`lin.txt`).
- Todo controlador com largura tem `initialSize = 1` (598 de 598 no Effects). Os sem largura têm `initialSize` próprio (`cruza2.txt`).
- O conversor (`S5Tile.Renderizador`) não lê nenhuma das três curvas; o prefab convertido tem `m_Curve: []`.
- Material `SwordTrailMaterial` (sharedassets0): shader `{fileID 1 = library/unity default resources, pathID 200}`, `_TintColor (1, 0.727, 0.954, 1)`, textura `swordtail` 64×64 DXT5, escala (1, −1). É o único material do jogo com o ID 200 (`shint.py`).

## Hipóteses (o spike não prova estas; ele prova só o repasse no Unity 6)

- H1: a largura e a altura são o tamanho da partícula em função da idade normalizada, multiplicado pelo tamanho do `Emit` (que é 1 em todos os casos com curva).
- H2: altura vazia = altura igual à largura.
- H3: a rotação é o ângulo em graus em função da idade normalizada. O importador multiplica a rotação da chave por 57,29578, como valor e não como velocidade.
- H4: os retângulos de `uvTiles` são quadros em UV, trocados em intervalos iguais ao longo da vida, como o `UV Animation`.

## Rodadas (máximo 3; baseline congelado = o compat e o conversor atuais)

### A — identidade do shader 200

- A1 (calibração): no `unity_builtin_extra` do Unity 6, o ID 7 é `Legacy Shaders/Diffuse` e o 104 é um skybox. No `unity default resources`, o 10101 é `GUI/Text Shader`.
- A2: o ID 200 é lido e o nome é registrado. Passa se o nome é um shader de partícula aditiva.

### B — shader novo `Particles/Additive` (arquivo em `ShadersOriginais`)

- B1: compila sem erro, `isSupported` verdadeiro, e `Shader.Find("Particles/Additive")` devolve o shader novo.
- B2: render de um quad com cor de vértice (0,5; 0,5; 0,5; 0,5), `_TintColor` do material original, fundo preto, espaço de cor gama (igual ao `client`):
  - textura branca: pixel esperado (255, 185, 243) ± 2;
  - textura (0,5; 0,5; 0,5; 0,5): pixel esperado (64, 46, 61) ± 2;
  - cor de vértice (0, 0, 0, 0): pixel esperado (0, 0, 0).
  - O `Legacy Shaders/Particles/Additive` do Unity 6 dá o mesmo pixel ± 2. O `Legacy Shaders/Diffuse` (troca atual) fica registrado como referência.

### C — repasse das curvas no compat (valores lidos do arquivo original)

- C1: depois de gravar as propriedades, `sizeOverLifetime` está ligado com eixos separados; `rotationOverLifetime` está ligado quando há rotação.
- C2: uma partícula com `Emit(tamanho 1, vida L)`, simulada até as idades 0,25, 0,5 e 0,75: `GetCurrentSize3D` x = largura(idade) e y = altura(idade) ou largura, tolerância 1 %. Casos: 14154 (largura 1,5→0, sem altura), 14169 (largura 0,1, altura 0,3→5), 14161 (altura 0→300), 15279 (11 chaves).
- C3: `ConformToScale(2)` do controlador original depois da instância dobra o tamanho medido.
- C4: o ângulo da partícula = rotação(idade) ± 2°, inclusive com ângulo inicial não nulo.
- C5: `SetupUVTiles` com os 20 retângulos de PS[579]: modo Sprites, 20 quadros, retângulo de cada quadro igual ao esperado em pixels.
- C6 (medição para a auditoria): tamanho renderizado com `localScale` 2 contra 1, no `scalingMode` que o `AddComponent` dá. Se dobra, o `ConformToScale` escala duas vezes.
- C7: nenhuma exceção no log.

Se `Emit` der 0 partícula no editor (como no spike de 2026-11-17), a rodada seguinte usa a cena e `Simulate` sem reinício. Se ainda der 0, usa o modo de jogo.
