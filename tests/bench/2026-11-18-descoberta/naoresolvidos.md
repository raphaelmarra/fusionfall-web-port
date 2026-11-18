# Não resolvidos do conversor — o que é perda real (2026-11-18)

Medido nos 384 arquivos originais com UnityPy. A saída está em `naoresolvidos-analisa.txt`.

## Não é perda

- **«textura não resolvida: 4054»:** são PPtr de textura nulos (PathID 0) no próprio original. Com a regra de contagem do conversor, a conta dá exatamente 4054. Nenhum PPtr de material aponta para os recursos padrão do Unity nem para objeto ausente.
- **«malha não resolvida»:** 13 das 14 são MeshFilter nulos no original, nos sistemas `PS[n]` do Effects.
- **«pele sem malha: 4»:** são SkinnedMeshRenderer nulos no original, nos avatares `m`, `w`, `m_avatar` e `w_avatar` do CharacterSelection.

## Perda real

1. **Plane do Tutorial:** aponta para `unity default resources` (PathID 10209), e o arquivo de recursos padrão do player 2.5 não existe no projeto. O objeto fica sem malha.
2. **Rotação de textura:** o conversor ignora 150 curvas `_MainTex.rotation` com valor e 10 rotações estáticas (`m_Rotation` e `m_Pivot` do `UnityTexEnv`). As texturas que giram ficam paradas.
3. **`_FatFactor` do clipe `shape`:** o corpo não muda de forma na criação de personagem.
4. **GUISkin de `main.unity3d`:** 537 fundos apontam para os recursos padrão (PathID 11001 a 11026). Os sliders e as scrollbars podem ficar sem fundo.

## Melhoria de diagnóstico

O `Loja.Resolve` não diz o motivo da falha. A correção é separar «PPtr nulo» de «externo fora do índice» e de «objeto ausente».
