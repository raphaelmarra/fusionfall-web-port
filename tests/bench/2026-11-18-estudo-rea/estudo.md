# Estudo — como outros portaram jogos Unity antigos para o navegador (2026-11-18)

Subagente de pesquisa, só leitura, sem instalar nada; achados [SÓ DOC] (documentação lida, nada testado).

- Nenhum porte público de FusionFall, nenhum emulador do Unity Web Player, nenhum relato de porte com comparação de capturas por engenharia reversa. É lacuna de busca, não prova de inexistência.
- Fog do Unity 5+: shader escrito à mão precisa de `multi_compile_fog` e das macros de fog. Medido aqui: os 29 shaders com HLSL têm; os 144 de função fixa recebem fog do motor. Pista descartada.
- Função fixa perde TexGen e matrizes de UV no Unity 5: conferir os shaders originais que usam TexGen (pendente).
- Lightmap dLDR: fator 2 em Gamma; o original só tem lightmap no terreno e já usa o shader original.
- Espaço de cor: o 2.5 era Gamma; o projeto está em Gamma (`m_ActiveColorSpace: 0`).
- AssetRipper (Unity 3.5+) e uTinyRipper (parado) não substituem o nosso leitor.
- Referência visual do original: só por VM com navegador antigo ou por capturas do RM.
- Comparação de capturas: cena determinística, passo fixo, diff tolerante, por região.
- Skills do catálogo (SearchSkills com unity, webgl, shader, lightmap): nenhuma encontrada.
