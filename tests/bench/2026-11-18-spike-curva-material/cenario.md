# Spike: curva de material na animação legada do Unity 6

Pergunta: qual ligação faz a animação legada aplicar uma curva de propriedade de material (m_FloatCurves do 2.5, classe 21)?

Passa quando: uma ligação dá `_Color.r = 0.25` no bloco de propriedades do renderer depois de `SampleAnimation`.
Falha quando: nenhuma ligação muda a cor. Nesse caso, as curvas de material precisam de um componente de compatibilidade em execução.

Comando: `Unity -batchmode -projectPath client -executeMethod SpikeCurvaMaterial.Roda`.
