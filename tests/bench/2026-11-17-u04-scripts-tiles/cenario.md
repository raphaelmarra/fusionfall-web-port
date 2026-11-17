# U04 — scripts nos tiles (cenário)

Pacote U04 de `docs/CONTRATO.md`. Itens: A05–A12. Tipo: determinístico. Portão: P1.

## Spike (só leitura do projeto; nada é gravado)

`SpikeScriptsTile.Roda` monta 3 tiles (Map_12_03, Map_05_05, Map_01_01) com `LigarScripts = true`, resolve as referências pendentes e mede:

1. scripts anexados por classe contra o original;
2. scripts sem classe, não anexados e campos sem conversão (contadores do conversor);
3. referências de objeto dos scripts: nulas, dentro do tile, **fora do tile** (objeto criado fora da raiz, que o prefab perderia ao salvar) e assets;
4. exceções e erros no console durante a montagem.

**Regra de decisão:** se as referências fora do tile = 0, o caminho é ligar os scripts e resolver as pendências no `ConverteTiles`. Se > 0, o spike classifica os alvos (arquivo de origem e tipo) e o U04 desenha como guardar esses alvos antes da escala.

## Critérios de pronto do pacote

| # | Critério | Prova |
|---|---|---|
| 1 | Scripts por classe iguais ao original nos 170 tiles (divergência de scripts = 0) | `auditoria-resumo.txt` |
| 2 | Nenhuma referência de script fica nula onde o original não é nulo | métrica nova da auditoria (referências de objeto dos scripts) |
| 3 | As outras métricas continuam em 0 e duas rodadas seguidas são iguais | `diff` das auditorias |
| 4 | Sem exceção na conversão | `fases.tsv` e log |
