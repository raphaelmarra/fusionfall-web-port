// Cultura invariante no início do jogo (docs/RISCOS-DO-PORTE.md, R14 e R19). No navegador, o .NET pode
// adotar a cultura do sistema (ex.: pt-BR), e então float.Parse("1.5") vira 15 e ToString troca o ponto
// pela vírgula. O código de 2009 foi escrito para en-US e ko-KR, que usam ponto decimal.
using System.Globalization;
using System.Threading;
using UnityEngine;

public static class CulturaInvariante
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Aplica()
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;
        Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
        Thread.CurrentThread.CurrentUICulture = CultureInfo.InvariantCulture;
    }
}
