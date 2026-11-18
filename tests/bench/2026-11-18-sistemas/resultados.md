# Sistemas do jogo no navegador — provas do robô (2026-11-18)

Build: `derived/webgl-rm` (porta 23311), perfil zona livre, servidor OpenFusion local intacto.
Comando: `node robo/robo.mjs --saida tests/bench/2026-11-18-sistemas/gm2 --log-servidor run/infra/openfusion.log --acoes tests/bench/2026-11-18-sistemas/acoes-gm2.json --url 'http://127.0.0.1:23311/?auto=1'`

| Sistema | Prova | Resultado |
|---|---|---|
| Comando de GM `/warp` | servidor recebe `P_CL2FE_REQ_PC_GOTO`; tiles 11_01, 12_01, 13_02 carregam | passou |
| Nano: aquisição | `/nano 2` → servidor recebe `P_CL2FE_REQ_PC_GIVE_NANO`; cena "You have acquired Buttercup" com 3 poderes | passou |
| Nano: escolha de poder | clique em SELECT → servidor recebe `P_CL2FE_REQ_NANO_TUNE` | passou |
| Invocação de monstro | `/summon 1 3` → servidor recebe `P_CL2FE_REQ_NPC_SUMMON` | passou no protocolo; modelo invisível (Mob/fusion_eduardo.kfm fora do perfil zona livre) |
| Combate e morte | servidor recebe `PC_COMBAT_BEGIN`/`END`; personagem derrotado, animação de queda, efeito cinza, janela "You have been defeated" com Resurrect 'Em | passou |
| Aviso de e-mail | servidor recebe `P_CL2FE_REQ_PC_EMAIL_UPDATE_CHECK` | passou |
| Item `/itemN 0 2 0` | servidor não recebeu `GIVE_ITEM` | aberto |
| Console | 0 erros (gm1); 9 erros (gm2), todos de assets do monstro fora do perfil | aberto até o perfil completo |
