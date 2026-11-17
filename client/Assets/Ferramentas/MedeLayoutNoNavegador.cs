// Teste de layout das structs dentro da build WebGL (IL2CPP), ligado por ?layout=1 na URL.
// Imprime uma linha por struct: "[layout] {nome, tamanho, campos}". A página guarda as linhas em
// window.ffLog, e tools/varredura/layout_servidor.py compara com as structs do servidor.
using System;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using UnityEngine;

public static class MedeLayoutNoNavegador
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Mede()
    {
        if (Application.absoluteURL == null || !Application.absoluteURL.Contains("layout=1")) return;
        var tipos = AppDomain.CurrentDomain.GetAssemblies()
            .Where(a => a.GetName().Name.StartsWith("Assembly-CSharp"))
            .SelectMany(a => a.GetTypes())
            .Where(t => t.IsValueType && !t.IsEnum && t.StructLayoutAttribute != null && t.StructLayoutAttribute.Value == LayoutKind.Sequential && t.Name.StartsWith("s"))
            .OrderBy(t => t.Name).ToList();
        int n = 0;
        foreach (Type t in tipos)
        {
            string linha;
            try
            {
                var campos = t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                    .Select(f => $"\"{f.Name}\": {Marshal.OffsetOf(t, f.Name).ToInt32()}");
                linha = $"{{\"nome\": \"{t.Name}\", \"tamanho\": {Marshal.SizeOf(t)}, \"campos\": {{{string.Join(", ", campos)}}}}}";
            }
            catch (Exception e) { linha = $"{{\"nome\": \"{t.Name}\", \"erro\": \"{e.GetType().Name}\"}}"; }
            Debug.Log("[layout] " + linha);
            n++;
        }
        Debug.Log("[layout] fim " + n);
    }
}
