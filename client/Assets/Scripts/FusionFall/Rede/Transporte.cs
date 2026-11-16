// Transporte do csSocket: TCP no editor e no desktop; WebSocket (plugin JS) no build Web.
// O jogo original usava TcpClient com leitura no laço principal; o navegador não abre TCP.
using System;
using System.Net.Sockets;
using System.Runtime.InteropServices;

public interface ITransporte
{
    bool Aberto { get; }
    bool Falhou { get; }
    void Conecta(string host, int porta);
    void Envia(byte[] dados, int n);
    int Le(byte[] destino, int deslocamento, int max);   // não bloqueia; devolve 0 sem dados
    void Fecha();
}

public static class Transporte
{
    public static ITransporte Cria()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        return new TransporteWebSocket();
#else
        return new TransporteTcp();
#endif
    }
}

public sealed class TransporteTcp : ITransporte
{
    TcpClient tcp;
    NetworkStream fluxo;
    bool falhou;
    public bool Aberto => tcp != null && tcp.Connected;
    public bool Falhou => falhou;

    public void Conecta(string host, int porta)
    {
        tcp = new TcpClient { NoDelay = true };
        tcp.Connect(host, porta);
        fluxo = tcp.GetStream();
    }

    public void Envia(byte[] dados, int n)
    {
        try { fluxo.Write(dados, 0, n); } catch (Exception) { falhou = true; throw; }
    }

    public int Le(byte[] destino, int deslocamento, int max)
    {
        if (fluxo == null || !fluxo.DataAvailable) return 0;
        try { return fluxo.Read(destino, deslocamento, max); } catch (Exception) { falhou = true; throw; }
    }

    public void Fecha() { try { tcp?.Close(); } catch (Exception) { } }
}

public sealed class TransporteWebSocket : ITransporte
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] static extern int FFWS_Abre(int portaTcp);
    [DllImport("__Internal")] static extern int FFWS_Envia(int id, byte[] dados, int n);
    [DllImport("__Internal")] static extern int FFWS_Le(int id, IntPtr destino, int max);
    [DllImport("__Internal")] static extern int FFWS_Estado(int id);
    [DllImport("__Internal")] static extern void FFWS_Fecha(int id);
#else
    static int FFWS_Abre(int p) => throw new PlatformNotSupportedException();
    static int FFWS_Envia(int id, byte[] d, int n) => 0;
    static int FFWS_Le(int id, IntPtr d, int m) => 0;
    static int FFWS_Estado(int id) => 3;
    static void FFWS_Fecha(int id) { }
#endif
    int id;
    public bool Aberto => id != 0 && FFWS_Estado(id) <= 1;   // conectando conta como aberto: o plugin guarda os envios
    public bool Falhou => id != 0 && FFWS_Estado(id) >= 2;

    public void Conecta(string host, int porta) { id = FFWS_Abre(porta); }   // o host é sempre o da página (regra no plugin)

    public void Envia(byte[] dados, int n) { if (FFWS_Envia(id, dados, n) != n) throw new Exception("WebSocket fechado"); }

    public int Le(byte[] destino, int deslocamento, int max)
    {
        GCHandle h = GCHandle.Alloc(destino, GCHandleType.Pinned);
        try { return FFWS_Le(id, h.AddrOfPinnedObject() + deslocamento, max); }
        finally { h.Free(); }
    }

    public void Fecha() { if (id != 0) FFWS_Fecha(id); id = 0; }
}
