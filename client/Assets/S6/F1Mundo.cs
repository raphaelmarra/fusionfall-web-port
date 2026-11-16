// Fase 1: do login até dentro do mundo (shard), com a rede e as estruturas originais.
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

public class F1Mundo : MonoBehaviour
{
    public string servidor = "127.0.0.1";
    public int portaLogin = 23100;
    string login, nome1, nome2;
    long pcUid;
    int aposChaveNova;
    bool noShard;
    static readonly System.Collections.Generic.Dictionary<uint, string> nomes =
        typeof(csDefines).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.FieldType == typeof(uint) && f.Name.StartsWith("P_"))
            .GroupBy(f => (uint)f.GetValue(null)).ToDictionary(g => g.Key, g => g.First().Name);

    static string Letras(int n) { var sb = new StringBuilder(); for (int i = 0; i < n; i++) sb.Append((char)('a' + Random.Range(0, 26))); return sb.ToString(); }

    void Envia(object estrutura, uint tipo)
    {
        var d = new csSocketData();
        d.InitPacket(Marshal.SizeOf(estrutura.GetType()), (int)tipo);
        d.SetStruct(estrutura, 0);
        csSocketManager.Send(d);
        Debug.Log("[F1] → " + nomes[tipo]);
    }

    void Start()
    {
        login = "f1" + Random.Range(100000, 999999);
        nome1 = "Teste" + Letras(4); nome2 = "Web" + Letras(4);
        csSocketManager.Connect(servidor, portaLogin);
        Envia(new sP_CL2LS_REQ_LOGIN { szID = login, szPassword = "t" + System.Guid.NewGuid().ToString("N").Substring(0, 15), iLoginType = 1 }, csDefines.P_CL2LS_REQ_LOGIN);
    }

    void Update()
    {
        csSocketManager.Update();
        csSocketData p;
        while ((p = csSocketManager.GetPacket()) != null)
        {
            csSocketManager.Decrypt_Data(p.m_PacketData, (int)p.m_iPacketSize);
            uint tipo = p.GetPacketType();
            string n = nomes.TryGetValue(tipo, out string s) ? s : "DESCONHECIDO 0x" + tipo.ToString("x8");
            if (tipo == csDefines.P_LS2CL_REP_LOGIN_SUCC)
            {
                var r = p.GetStructT<sP_LS2CL_REP_LOGIN_SUCC>(0);
                csSocketManager.EKey = csSocketManager.Creat_64Bit_Key(r.uiSvrTime, r.iCharCount + 1, r.iSlotNum + 1);
                csSocketManager.FEKey = csSocketManager.Creat_64Bit_Key(csSocketManager.Get_DefaultKey(), 0, 1);
                Debug.Log($"[F1] ← LOGIN_SUCC ({(r.szID == login ? "szID igual" : "szID DIFERENTE")})");
                Envia(new sP_CL2LS_REQ_SAVE_CHAR_NAME { iSlotNum = 1, iGender = 1, szFirstName = nome1, szLastName = nome2 }, csDefines.P_CL2LS_REQ_SAVE_CHAR_NAME);
            }
            else if (tipo == csDefines.P_LS2CL_REP_SAVE_CHAR_NAME_SUCC)
            {
                var r = p.GetStructT<sP_LS2CL_REP_SAVE_CHAR_NAME_SUCC>(0);
                pcUid = r.iPC_UID;
                Debug.Log($"[F1] ← SAVE_CHAR_NAME_SUCC: iPC_UID {pcUid}, nome {r.szFirstName} {r.szLastName}");
                var estilo = new sPCStyle { iPC_UID = pcUid, iNameCheck = 1, szFirstName = nome1, szLastName = nome2, iGender = 1, iFaceStyle = 1, iHairStyle = 1, iHairColor = 1, iSkinColor = 1, iEyeColor = 1, iHeight = 0, iBody = 0, iClass = 0 };
                Envia(new sP_CL2LS_REQ_CHAR_CREATE { PCStyle = estilo, sOn_Item = new sOnItem { iEquipUBID = 18, iEquipLBID = 13, iEquipFootID = 3 } }, csDefines.P_CL2LS_REQ_CHAR_CREATE);
            }
            else if (tipo == csDefines.P_LS2CL_REP_CHAR_CREATE_SUCC)
            {
                Debug.Log("[F1] ← CHAR_CREATE_SUCC");
                Envia(new sP_CL2LS_REQ_SAVE_CHAR_TUTOR { iPC_UID = pcUid, iTutorialFlag = 1 }, csDefines.P_CL2LS_REQ_SAVE_CHAR_TUTOR);
                Envia(new sP_CL2LS_REQ_CHAR_SELECT { iPC_UID = pcUid }, csDefines.P_CL2LS_REQ_CHAR_SELECT);
            }
            else if (tipo == csDefines.P_LS2CL_REP_SHARD_SELECT_SUCC)
            {
                var r = p.GetStructT<sP_LS2CL_REP_SHARD_SELECT_SUCC>(0);
                string ip = Encoding.ASCII.GetString(r.g_FE_ServerIP).TrimEnd('\0');
                Debug.Log($"[F1] ← SHARD_SELECT_SUCC: shard {ip}:{r.g_FE_ServerPort}, chave de série recebida");
                noShard = true;
                csSocketManager.Connect(ip, r.g_FE_ServerPort);   // como o original: uma conexão por vez, chave padrão
                Envia(new sP_CL2FE_REQ_PC_ENTER { szID = login, iTempValue = 0, iEnterSerialKey = r.iEnterSerialKey }, csDefines.P_CL2FE_REQ_PC_ENTER);
            }
            else if (tipo == csDefines.P_FE2CL_REP_PC_ENTER_SUCC)
            {
                var r = p.GetStructT<sP_FE2CL_REP_PC_ENTER_SUCC>(0);
                Debug.Log($"[F1] ← PC_ENTER_SUCC: iID {r.iID}, posição ({r.PCLoadData2CL.iX}, {r.PCLoadData2CL.iY}, {r.PCLoadData2CL.iZ}), nome {r.PCLoadData2CL.PCStyle.szFirstName} {r.PCLoadData2CL.PCStyle.szLastName}");
                csSocketManager.EKey = csSocketManager.Creat_64Bit_Key(r.uiSvrTime, r.iID + 1, r.PCLoadData2CL.iFusionMatter + 1);
                aposChaveNova = 0;
            }
            else
            {
                if (noShard && csSocketManager.EKey != csSocketManager.Get_DefaultKey()) aposChaveNova++;
                Debug.Log($"[F1] ← {n} ({p.m_iPacketSize} bytes)" + (aposChaveNova == 5 ? " — 5 pacotes depois da chave nova: PASSOU" : ""));
            }
        }
    }
}
