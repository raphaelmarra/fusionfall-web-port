# Fase 1 — Cifra sem vazamento de memória

Escrito antes da execução (componente determinístico, N = 1).

## Problema

`csSocketManager.Encrypt_xor_64bit` (original) chama `Marshal.AllocHGlobal(8)` a cada 8 bytes de pacote e nunca libera. No navegador, o heap cresce sem parar durante a sessão.

## Troca

XOR byte a byte com os 8 bytes da chave em ordem little-endian, sem `Marshal`. Pelo código original, os blocos inteiros fazem XOR com a chave como `ulong` e o resto faz XOR só dos bytes copiados, o que é o mesmo que XOR byte a byte com `chave[i % 8]`.

## Passa quando

1. Para 20.000 pacotes aleatórios de 0 a 4.096 bytes, com chaves aleatórias, a versão nova produz bytes e retorno idênticos a uma cópia fiel da versão antiga (teste no editor, `-executeMethod TestesFase1.CifraIgual`).
2. Controle negativo: com um bit trocado na chave, o teste acusa diferença.
3. O login do S6b continua passando (prova no navegador fica para o próximo build).
