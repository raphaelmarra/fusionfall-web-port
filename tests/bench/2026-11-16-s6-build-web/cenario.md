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

Escrito antes de rodar o S6b, em 2026-11-16.

### Montagem

- `csSocket` reescrito sobre um transporte trocável, com a mesma interface pública: TCP lido no laço principal (editor e desktop) e WebSocket por plugin JS (`Assets/Plugins/WebGL/FFWebSocket.jslib`) no build Web. A URL do WebSocket segue a regra local: mesma máquina da página, porta + 100 (23100 → 23200).
- `csSocketManager` e todo o resto do código original sem mudança, salvo `Shutdown` (usava o `NetworkStream` do TCP).
- Cena de teste `S6b` com o componente `S6Login`: monta o `sP_CL2LS_REQ_LOGIN` como o `CnLoginMode` original, envia por `csSocketManager.Send`, lê com `GetPacket` + `Decrypt_Data` + `GetStructT<sP_LS2CL_REP_LOGIN_SUCC>`, troca as chaves com `Creat_64Bit_Key` e responde ao `LIVE_CHECK`.
- OpenFusion local (23100), websockify 23200 → 23100, build servido em HTTP local.

### Passa quando

1. O build Web compila e a página abre sem erro.
2. O console mostra `LOGIN_SUCC` decifrado pelo código original, com o `szID` igual ao enviado.
3. Depois da troca de chave, o código original decifra um `LIVE_CHECK` e o servidor recebe a resposta (log do servidor).
4. O `Marshal` do IL2CPP lê e escreve as estruturas com texto Unicode sem erro (critérios 2 e 3 provam).
5. `vendor/OpenFusion` sem mudança.
