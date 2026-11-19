// csSocket do cliente original, reescrito sobre ITransporte (Fase 1, passo 1).
// O original herdava de TcpClient; o navegador não abre TCP. Ficam iguais ao original:
// a interface pública usada pelo csSocketManager, a cifra no envio, o prefixo de tamanho,
// a remontagem dos pacotes no laço principal e o tratamento de queda de conexão.
// A versão decompilada original está no git (commit 10def0e) e em derived/.../decompilado/.
using System;
using System.Net;
using UnityEngine;

public class csSocket
{
    protected static readonly int packetBuffSize = 4096;

    protected static readonly int readDataBuffSize = 8192;

    protected static readonly int typeSkip = 4;

    public byte[] m_ReadDataBuffer = new byte[readDataBuffSize];

    private readonly byte[] myReadBuffer = new byte[packetBuffSize];

    private readonly byte[] CopyTemp = new byte[readDataBuffSize];

    private int curReadBuffsize;

    private ITransporte transporte;

    private static uint ultimoTipoEnviado;

    public bool Active => transporte != null && transporte.Aberto;

    public void Connect(IPEndPoint destino)
    {
        transporte = Transporte.Cria();
        transporte.Conecta(destino.Address.ToString(), destino.Port);
    }

    public void Close()
    {
        transporte?.Fecha();
        transporte = null;
        curReadBuffsize = 0;
    }

    public void CloseSocket() => Close();

    public void Send(csSocketData p)
    {
        if (p == null)
        {
            Logger.Log("SocketData Null");
            return;
        }
        int num = (int)(p.m_iPacketSize + typeSkip);
        // Trava (2026-11-19, diagnóstico do «Network Close»): o servidor recebia um pacote com tipo ilegível e fechava a
        // conexão. Pacote do cliente válido tem tipo 0x12xxxxxx (login) ou 0x13xxxxxx (shard). Se o tipo vier fora disso
        // (pacote estragado ou já cifrado), não envia e registra no console. A cifra é por pacote: pular um não afeta os outros.
        uint tipoClaro = p.m_iPacketSize >= 4 ? BitConverter.ToUInt32(p.m_PacketData, 0) : 0u;
        uint grupo = tipoClaro >> 24;
        if ((grupo != 0x12 && grupo != 0x13) || (tipoClaro & 0xFFFFFF) > 0x400)
        {
            Debug.LogWarning($"[csSocket] pacote estragado não enviado: tipo 0x{tipoClaro:x8}, tamanho {p.m_iPacketSize}, anterior 0x{ultimoTipoEnviado:x8}");
            return;
        }
        ultimoTipoEnviado = tipoClaro;
        csSocketManager.Encrypt_Data(p.m_PacketData, (int)p.m_iPacketSize);
        byte[] array = new byte[num];
        Buffer.BlockCopy(BitConverter.GetBytes(p.m_iPacketSize), 0, array, 0, typeSkip);
        Array.Copy(p.m_PacketData, 0L, array, typeSkip, p.m_iPacketSize);
        if (csSocketManager.bConnetOut || transporte == null)
        {
            return;
        }
        try
        {
            transporte.Envia(array, num);
        }
        catch (Exception)
        {
            Queda();
        }
    }

    public csSocketData Read()
    {
        return null;
    }

    public void Update()
    {
        if (transporte == null || csSocketManager.bConnetOut)
        {
            return;
        }
        try
        {
            if (transporte.Falhou)
            {
                Queda();
                return;
            }
            int lidos;
            while (packetBuffSize + curReadBuffsize < readDataBuffSize && (lidos = transporte.Le(myReadBuffer, 0, packetBuffSize)) > 0)
            {
                Array.Copy(myReadBuffer, 0, m_ReadDataBuffer, curReadBuffsize, lidos);
                curReadBuffsize += lidos;
            }
            // Remontagem igual à do original: [u32 tamanho][tamanho bytes] por pacote.
            while (curReadBuffsize > 8)
            {
                uint num = BitConverter.ToUInt32(m_ReadDataBuffer, 0);
                if (curReadBuffsize < num + typeSkip)
                {
                    break;
                }
                csSocketData socketData = csSocketManager.GetSocketData();
                socketData.m_iPacketSize = num;
                Array.Copy(m_ReadDataBuffer, typeSkip, socketData.m_PacketData, 0L, num);
                uint resto = (uint)(curReadBuffsize - (num + typeSkip));
                if (resto != 0)
                {
                    m_ReadDataBuffer.CopyTo(CopyTemp, 0);
                    Array.Copy(CopyTemp, num + typeSkip, m_ReadDataBuffer, 0L, resto);
                }
                curReadBuffsize = (int)resto;
            }
        }
        catch (Exception)
        {
            Queda();
        }
    }

    // Queda de conexão: mesma reação do original (evento 18 e caixa de mensagem 216).
    private void Queda()
    {
        csSocketManager.bConnetOut = true;
        try
        {
            cnEvent cnEvent2 = new cnEvent(18, 0);
            cnEvent.SendEvent(cnEvent2, eManager.Frame);
            GameObject pMode = (GameObject)cnEvent2[0];
            cnSystemMessageManager.SendSystemMessageBox(pMode, 216, "", "", (string[])null);
        }
        catch (Exception e)
        {
            Debug.LogWarning("[csSocket] queda de conexão sem a interface do jogo: " + e.Message);
        }
    }

    public void Start()
    {
    }
}
