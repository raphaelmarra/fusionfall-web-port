public static class Compat25
{
    // Thread.Sleep do Unity 2.5: bloqueava a thread principal pelo tempo pedido.
    // No WebGL, Thread.Sleep volta na hora (spike 4a); esta espera ocupada bloqueia como o original.
    // Teto: se o relógio não anda em 10^8 voltas, para (evita laço infinito).
    public static void Dorme(int ms)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        var relogio = System.Diagnostics.Stopwatch.StartNew();
        long voltas = 0;
        while (relogio.ElapsedMilliseconds < ms)
            if (++voltas >= 100000000L && relogio.ElapsedMilliseconds == 0) break;
#else
        System.Threading.Thread.Sleep(ms);
#endif
    }
}
