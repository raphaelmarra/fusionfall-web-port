using System.IO;
using UnityEditor;
using UnityEngine;

// Spike (2026-11-18): a animação legada do Unity 6 aplica curva de propriedade de material (m_FloatCurves do 2.5, classe 21)?
// Compara três ligações: Material, MeshRenderer "material.", Renderer "material.". Mede pela cor aplicada no renderer
// (bloco de propriedades) depois de SampleAnimation, que usa as mesmas ligações da animação legada em execução.
public static class SpikeCurvaMaterial
{
    public static void Roda()
    {
        var sb = new System.Text.StringBuilder();
        void Testa(string rotulo, System.Type tipo, string prop, bool filho)
        {
            var raiz = new GameObject("raiz");
            var alvo = filho ? GameObject.CreatePrimitive(PrimitiveType.Cube) : raiz;
            if (filho) { alvo.name = "filho"; alvo.transform.SetParent(raiz.transform); }
            else { raiz.AddComponent<MeshFilter>(); raiz.AddComponent<MeshRenderer>(); }
            var r = alvo.GetComponent<Renderer>();
            r.sharedMaterial = new Material(Shader.Find("Legacy Shaders/Diffuse")) { color = Color.white };
            var c = new AnimationClip { legacy = true };
            c.SetCurve(filho ? "filho" : "", tipo, prop, AnimationCurve.Constant(0f, 1f, 0.25f));
            var an = raiz.AddComponent<Animation>(); an.AddClip(c, "t"); an.clip = c;
            c.SampleAnimation(raiz, 0.5f);
            var mpb = new MaterialPropertyBlock(); r.GetPropertyBlock(mpb);
            Color bloco = mpb.isEmpty ? Color.clear : mpb.GetColor("_Color");
            var lig = AnimationUtility.GetCurveBindings(c);
            sb.AppendLine($"{rotulo}: ligações {lig.Length} ({(lig.Length > 0 ? lig[0].type.Name + " " + lig[0].propertyName : "-")}); bloco vazio {mpb.isEmpty}; _Color.r no bloco {bloco.r}; material {r.sharedMaterial.color.r}");
            Object.DestroyImmediate(raiz);
        }
        Testa("Material _Color.r", typeof(Material), "_Color.r", true);
        Testa("MeshRenderer material._Color.r", typeof(MeshRenderer), "material._Color.r", true);
        Testa("Renderer material._Color.r", typeof(Renderer), "material._Color.r", true);
        Testa("MeshRenderer material._MainTex_ST.z", typeof(MeshRenderer), "material._MainTex_ST.z", true);
        string saida = Path.Combine(Application.dataPath, "../../tests/bench/2026-11-18-spike-curva-material");
        Directory.CreateDirectory(saida);
        File.WriteAllText(Path.Combine(saida, "resultado.txt"), sb.ToString());
        Debug.Log("[spike-curva-material]\n" + sb);
        EditorApplication.Exit(0);
    }
}
