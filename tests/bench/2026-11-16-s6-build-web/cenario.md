# S6 — O build Web aguenta o mundo do FusionFall?

Escrito antes da execução (scenario-testbench). Baseline: nenhum build Web.

## S6a — Desempenho de 9 tiles convertidos

### Montagem

- Conversor no editor (ADR-0001): os tiles `Map_04_04` a `Map_06_06` (3 × 3, em volta do parque `Map_05_05`) viram prefabs nativos, com malhas, materiais, texturas comprimidas (DXT) e terreno salvos como assets em `client/Assets/Convertido/` (fora do git, regenerável).
- Nesta parte os scripts do jogo ficam fora: mede-se só desenho e memória. A ligação dos scripts foi provada no S5.
- Cena de teste com os 9 tiles e uma câmera que voa num percurso fixo de 60 s, com a neblina da zona. Contador de quadros por segundo e de tempo por quadro publicado no título da página.
- Build WebGL (IL2CPP), servido por HTTP local, aberto no navegador embutido (Chromium).

### Passa quando

1. O build termina e a página abre sem erro no console.
2. Média de 60 FPS ou mais no M5 Pro, em 1600×900, no percurso de 60 s; registrar também o pior quadro.
3. Memória do heap do WebGL medida e abaixo de 2 GB.
4. Tempo da página aberta até o primeiro quadro, registrado.
5. Tamanho do build registrado.

### Se falhar

Agrupar o desenho (static batching, SRP Batcher, instancing); reduzir a vizinhança; comprimir mais as texturas.

## S6b — Login de dentro do build Unity Web

Fica para depois do S6a: transporte WebSocket por plugin JS no build Unity, login pela ponte (S3) com resposta decifrada em C#.
