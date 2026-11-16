# Cifra sem vazamento — Resultados (2026-11-16)

**Veredito: PASSOU.**

- `TestesFase1.CifraIgual` (editor, modo batch): 20.000 pacotes de 0 a 4.096 bytes com chaves aleatórias (semente 20261116): **0 diferenças** em bytes e retorno entre a cópia fiel da versão original e a nova.
- Controle negativo (chave com o bit 0 trocado): acusou diferença em 19.994 pacotes, todos os que tinham bytes. A mensagem dizia "de 19.999", mas o denominador estava errado: cerca de 6 pacotes sorteados tinham tamanho 0.
- A versão nova não aloca memória. A original alocava 8 bytes a cada 8 bytes de pacote, sem liberar.
- Pendente: confirmar no próximo build Web que o login continua passando (critério 3).
