# Resultados — spike do conversor de partículas

Três rodadas, o limite da regra 13.

## Veredito por critério

| # | Critério | Resultado |
|---|---|---|
| 1 | Um `ParticleSystem` por emissor legado | PASSOU: 8 de 8 |
| 2 | Vida, taxa, forma e gradiente iguais ao original | PASSOU: 8 de 8, sem divergência. A comparação usa os valores lidos direto do arquivo original, sem passar pelo conversor |
| 3 | Partículas vivas após 1 s de simulação | NÃO MEDIDO: os 8 emissores da amostra nascem desligados (`m_Emit` falso), porque o código do jogo os liga |
| 4 | Componentes de compatibilidade e `Emit` manual | PARCIAL: os componentes existem. O `Emit(posição, velocidade, tamanho, energia, cor)` não criou partícula no editor fora do modo de jogo, nem com um passo de simulação |
| 5 | Nenhuma exceção | PASSOU |

## O que as rodadas mostraram

1. **Rodada 1:** 0 efeitos achados. A hipótese estava errada: os 675 emissores não ficam na hierarquia dos efeitos do índice. Cada emissor é uma raiz própria (`PS[n]`), e os efeitos `ES[n]` apontam para ele por campo de script. O conversor chega a eles por essas referências.
2. **Rodada 2:** a contagem e os valores passaram em 3 de 3. O `Emit` manual ficou em 0.
3. **Rodada 3:** com 8 emissores e um passo de simulação depois do `Emit`, o resultado foi o mesmo.

## Conclusão

A conversão dos dados está provada. O comportamento em execução (`emit` ligado pelo código e `Emit` manual) precisa de prova com o jogo rodando no navegador, que é o ambiente real. Isso entra no comando único, que já mede os erros da página.
