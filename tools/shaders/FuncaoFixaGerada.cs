// Grava o código que o Unity 6 gera para um shader de função fixa (o mesmo que ele compila e desenha hoje),
// pela API interna ShaderUtil.OpenGeneratedFixedFunctionShader. Fonte de derived/shaders/funcao-fixa-gerada/.
// Uso, num projeto descartável (não no client/: lá os shaders-alvo já são programa):
//   copiar este arquivo para <proj>/Assets/Editor/ e a saída de função fixa do traduz.py (sem a lista GIRA) para <proj>/Assets/<pasta>;
//   Unity -batchmode -projectPath <proj> -executeMethod FuncaoFixaGerada.Grava -quit -- Assets/<pasta> <saida>
using System; using System.IO; using System.Linq; using System.Reflection; using UnityEditor; using UnityEngine;
public static class FuncaoFixaGerada {
    public static void Grava() {
        var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, "--");
        string pasta = a[i + 1], saida = a[i + 2]; Directory.CreateDirectory(saida);
        var abre = typeof(ShaderUtil).GetMethod("OpenGeneratedFixedFunctionShader", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
        foreach (string p in Directory.GetFiles(pasta, "*.shader")) {
            var sh = AssetDatabase.LoadAssetAtPath<Shader>(p);
            // o Unity troca no nome do arquivo os caracteres que não cabem num caminho (ex.: "/" de "RenderFX/Skybox")
            foreach (string velho in Directory.GetFiles("Temp", "GeneratedFixedFunction-*.shader")) File.Delete(velho);
            abre.Invoke(null, new object[] { sh });
            string temp = Directory.GetFiles("Temp", "GeneratedFixedFunction-*.shader").FirstOrDefault();
            if (temp == null) { Debug.Log("FFGERADO FALHOU " + sh.name); continue; }
            File.Copy(temp, Path.Combine(saida, Path.GetFileName(p)), true);
            Debug.Log("FFGERADO ok " + sh.name);
        }
    }
}
