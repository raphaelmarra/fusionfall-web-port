// Teste do empacotamento real das structs de pacote no IL2CPP (?layout=2 na URL).
// Para cada struct do servidor (layout-servidor.txt, gerado por tools/varredura/layout_servidor.py):
// grava um marcador diferente no deslocamento de cada campo segundo o servidor, decodifica com
// Marshal.PtrToStructure (o mesmo caminho do csSocketData.GetStructT) e confere campo a campo.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class VerificaEmpacotamento : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Liga()
    {
        if (Application.absoluteURL == null || !Application.absoluteURL.Contains("layout=2")) return;
        new GameObject("VerificaEmpacotamento").AddComponent<VerificaEmpacotamento>();
    }

    class Campo { public string nome, tipo; public int n, off; }
    class Estrutura { public string nome; public int tam; public List<Campo> campos = new List<Campo>(); }

    static readonly Dictionary<string, int> Prim = new Dictionary<string, int>
    {
        ["int8_t"] = 1, ["uint8_t"] = 1, ["char"] = 1, ["bool"] = 1, ["int16_t"] = 2, ["uint16_t"] = 2, ["short"] = 2,
        ["char16_t"] = 2, ["int32_t"] = 4, ["uint32_t"] = 4, ["int"] = 4, ["float"] = 4, ["int64_t"] = 8, ["uint64_t"] = 8, ["double"] = 8,
    };

    Dictionary<string, Estrutura> srv;
    Dictionary<string, Type> tipos;
    int contador;

    IEnumerator Start()
    {
        string url = Application.absoluteURL;
        url = url.Substring(0, url.LastIndexOf('/') + 1) + "layout-servidor.txt";
        var req = UnityWebRequest.Get(url);
        yield return req.SendWebRequest();
        srv = new Dictionary<string, Estrutura>();
        foreach (string linha in req.downloadHandler.text.Split('\n'))
        {
            if (linha.Trim().Length == 0) continue;
            var p = linha.Split(';');
            var e = new Estrutura { nome = p[0], tam = int.Parse(p[1]) };
            for (int i = 2; i < p.Length; i++)
            {
                var c = p[i].Split(',');
                e.campos.Add(new Campo { nome = c[0], tipo = c[1], n = int.Parse(c[2]), off = int.Parse(c[3]) });
            }
            srv[e.nome] = e;
        }
        tipos = AppDomain.CurrentDomain.GetAssemblies().Where(a => a.GetName().Name.StartsWith("Assembly-CSharp"))
            .SelectMany(a => a.GetTypes()).Where(t => t.IsValueType && !t.IsEnum).GroupBy(t => t.Name).ToDictionary(g => g.Key, g => g.First());
        int iguais = 0, diverge = 0, semTipo = 0;
        foreach (var e in srv.Values)
        {
            if (!tipos.TryGetValue(e.nome, out Type t)) { semTipo++; continue; }
            var erros = new List<string>();
            try
            {
                var buf = new byte[e.tam];
                var esperado = new List<(string caminho, object valor)>();
                Marca(e, buf, 0, "", esperado);
                IntPtr ptr = Marshal.AllocHGlobal(e.tam);
                try { Marshal.Copy(buf, 0, ptr, e.tam); object o = Marshal.PtrToStructure(ptr, t); Confere(o, esperado, erros); }
                finally { Marshal.FreeHGlobal(ptr); }
            }
            catch (Exception x) { erros.Add("exceção " + x.GetType().Name + ": " + x.Message); }
            if (erros.Count == 0) iguais++;
            else { diverge++; Debug.Log("[layout2] DIVERGE " + e.nome + ": " + string.Join("; ", erros.Take(6))); }
        }
        Debug.Log($"[layout2] resumo: {srv.Count} structs do servidor; iguais {iguais}; divergentes {diverge}; sem tipo no cliente {semTipo}");
    }

    // Grava um marcador por campo, no deslocamento do servidor; guarda o valor esperado por caminho.
    void Marca(Estrutura e, byte[] buf, int baseOff, string prefixo, List<(string, object)> esp)
    {
        foreach (var c in e.campos)
        {
            int off = baseOff + c.off;
            string caminho = prefixo + c.nome;
            if (c.nome == "UNUSED") continue;
            if (c.tipo == "char16_t")
            {
                string s = "" + (char)('A' + contador % 26) + (char)('a' + contador % 26);
                contador++;
                int k = Math.Min(s.Length, c.n - 1);
                for (int i = 0; i < k; i++) { buf[off + 2 * i] = (byte)s[i]; buf[off + 2 * i + 1] = 0; }
                esp.Add((caminho, k <= 0 ? "" : s.Substring(0, k)));
            }
            else if (Prim.ContainsKey(c.tipo))
            {
                contador++;
                object v = Escreve(buf, off, c.tipo, contador);
                esp.Add((c.n > 1 ? caminho + "[0]" : caminho, v));
            }
            else if (srv.TryGetValue(c.tipo, out Estrutura sub))
                Marca(sub, buf, off, (c.n > 1 ? caminho + "[0]" : caminho) + ".", esp);
        }
    }

    static object Escreve(byte[] b, int off, string tipo, int v)
    {
        switch (Prim[tipo])
        {
            case 1: { byte x = (byte)(v % 100 + 1); b[off] = x; return (long)x; }
            case 2: { short x = (short)(v % 30000 + 1); BitConverter.GetBytes(x).CopyTo(b, off); return (long)x; }
            case 4:
                if (tipo == "float") { float f = v + 0.5f; BitConverter.GetBytes(f).CopyTo(b, off); return (double)f; }
                { int x = v + 1000; BitConverter.GetBytes(x).CopyTo(b, off); return (long)x; }
            default:
                if (tipo == "double") { double d = v + 0.25; BitConverter.GetBytes(d).CopyTo(b, off); return d; }
                { long x = v + 100000; BitConverter.GetBytes(x).CopyTo(b, off); return x; }
        }
    }

    static void Confere(object raiz, List<(string caminho, object valor)> esp, List<string> erros)
    {
        foreach (var (caminho, valor) in esp)
        {
            object v = raiz;
            try
            {
                foreach (string parte in caminho.Split('.'))
                {
                    bool indice = parte.EndsWith("[0]");
                    string nome = indice ? parte.Substring(0, parte.Length - 3) : parte;
                    var f = v.GetType().GetField(nome, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                    if (f == null) { v = null; break; }
                    v = f.GetValue(v);
                    if (indice) v = v is Array a && a.Length > 0 ? a.GetValue(0) : null;
                    if (v == null) break;
                }
            }
            catch (Exception) { v = null; }
            bool ok;
            if (valor is string s) ok = v is string vs ? vs.StartsWith(s) : (v is char[] vc && new string(vc).StartsWith(s));
            else if (valor is double d) ok = v != null && Math.Abs(Convert.ToDouble(v) - d) < 1e-3;
            else ok = v != null && !(v is string) && Convert.ToInt64(v is bool bb ? (bb ? 1 : 0) : v) == (long)valor;
            if (!ok) erros.Add($"{caminho} = {Mostra(v)} (esperado {valor})");
        }
    }

    static string Mostra(object v) => v == null ? "nulo" : v is string s ? "\"" + s.Replace("\0", "\\0") + "\"" : v.ToString();
}
