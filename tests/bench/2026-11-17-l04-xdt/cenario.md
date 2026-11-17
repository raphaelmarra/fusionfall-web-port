# L04 — tabelas xdt conferidas campo a campo

Escrito antes do script. Contrato: `docs/CONTRATO.md`, pacote L04 (trilha L, tipo D). Item: P13 (`tests/bench/2026-11-17-inventario/personagens.md`): "linhas conferem com o xdt.json do servidor; campos não conferidos".

## Fontes

- **Convertido:** `client/Assets/Convertido/PorCaminho/TableData.resourceFile/xdtdatas.asset.asset` (YAML do Unity, 787.013 linhas, `XdtTableScript`).
- **Servidor:** `vendor/OpenFusion/tdata/xdt.json`. O build sem `ACADEMY` usa esse arquivo (`settings.cpp:58`). A cópia em `run/openfusion/tdata/xdt.json` é igual byte a byte.
- Não há PyYAML instalado. O script tem um leitor próprio do subconjunto de YAML que o Unity grava. Nada é instalado.

## Método

1. O leitor lê todo escalar como texto. O tipo do lado JSON decide a conversão: inteiro, float, texto, booleano ou lista.
2. Lista de inteiros: o Unity grava em hexadecimal. A largura é `len(hex) / 2 / len(lista)` e precisa dar 4. A decodificação é little-endian, com sinal.
3. Float: iguais quando o float32 dos dois lados coincide. Diferença só dentro de tolerância conta à parte.
4. Texto: diferença classificada (espaço no fim, `\r\n`, codificação trocada, outra). Nada é normalizado em silêncio.
5. Linhas casam por índice. Campos casam por nome exato. Sobra de linha ou de campo conta como ausente, em separado para cada lado.
6. Metadados do objeto (`m_GameObject`, `m_Enabled`, `m_Script`, `m_Name`) ficam fora: o JSON e o YAML usam formas diferentes de referência.

## Pronto quando

1. O script roda com `python3 -I tools/varredura/xdt_confere.py` e grava a saída em `tests/bench/2026-11-17-l04-xdt/`.
2. **Fechamento por tabela:** o número de folhas do JSON, contado por uma caminhada independente, é igual a iguais + diferentes + ausentes no convertido.
3. **Prova do leitor:** a lista de inteiros `m_iCSUEnemyID` da missão 1 decodifica como `[2676, 0, 0]`. As diferenças de texto saem separadas pela forma no YAML (simples, aspas simples, aspas duplas, multilinha). Se quase todas forem multilinha, o defeito é do leitor e é corrigido antes do relato.
4. A saída mostra, por tabela: iguais, diferentes, ausentes no convertido e ausentes no JSON, com exemplos de cada tipo de diferença.
