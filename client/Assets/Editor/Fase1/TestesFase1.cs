// Testes da Fase 1 rodados em modo batch:
//   Unity -batchmode -nographics -projectPath client -executeMethod TestesFase1.CifraIgual -quit
using System;
using System.Reflection;
using System.Runtime.InteropServices;
using UnityEditor;
using UnityEngine;

public static class TestesFase1
{
    // Cópia fiel da versão original (decompilada) de csSocketManager.Encrypt_xor_64bit.
    static int XorOriginal(ulong key, byte[] data, int size)
    {
        int i = 0;
        for (; i + 8 <= size; i += 8)
        {
            IntPtr p = Marshal.AllocHGlobal(8);
            Marshal.Copy(data, i, p, 8);
            ulong v = (ulong)Marshal.PtrToStructure(p, typeof(ulong));
            v ^= key;
            p = Marshal.AllocHGlobal(8);
            Marshal.StructureToPtr((object)v, p, true);
            Marshal.Copy(p, data, i, 8);
        }
        int num = 8 - (i + 8 - size);
        IntPtr p2 = Marshal.AllocHGlobal(8);
        Marshal.Copy(data, i, p2, num);
        ulong v2 = (ulong)Marshal.PtrToStructure(p2, typeof(ulong));
        v2 ^= key;
        p2 = Marshal.AllocHGlobal(8);
        Marshal.StructureToPtr((object)v2, p2, true);
        Marshal.Copy(p2, data, i, num);
        return i + num;
    }

    public static void CifraIgual()
    {
        var nova = typeof(csSocketManager).GetMethod("Encrypt_xor_64bit", BindingFlags.NonPublic | BindingFlags.Static);
        var rnd = new System.Random(20261116);
        int falhas = 0, controle = 0;
        for (int n = 0; n < 20000; n++)
        {
            int size = rnd.Next(0, 4097);
            var a = new byte[Math.Max(size, 8) + 8]; rnd.NextBytes(a);
            var b = (byte[])a.Clone();
            var kb = new byte[8]; rnd.NextBytes(kb); ulong key = BitConverter.ToUInt64(kb, 0);
            int ra = XorOriginal(key, a, size);
            int rb = (int)nova.Invoke(null, new object[] { key, b, size });
            if (ra != rb || !Igual(a, b)) falhas++;
            // controle negativo: chave com um bit trocado tem de dar diferença quando há bytes
            if (size > 0)
            {
                var c = (byte[])b.Clone(); var d = (byte[])b.Clone();
                XorOriginal(key, c, size);
                nova.Invoke(null, new object[] { key ^ 1UL, d, size });
                if (!Igual(c, d)) controle++;
            }
        }
        Debug.Log($"[Fase1] cifra: 20000 pacotes; diferenças {falhas}; controle negativo acusou {controle} de {20000 - 1} com bytes");
        EditorApplication.Exit(falhas == 0 && controle > 0 ? 0 : 1);
    }

    static bool Igual(byte[] x, byte[] y)
    {
        if (x.Length != y.Length) return false;
        for (int i = 0; i < x.Length; i++) if (x[i] != y[i]) return false;
        return true;
    }
}
