// Versão do conversor dos tiles (item B31 de docs/CONTRATO.md): SHA-256 do código que decide o resultado
// da conversão. A rodada de tiles grava a versão em Assets/Convertido/versao-tiles.txt; a auditoria acusa
// divergência quando o código mudou depois da última conversão (prefab velho).
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public static class VersaoConversor
{
    public static string Arquivo => Path.Combine(Application.dataPath, "Convertido/versao-tiles.txt");

    // Pastas e arquivos cujo conteúdo entra na versão, relativos a Assets/.
    static readonly string[] Pastas = { "Editor/S5", "Plugins/Leitor25" };
    static readonly string[] Arquivos = { "Editor/Fase1/ConverteMundo.cs" };

    public static string Atual()
    {
        var caminhos = Pastas.Select(p => Path.Combine(Application.dataPath, p)).Where(Directory.Exists)
            .SelectMany(p => Directory.GetFiles(p, "*.cs", SearchOption.AllDirectories))
            .Concat(Arquivos.Select(a => Path.Combine(Application.dataPath, a)).Where(File.Exists))
            .Select(c => c.Replace('\\', '/')).OrderBy(c => c, System.StringComparer.Ordinal).ToList();
        using var sha = SHA256.Create();
        var tudo = new StringBuilder();
        foreach (string c in caminhos)
        {
            string rel = c.Substring(Application.dataPath.Length + 1);
            string h = string.Concat(sha.ComputeHash(File.ReadAllBytes(c)).Select(b => b.ToString("x2")));
            tudo.Append(rel).Append(' ').Append(h).Append('\n');
        }
        return string.Concat(sha.ComputeHash(Encoding.UTF8.GetBytes(tudo.ToString())).Select(b => b.ToString("x2")));
    }
}
