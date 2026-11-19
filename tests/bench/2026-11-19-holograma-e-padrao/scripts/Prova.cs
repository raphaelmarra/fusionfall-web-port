// Prova do item 2: compila os shaders de Assets/Teste para WebGL (GLES3) e para Metal e grava as mensagens.
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Rendering;
using UnityEngine;

public static class Prova
{
    public static void Roda()
    {
        string saida = System.Environment.GetEnvironmentVariable("PROVA_SAIDA") ?? "prova.txt";
        AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
        var caminhos = Directory.GetFiles("Assets/Teste", "*.shader").OrderBy(x => x).ToArray();
        var r = new StringBuilder();
        var build = new[] { new AssetBundleBuild { assetBundleName = "teste", assetNames = caminhos } };
        foreach (var (alvo, plat) in new[] { (BuildTarget.WebGL, ShaderCompilerPlatform.GLES3x), (BuildTarget.StandaloneOSX, ShaderCompilerPlatform.Metal) })
        {
            string pasta = "Bundles/" + alvo; Directory.CreateDirectory(pasta);
            var m = BuildPipeline.BuildAssetBundles(pasta, build, BuildAssetBundleOptions.ForceRebuildAssetBundle, alvo);
            r.AppendLine($"== {alvo}: bundle {(m != null ? "gerado" : "FALHOU")}");
            foreach (string c in caminhos)
            {
                var sh = AssetDatabase.LoadAssetAtPath<Shader>(c);
                var msgs = ShaderUtil.GetShaderMessages(sh, plat);
                int erros = msgs.Count(x => x.severity == ShaderCompilerMessageSeverity.Error);
                r.AppendLine($"{Path.GetFileName(c)}\tnome={sh.name}\tsuportado={sh.isSupported}\ttemErro={ShaderUtil.ShaderHasError(sh)}\terros[{plat}]={erros}");
                foreach (var x in msgs.Take(3)) r.AppendLine($"    {x.severity}: {x.message} (linha {x.line})");
            }
        }
        File.WriteAllText(saida, r.ToString());
        Debug.Log("[prova]\n" + r);
    }
}
