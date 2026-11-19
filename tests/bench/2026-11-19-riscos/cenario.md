# Cenário: quatro riscos técnicos do porte (2026-11-19)

Fonte dos riscos: `tests/bench/2026-11-18-descoberta/lista-unica.md` e `sistemas-e-efeitos.md` (itens 17 e 20).
Referência do original: `derived/beta-20100104/src-cs9b/` (decompilado do `main.unity3d`). Projeto em uso: `client/` (só leitura).
Spikes: projeto descartável no scratchpad (`spike-riscos/proj`). Patch: `derived/pendente/riscos/aplica.py`.

## Critérios de aprovação (escritos antes da medição)

1. **Thread.Sleep**
   - 1a. Para cada uma das 6 chamadas, o relatório diz se ela roda no Web Player original e no build WebGL, com a linha do código como prova.
   - 1b. Para as que rodam, o relatório diz o que vem antes e depois da espera e o efeito de perder a espera.
   - 1c. Laço do `GameFrame.Awake`: prova de que termina em 1 volta (leitura) e de que não trava o navegador (medição em WebGL).
   - 1d. A adaptação proposta mantém a ordem do original: nenhum frame roda entre as duas metades, como no original. Se a adaptação é espera bloqueante, um build WebGL prova que o relógio avança dentro do bloco síncrono e que a espera termina no tempo pedido (±10 %).
2. **SendMessage("SetAvatar", null)**
   - 2a. O chamador que manda null é identificado.
   - 2b. O comportamento do Unity 6 é medido (o método é chamado ou não).
   - 2c. A semântica do 2.5 tem fonte citada; sem fonte da versão exata, fica marcada como hipótese.
3. **link.xml**
   - 3a. O nível de stripping efetivo é lido do Unity (`PlayerSettings.GetManagedStrippingLevel`), não da memória.
   - 3b. A lista de nomes chamados por string é gerada por script e cada nome é conferido contra o assembly pós-stripping do último build.
   - 3c. As classes nativas dos bundles servidos são comparadas com `UnityClassRegistration.cpp`.
   - 3d. Um build WebGL do spike prova que o `link.xml` proposto é aceito pelo linker.
4. **Carga síncrona e LateAwake**
   - 4a. O relatório diz, por prioridade, onde o original esperava conclusão imediata e onde era assíncrono.
   - 4b. O relatório diz se o caminho do `LoadLevelAdditiveAsynchronous` é alcançável no porte.

## Patch

- `aplica.py --verifica` na raiz passa sem gravar.
- Aplicado duas vezes num espelho no scratchpad: a 1ª grava, a 2ª diz «já aplicada».
