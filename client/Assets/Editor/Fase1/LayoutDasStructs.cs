// Teste de layout das structs de pacote (docs/RISCOS-DO-PORTE.md, R07 e R08): grava Marshal.SizeOf e
// Marshal.OffsetOf de cada struct com [StructLayout] do cliente, para comparar com as structs C++ do
// servidor (tools/varredura/layout_servidor.py).
//   Unity -batchmode -projectPath client -executeMethod LayoutDasStructs.Grava -quit
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class LayoutDasStructs
{
    public static void Grava()
    {
        int codigo = 0;
        try
        {
            var tipos = AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => a.GetName().Name.StartsWith("Assembly-CSharp"))
                .SelectMany(a => a.GetTypes())
                .Where(t => t.IsValueType && !t.IsEnum && t.StructLayoutAttribute != null && t.StructLayoutAttribute.Value == LayoutKind.Sequential && t.Name.StartsWith("s"))
                .OrderBy(t => t.Name).ToList();
            var sb = new StringBuilder("{\n");
            int ok = 0, erro = 0;
            foreach (Type t in tipos)
            {
                try
                {
                    int tam = Marshal.SizeOf(t);
                    var campos = t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                        .Select(f => $"\"{f.Name}\": {Marshal.OffsetOf(t, f.Name).ToInt32()}");
                    sb.Append($"\"{t.Name}\": {{\"tamanho\": {tam}, \"campos\": {{{string.Join(", ", campos)}}}}},\n");
                    ok++;
                }
                catch (Exception e) { sb.Append($"\"{t.Name}\": {{\"erro\": \"{e.GetType().Name}: {e.Message.Replace("\"", "'")}\"}},\n"); erro++; }
            }
            sb.Append("\"_fim\": {}\n}\n");
            string raiz = Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));
            Directory.CreateDirectory(Path.Combine(raiz, "derived/layout"));
            File.WriteAllText(Path.Combine(raiz, "derived/layout/cliente-editor.json"), sb.ToString());
            Debug.Log($"[layout] {ok} structs medidas, {erro} com erro");
        }
        catch (Exception e) { Debug.LogError("[layout] falhou: " + e); codigo = 1; }
        EditorApplication.Exit(codigo);
    }
}
