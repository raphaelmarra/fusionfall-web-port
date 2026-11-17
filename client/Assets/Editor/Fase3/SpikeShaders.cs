// Spike do tradutor de shaders (tests/bench/2026-11-17-spike-shaders/cenario.md).
//   Unity -batchmode -projectPath client -executeMethod SpikeShaders.Roda -quit
// Os .shader traduzidos ficam em Assets/ShadersOriginais/Spike (copiados de derived/shaders/spike2).
using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class SpikeShaders
{
    static string Raiz => Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));
    static string Saida => Path.Combine(Raiz, "tests/bench/2026-11-17-spike-shaders");
    static readonly StringBuilder rel = new StringBuilder();
    static void R(string s) { rel.AppendLine(s); Debug.Log("[spike-shaders] " + s); }

    // Escala: confere a compilação de todos os shaders instalados em Assets/ShadersOriginais.
    public static void TestaTodos()
    {
        int codigo = 0, ok = 0, comErro = 0, naoSuportado = 0;
        var sb = new StringBuilder();
        foreach (string guid in AssetDatabase.FindAssets("t:Shader", new[] { "Assets/ShadersOriginais" }))
        {
            var s = AssetDatabase.LoadAssetAtPath<Shader>(AssetDatabase.GUIDToAssetPath(guid));
            var erros = ShaderUtil.GetShaderMessages(s).Where(m => m.severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error).ToList();
            if (ShaderUtil.ShaderHasError(s) || erros.Count > 0) { comErro++; sb.AppendLine($"ERRO {s.name}: " + string.Join(" | ", erros.Take(3).Select(m => $"linha {m.line}: {m.message}"))); }
            else if (!s.isSupported) { naoSuportado++; sb.AppendLine($"NÃO SUPORTADO {s.name}"); }
            else ok++;
        }
        sb.Insert(0, $"shaders: {ok} ok, {comErro} com erro, {naoSuportado} não suportados\n");
        Directory.CreateDirectory(Saida);
        File.WriteAllText(Path.Combine(Saida, "compilacao-todos.txt"), sb.ToString());
        Debug.Log("[spike-shaders] " + sb);
        EditorApplication.Exit(codigo);
    }

    public static void Roda()
    {
        int codigo = 0;
        try { Faz(); }
        catch (Exception e) { R("FALHOU: " + e); codigo = 1; }
        Directory.CreateDirectory(Saida);
        File.WriteAllText(Path.Combine(Saida, "resultado-unity.txt"), rel.ToString());
        EditorApplication.Exit(codigo);
    }

    static void Faz()
    {
        // Critério 1: compilam sem erro
        foreach (string nome in new[] { "normal", "ToonShading", "Hidden/Grayscale Effect (traduzido)" })
        {
            Shader s = Shader.Find(nome);
            if (s == null) { R($"C1 {nome}: NÃO ENCONTRADO"); continue; }
            var msgs = ShaderUtil.GetShaderMessages(s);
            var erros = msgs.Where(m => m.severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error).ToList();
            R($"C1 {nome}: erro={ShaderUtil.ShaderHasError(s)} suportado={s.isSupported} mensagens de erro={erros.Count}" +
              string.Concat(erros.Take(5).Select(m => $"\n     linha {m.line}: {m.message}")));
        }

        // Critério 2: cinza traduzido contra o portado à mão, mesma entrada
        var entrada = new Texture2D(256, 128, TextureFormat.RGBA32, false);
        for (int y = 0; y < 128; y++) for (int x = 0; x < 256; x++)
            entrada.SetPixel(x, y, Color.HSVToRGB(x / 256f, 0.4f + 0.6f * y / 128f, 1f));
        entrada.Apply();
        var rampa = new Texture2D(256, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        for (int x = 0; x < 256; x++) rampa.SetPixel(x, 0, new Color(x / 255f, x / 255f * 0.8f, x / 255f * 0.5f, 1));
        rampa.Apply();
        Color32[] Passa(string shader)
        {
            var m = new Material(Shader.Find(shader));
            m.SetTexture("_RampTex", rampa); m.SetFloat("_RampOffset", 0f);
            var rt = new RenderTexture(256, 128, 0, RenderTextureFormat.ARGB32);
            Graphics.Blit(entrada, rt, m);
            RenderTexture.active = rt;
            var t = new Texture2D(256, 128, TextureFormat.RGBA32, false);
            t.ReadPixels(new Rect(0, 0, 256, 128), 0, 0); t.Apply();
            RenderTexture.active = null;
            return t.GetPixels32();
        }
        var a = Passa("Hidden/Grayscale Effect"); var b = Passa("Hidden/Grayscale Effect (traduzido)");
        int maxdif = 0;
        for (int i = 0; i < a.Length; i++)
            maxdif = Math.Max(maxdif, Math.Max(Math.Abs(a[i].r - b[i].r), Math.Max(Math.Abs(a[i].g - b[i].g), Math.Abs(a[i].b - b[i].b))));
        R($"C2 cinza traduzido x portado à mão: diferença máxima {maxdif}/255 (limite 2); pixel do meio: {a[a.Length / 2]} x {b[b.Length / 2]}");

        // Critério 3: o Dexter com normal e com ToonShading, sem rosa de erro
        var pf = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Convertido/PorCaminho/CharacterCreation.resourceFile/mob/npc_dexter.kfm.prefab");
        var rampaToon = new Texture2D(64, 4, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        for (int x = 0; x < 64; x++) for (int y = 0; y < 4; y++) { float v = x < 28 ? 0.55f : 1f; rampaToon.SetPixel(x, y, new Color(v, v, v, 1)); }
        rampaToon.Apply();
        foreach (string nome in new[] { "normal", "ToonShading" })
        {
            var dex = UnityEngine.Object.Instantiate(pf);
            var an = dex.GetComponentInChildren<Animation>();
            var pose = an ? an.Cast<AnimationState>().Select(s => s.clip).FirstOrDefault(c => c && c.name.Contains("stand")) : null;
            if (pose) pose.SampleAnimation(an.gameObject, pose.length * 0.3f);
            foreach (Renderer r in dex.GetComponentsInChildren<Renderer>())
                r.sharedMaterials = r.sharedMaterials.Select(m =>
                {
                    var n = new Material(Shader.Find(nome));
                    n.mainTexture = m ? m.mainTexture : null;
                    n.SetColor("_Color", Color.white); n.SetColor("_AmbColor", Color.white);
                    n.SetTexture("_ShaderMap", rampaToon); n.SetColor("_OutlineColor", Color.black); n.SetFloat("_Outline", 0.005f);
                    return n;
                }).ToArray();
            var luz = new GameObject("luz").AddComponent<Light>(); luz.type = LightType.Directional; luz.transform.rotation = Quaternion.Euler(40, 150, 0);
            RenderSettings.ambientLight = new Color(0.4f, 0.4f, 0.4f);
            Bounds bb = dex.GetComponentsInChildren<Renderer>().Select(r => r.bounds).Aggregate((x, y) => { x.Encapsulate(y); return x; });
            var cam = new GameObject("cam").AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.25f, 0.3f, 0.35f);
            cam.transform.position = bb.center + new Vector3(0, bb.extents.y * 0.2f, bb.extents.magnitude * 2.6f) ; cam.transform.LookAt(bb.center);
            cam.nearClipPlane = 0.05f;
            var rt = new RenderTexture(512, 512, 24) { antiAliasing = 4 };
            cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var t = new Texture2D(512, 512, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, 512, 512), 0, 0); t.Apply();
            RenderTexture.active = null; cam.targetTexture = null;
            var px = t.GetPixels32();
            int rosa = px.Count(p => p.r > 230 && p.g < 40 && p.b > 230);
            int fundo = px.Count(p => Math.Abs(p.r - 64) < 3 && Math.Abs(p.g - 77) < 3 && Math.Abs(p.b - 89) < 3);
            File.WriteAllBytes(Path.Combine(Saida, $"dexter-{nome}.png"), t.EncodeToPNG());
            R($"C3 {nome}: pixels rosa {rosa} de {px.Length}; pixels do modelo {px.Length - fundo}");
            UnityEngine.Object.DestroyImmediate(dex); UnityEngine.Object.DestroyImmediate(luz.gameObject); UnityEngine.Object.DestroyImmediate(cam.gameObject);
        }
    }
}
