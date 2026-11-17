"""Marca na lista de portabilidade os pacotes que o M1 provou, pelo mesmo mecanismo do commit adc31b3:
estado "provado" e "evidencia" no docs/paridade/checklist.json, que o scripts/gerar-checklist.py preserva.
Falha se um id não existe ou se o estado atual não é "pendente" nem já o mesmo "provado".
Uso: python3 -I tests/bench/2026-11-17-l03-ferramentas/marca_m1.py"""
import json
import os
import sys

RAIZ = os.path.dirname(os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))))
CAMINHO = os.path.join(RAIZ, "docs/paridade/checklist.json")
M1 = "tests/bench/2026-11-17-m1-mundo/resultados.md"

PROVAS = {
    "pacote:P_CL2FE_REQ_PC_LOADING_COMPLETE":
        f"M1 (2026-11-17): log do servidor mostra P_CL2FE_REQ_PC_LOADING_COMPLETE depois do PC_ENTER, critério 2; {M1}",
    "pacote:P_CL2FE_REQ_PC_MOVE":
        f"M1 (2026-11-17): log do servidor mostra P_CL2FE_REQ_PC_MOVE com o avatar andando pelo teclado, critério 5; {M1}",
    "pacote:P_CL2FE_REQ_PC_STOP":
        f"M1 (2026-11-17): log do servidor mostra PC_STOP depois do PC_MOVE, critério 5; {M1}",
    "pacote:P_FE2CL_REP_PC_LOADING_COMPLETE_SUCC":
        "M1 (2026-11-17), inferido pelo código: o servidor sempre responde ao LOADING_COMPLETE (PlayerManager.cpp:371); "
        "o cliente só envia PC_MOVE com IsReadyForPlay() verdadeiro (cnAvatarThirdPersonMove.cs:816-820, MovePacket na 1028), "
        "e o bDongReadySucc vira verdadeiro só nesta resposta (GameFrame.cs:4641) ou no WARP_USE_NPC_FAIL (2628), "
        "que o M1 não usou; o servidor recebeu PC_MOVE, critério 5. A outra origem da resposta, o cnVirtualServer "
        "(cnVirtualServer.cs:666), fica excluída: com bVirtualServer ligado o cliente não manda nada ao servidor real "
        "(cnNetworkManager.ReceiveSendPacket), e o servidor real recebeu LOADING_COMPLETE e PC_MOVE "
        f"(arquivos do decompilado); {M1}",
}


def main():
    doc = json.load(open(CAMINHO, encoding="utf-8"))
    por_id = {i["id"]: i for i in doc["itens"]}
    faltam = [k for k in PROVAS if k not in por_id]
    if faltam:
        sys.exit(f"ids ausentes na lista: {faltam}")
    for k, ev in PROVAS.items():
        item = por_id[k]
        if item["estado"] not in ("pendente", "provado"):
            sys.exit(f"{k}: estado inesperado {item['estado']}")
        antes = item["estado"]
        item["estado"], item["evidencia"] = "provado", ev
        print(f"{k}: {antes} -> provado")
    json.dump(doc, open(CAMINHO, "w", encoding="utf-8"), ensure_ascii=False, indent=1)


if __name__ == "__main__":
    main()
