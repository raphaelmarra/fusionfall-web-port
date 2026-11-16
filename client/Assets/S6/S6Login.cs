// S6b: login no OpenFusion usando a rede e as estruturas do cliente original (csSocketManager,
// csSocketData, sP_*), pelo transporte do build (WebSocket no navegador, TCP no editor).
// Repete os passos do CnLoginMode original: monta REQ_LOGIN, lê LOGIN_SUCC, troca as chaves
// com Creat_64Bit_Key e responde ao LIVE_CHECK. Resultado no console (Debug.Log).
using System.Runtime.InteropServices;
using UnityEngine;

public class S6Login : MonoBehaviour
{
    public string servidor = "127.0.0.1";
    public int portaLogin = 23100;
    string login;
    int respostas;

    void Start()
    {
        // conta de teste nova a cada execução; o servidor local cria a conta no primeiro login
        login = "s6b" + Random.Range(100000, 999999);
        string senha = "t" + System.Guid.NewGuid().ToString("N").Substring(0, 15);
        csSocketManager.Connect(servidor, portaLogin);
        var pedido = new sP_CL2LS_REQ_LOGIN { szID = login, szPassword = senha, iLoginType = 1, iClientVerC = 0 };
        var dados = new csSocketData();
        dados.InitPacket(Marshal.SizeOf(typeof(sP_CL2LS_REQ_LOGIN)), (int)csDefines.P_CL2LS_REQ_LOGIN);
        dados.SetStruct(pedido, 0);
        csSocketManager.Send(dados);
        Debug.Log($"[S6b] REQ_LOGIN enviado ({Marshal.SizeOf(typeof(sP_CL2LS_REQ_LOGIN))} bytes), conta com {login.Length} caracteres");
    }

    void Update()
    {
        csSocketManager.Update();
        csSocketData p;
        while ((p = csSocketManager.GetPacket()) != null)
        {
            csSocketManager.Decrypt_Data(p.m_PacketData, (int)p.m_iPacketSize);
            uint tipo = p.GetPacketType();
            if (tipo == csDefines.P_LS2CL_REP_LOGIN_SUCC)
            {
                var r = p.GetStructT<sP_LS2CL_REP_LOGIN_SUCC>(0);
                Debug.Log($"[S6b] LOGIN_SUCC: szID {(r.szID == login ? "igual" : "DIFERENTE")} ao enviado; personagens {r.iCharCount}; uiSvrTime {r.uiSvrTime}");
                csSocketManager.EKey = csSocketManager.Creat_64Bit_Key(r.uiSvrTime, r.iCharCount + 1, r.iSlotNum + 1);
                csSocketManager.FEKey = csSocketManager.Creat_64Bit_Key(csSocketManager.Get_DefaultKey(), 0, 1);
            }
            else if (tipo == csDefines.P_LS2CL_REP_LOGIN_FAIL)
            {
                Debug.Log("[S6b] LOGIN_FAIL");
            }
            else if (tipo == csDefines.P_LS2CL_REQ_LIVE_CHECK)
            {
                var resposta = new csSocketData();
                resposta.InitPacket(Marshal.SizeOf(typeof(sP_CL2LS_REP_LIVE_CHECK)), (int)csDefines.P_CL2LS_REP_LIVE_CHECK);
                resposta.SetStruct(new sP_CL2LS_REP_LIVE_CHECK(), 0);
                csSocketManager.Send(resposta);
                respostas++;
                Debug.Log($"[S6b] LIVE_CHECK decifrado com a chave nova; resposta {respostas} enviada" + (respostas == 1 ? " — PASSOU" : ""));
            }
            else
            {
                Debug.Log($"[S6b] pacote 0x{tipo:x8} ({p.m_iPacketSize} bytes)");
            }
        }
    }
}
