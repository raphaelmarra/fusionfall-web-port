# L01 — robô de navegador sem instalação (portão P3)

Escrito antes da primeira rodada. Contrato: `docs/CONTRATO.md`, pacote L01 (tipo D, item B38). Portão: P3.

## Objetivo

Um robô (`robo/robo.mjs`) abre o build no Chrome do sistema em modo headless. O robô controla o Chrome pelo protocolo DevTools (CDP) com o WebSocket nativo do Node 24. O robô não usa npm e não instala nada.

## Estudo (leitura já feita, com a fonte)

1. **Página do build:** `http://127.0.0.1:23305/?auto=1`. O canvas tem 1024x768 em CSS e fica centrado. A página grava `window.ffUnity` quando o Unity termina de carregar.
2. **Login automático:** `autologin.js` envia `SetTEGid`, `SetAuthid` e `DoAuth`. Depois do `LOGIN_SUCC`, a página chama `Play` a cada 3 s até abrir o shard (porta 23201). A página conta cada mensagem distinta do console em `window.ffLog` (chave `tipo:texto`, valor `{tipo, n, texto, t}`).
3. **Log do servidor:** cada pacote recebido gera a linha `OpenFusion: received P_<NOME> (<número>)`. A entrada gera `(GM) <nome> [1] has joined!` e a linha `N players`. O fim do carregamento gera `received P_CL2FE_REQ_PC_LOADING_COMPLETE`.
4. **Tempo:** no M1, a conexão ao shard abriu aos 44,5 s. Houve uma travada de uns 36 s. O tempo-limite padrão do robô é 240 s.
5. **Conta única:** um segundo login com a mesma conta derruba o primeiro. O robô recusa a rodada se a última linha `N players` do log não for 0.

## Desenho

- Abre o Chrome com perfil temporário na pasta de rascunho, janela 1020x638 e `--mute-audio`.
- Liga Runtime, Log e Page em `about:blank`, injeta o medidor de quadros e só depois navega.
- Espera pelo log do servidor (lido no Node) e pelos eventos do CDP. Não depende de `Runtime.evaluate` durante a carga.
- Grava os eventos brutos em JSONL. O agrupamento é uma função pura sobre esses eventos.
- "Erro novo" é uma chave normalizada (dígitos e hexadecimais trocados) ausente no relatório-base. Aumento de contagem não é erro novo.
- Fecha com `Browser.close`, espera a saída e só então mata o próprio pid. Apaga só o próprio perfil.

## Variável única por rodada (WebGL em headless)

Baseline congelado: `--headless=new` sem flag de GPU. No máximo 3 rodadas da sonda, uma flag por vez: padrão, `--use-angle=metal`, `--enable-unsafe-swiftshader`. O relatório grava o `UNMASKED_RENDERER_WEBGL`, porque o FPS do SwiftShader não se compara com o FPS do Metal.

## Pronto quando (todos passam)

1. `node robo/robo.mjs --ajuda` lista os argumentos. Nenhum pacote npm é usado.
2. A rodada contra o build atual chega ao mundo: o trecho novo do log do servidor tem `P_CL2FE_REQ_PC_LOADING_COMPLETE` dentro do tempo-limite.
3. A captura fica gravada e não é preta: no retângulo do canvas visível, mais de 5% dos pixels têm luminância acima de 16 e há mais de 50 cores distintas.
4. O relatório JSON e o `resumo.txt` têm: erros do console agrupados com contagem, avisos agrupados, pacotes do servidor com contagem (`P_CL2LS_` e `P_CL2FE_` separados), FPS mediano, travadas (quadro acima de 100 ms) e a lista de capturas.
5. A contagem de pacotes do robô bate com uma contagem independente (`tail -c` a partir do mesmo deslocamento e `grep -c`).
6. **Prova de estabilidade do portão:** duas rodadas seguidas no mesmo build, a segunda com `--base` na primeira, dão 0 erro novo. Se não derem, o robô mostra quais grupos variam, e a normalização é corrigida antes do "pronto".
7. **Prova de sensibilidade:** uma base com um grupo de erro removido acusa exatamente esse grupo como novo (modo `--comparar`, sem abrir o navegador).
8. No fim, nenhum processo usa o perfil do robô (`pgrep -f` no caminho do perfil) e a pasta do perfil não existe mais.
9. Os serviços continuam escutando depois das rodadas: 23305, 23100, 23101, 23200, 23201.
10. O valor de `FF_SENHA` aparece 0 vezes na pasta de saída (contagem sem imprimir o valor).

## Fora do escopo

Corrigir erros do jogo, mudar o build, o servidor ou `client/`. Servidor HTTP (L02). Pedidos HTTP com status (P2).
