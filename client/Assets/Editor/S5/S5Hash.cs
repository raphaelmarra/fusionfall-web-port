// S5, critério 7: texturas decodificadas pelo leitor C#, lidas de volta do Unity, gravadas
// para comparar com uma decodificação independente (UnityPy, em Python).
//   Unity -batchmode -projectPath client -executeMethod S5.Hash -quit
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using OpenFusion.Unity25;
using UnityEngine;

public static partial class S5
{
    public static void Hash()
    {
        Executa(() =>
        {
            SerializedFile sf = AbreBundle("CharTexture.resourceFile");
            string pasta = Path.Combine(Raiz, "derived/beta-20100104/s5-hash");
            Directory.CreateDirectory(pasta);
            var tsv = new StringBuilder("path_id\tnome\tlargura\taltura\tformato\tsha256_rgba\n");
            int n = 0;
            using var sha = SHA256.Create();
            foreach (ObjectInfo o in sf.Objects.Where(x => x.ClassId == 28))
            {
                Texture25 t25 = Texture25.From(sf.ReadObject(o, out _));
                if (t25.Format != 10 && t25.Format != 12) continue;   // DXT1 e DXT5: os formatos dos assets
                var tex = new Texture2D(t25.Width, t25.Height, TextureFormat.RGBA32, false);
                tex.SetPixelData(t25.ToRGBA32(), 0);
                tex.Apply(false);
                byte[] lido = tex.GetPixels32().SelectMany(c => new[] { c.r, c.g, c.b, c.a }).ToArray();   // leitura de volta
                File.WriteAllBytes(Path.Combine(pasta, o.PathId + ".rgba"), lido);
                string h = string.Concat(sha.ComputeHash(lido).Select(b => b.ToString("x2")));
                tsv.Append($"{o.PathId}\t{t25.Name}\t{t25.Width}\t{t25.Height}\t{t25.Format}\t{h}\n");
                if (++n == 40) break;
            }
            File.WriteAllText(Path.Combine(pasta, "csharp.tsv"), tsv.ToString());
            Debug.Log("[S5] hash: " + n + " texturas");
        });
    }
}
