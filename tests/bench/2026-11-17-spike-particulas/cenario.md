# Spike — conversor de partículas legadas para ParticleSystem

Escrito antes da execução. Componente determinístico, N = 1.

## Estudo (medido)

- 682 sistemas legados, quase todos no `Effects.resourceFile`. Cada um tem um `EllipsoidParticleEmitter` (15), um `ParticleAnimator` (12) e um `ParticleRenderer` (26).
- Os campos foram lidos no typetree. O mapeamento para o Unity 6 é:
  - **emissor:** tamanho, energia (vida) e emissão mínima e máxima; velocidades local, global e aleatória; espaço do mundo; disparo único; elipsoide e alcance mínimo;
  - **animador:** 5 cores, crescimento, força, força aleatória, amortecimento, rotação e autodestruição;
  - **renderizador:** materiais, modo de esticar, escalas de comprimento e de velocidade, tamanho máximo e UV animado em tiles.
- O código do jogo usa os componentes antigos em 4 arquivos: procura por tipo, `Emit(posição, velocidade, tamanho, energia, cor)`, `minEnergy` e `maxEnergy`, e as curvas e tiles do renderizador. Os componentes de compatibilidade mantêm esses nomes e repassam os comandos ao `ParticleSystem`.

## Amostra do spike

Os 3 primeiros prefabs de efeito com partículas do `Effects.resourceFile`, convertidos pelo conversor geral.

## Passa quando

1. Cada prefab convertido tem um `ParticleSystem` para cada emissor legado do original, na mesma contagem.
2. Os valores conferem com o original em cada sistema: a vida mínima e máxima, a taxa mínima e máxima, as 5 cores do gradiente (quando o original anima a cor) e a escala da forma igual ao elipsoide.
3. Simulado por 1 segundo no editor, cada sistema com `emit` ligado e sem disparo único tem partículas vivas.
4. Os componentes de compatibilidade existem no mesmo objeto, e `Emit(posição, velocidade, tamanho, energia, cor)` cria uma partícula.
5. Nenhuma exceção.
