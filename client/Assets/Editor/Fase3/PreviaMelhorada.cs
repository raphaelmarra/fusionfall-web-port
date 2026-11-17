// Prévia do modo Melhorado (pedido do RM, 2026-11-16): um tile com tudo ligado, ao lado do original,
// nos mesmos pontos de câmera. Roda no editor; não muda o modo Original nem os bundles.
//   Unity -batchmode -projectPath client -executeMethod PreviaMelhorada.Roda -quit
// FF_TILE (padrão Map_05_05). Saída: tests/bench/2026-11-16-f3-previa-melhorada/
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public static class PreviaMelhorada
{
    static string Raiz => Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));
    static string Saida => Path.Combine(Raiz, "tests/bench/2026-11-16-f3-previa-melhorada");

    public static void Roda()
    {
        int codigo = 0;
        try { Faz(); }
        catch (Exception e) { Debug.LogError("[previa] falhou: " + e); codigo = 1; }
        EditorApplication.Exit(codigo);
    }

    static void Faz()
    {
        string tile = Environment.GetEnvironmentVariable("FF_TILE") ?? "Map_05_05";
        Directory.CreateDirectory(Saida);
        S5.Mundo.LimpaCaches();
        var loja = new S5.Loja(Path.Combine(Raiz, "derived/beta-20100104/indice-bundles.tsv"));
        var mundo = new S5.Mundo(loja) { LigarScripts = false };
        GameObject raiz = mundo.InstanciaCena("buildplayer-" + tile.ToLowerInvariant());
        mundo.AplicaCorDaZona();
        Color neblinaOriginal = RenderSettings.fogColor; float densidadeOriginal = RenderSettings.fogDensity;

        // Pontos de câmera iguais aos do S5 (FotografaTile): "perto" do centro do tile
        Bounds b = new Bounds(); bool primeiro = true;
        foreach (Renderer r in raiz.GetComponentsInChildren<Renderer>()) { if (r.bounds.size.magnitude > 5000f) continue; if (primeiro) { b = r.bounds; primeiro = false; } else b.Encapsulate(r.bounds); }
        Vector3 alvo = b.center; alvo.y = mundo.AlturaDoChao(alvo) + 4f;
        Vector3 olho = alvo + new Vector3(-30f, 0f, -30f); olho.y = mundo.AlturaDoChao(olho) + 18f;

        // Dexter no chão, de frente para a câmera, numa pose de animação original
        var pf = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Convertido/PorCaminho/CharacterCreation.resourceFile/mob/npc_dexter.kfm.prefab");
        var dex = UnityEngine.Object.Instantiate(pf);
        Vector3 pe = alvo + new Vector3(-12f, 0f, -12f); pe.y = mundo.AlturaDoChao(pe);
        dex.transform.position = pe;
        dex.transform.LookAt(new Vector3(olho.x, pe.y, olho.z));
        var an = dex.GetComponentInChildren<Animation>();
        if (an != null)
        {
            var clipes = an.Cast<AnimationState>().Select(s => s.clip).Where(c => c != null).ToList();
            Debug.Log("[previa] clipes do Dexter: " + string.Join(", ", clipes.Select(c => c.name)));
            var pose = clipes.FirstOrDefault(c => c.name.ToLowerInvariant().Contains("stand")) ?? clipes.FirstOrDefault(c => c.name != "nif-default");
            if (pose != null) pose.SampleAnimation(an.gameObject, pose.length * 0.3f);
        }
        float alturaDex = dex.GetComponentsInChildren<Renderer>().Select(r => r.bounds.size.y).DefaultIfEmpty(1.5f).Max();
        Vector3 rosto = pe + Vector3.up * alturaDex * 0.6f;
        Vector3 olhoDex = pe + (new Vector3(olho.x, pe.y, olho.z) - pe).normalized * alturaDex * 3.2f + Vector3.up * alturaDex * 0.9f;

        var luz = new GameObject("sol").AddComponent<Light>();
        luz.type = LightType.Directional; luz.color = mundo.CorDaLuz; luz.intensity = 1f;
        luz.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        var cam = new GameObject("camera").AddComponent<Camera>();
        cam.fieldOfView = 50f; cam.nearClipPlane = 0.3f; cam.farClipPlane = 50000f;

        var vistas = new (string nome, Vector3 de, Vector3 para)[] { ("cenario", olho, alvo), ("personagem", olhoDex, rosto) };

        // ORIGINAL: como o S5 (sem sombra, sem suavização), neblina e céu da zona
        cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = mundo.CorDoCeu;
        QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
        luz.shadows = LightShadows.None;
        foreach (var v in vistas) { Aponta(cam, v.de, v.para); Captura(cam, $"{tile}-{v.nome}-original.png", 1600, 900, 1, false, null); }

        // MELHORADO
        QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
        QualitySettings.shadowDistance = 300f; QualitySettings.shadowCascades = 4;
        QualitySettings.shadowResolution = ShadowResolution.VeryHigh; QualitySettings.shadows = ShadowQuality.All;
        luz.shadows = LightShadows.Soft; luz.shadowStrength = 0.75f; luz.shadowBias = 0.05f; luz.shadowNormalBias = 0.4f;
        luz.intensity = 1.15f;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = Color.Lerp(mundo.CorDoCeu, Color.white, 0.35f);
        RenderSettings.ambientEquatorColor = mundo.CorDoCeu * 0.75f;
        RenderSettings.ambientGroundColor = mundo.CorDoCeu * 0.4f;
        RenderSettings.fogDensity = densidadeOriginal * 0.55f;    // mais distância de visão, mesma cor da zona
        var ceu = new Material(Shader.Find("Skybox/Procedural"));
        ceu.SetColor("_SkyTint", Color.Lerp(neblinaOriginal, new Color(0.45f, 0.65f, 1f), 0.5f));
        ceu.SetColor("_GroundColor", neblinaOriginal * 0.8f);
        ceu.SetFloat("_AtmosphereThickness", 0.8f); ceu.SetFloat("_Exposure", 1.2f);
        RenderSettings.skybox = ceu; cam.clearFlags = CameraClearFlags.Skybox;
        foreach (Renderer r in raiz.GetComponentsInChildren<Renderer>().Concat(dex.GetComponentsInChildren<Renderer>())) { r.shadowCastingMode = ShadowCastingMode.On; r.receiveShadows = true; }
        var post = new Material(Shader.Find("Hidden/RealcePrevia"));
        foreach (var v in vistas) { Aponta(cam, v.de, v.para); Captura(cam, $"{tile}-{v.nome}-melhorado.png", 1600, 900, 8, true, post); }
        Debug.Log("[previa] capturas em " + Saida);
    }

    static void Aponta(Camera cam, Vector3 de, Vector3 para) { cam.transform.position = de; cam.transform.LookAt(para); }

    // Melhorado: renderiza em 2× (HDR, 8× MSAA), aplica o pós-processamento e reduz para o tamanho final.
    static void Captura(Camera cam, string nome, int w, int h, int aa, bool melhorado, Material post)
    {
        int s = melhorado ? 2 : 1;
        var fmt = melhorado ? RenderTextureFormat.ARGBHalf : RenderTextureFormat.ARGB32;
        var rt = new RenderTexture(w * s, h * s, 24, fmt) { antiAliasing = aa };
        cam.allowHDR = melhorado; cam.targetTexture = rt; cam.Render(); cam.targetTexture = null;
        RenderTexture final = rt;
        if (melhorado)
        {
            post.SetFloat("_Limiar", 0.75f); post.SetFloat("_Intensidade", 0.6f); post.SetFloat("_Exposicao", 1.25f);
            post.SetFloat("_Saturacao", 1.15f); post.SetFloat("_Vinheta", 0.35f);
            var a = RenderTexture.GetTemporary(w / 2, h / 2, 0, RenderTextureFormat.ARGBHalf);
            var c = RenderTexture.GetTemporary(w / 2, h / 2, 0, RenderTextureFormat.ARGBHalf);
            Graphics.Blit(rt, a, post, 0);
            for (int k = 0; k < 3; k++) { post.SetVector("_Dir", new Vector2(1, 0)); Graphics.Blit(a, c, post, 1); post.SetVector("_Dir", new Vector2(0, 1)); Graphics.Blit(c, a, post, 1); }
            post.SetTexture("_Bloom", a);
            var comp = RenderTexture.GetTemporary(w * s, h * s, 0, RenderTextureFormat.ARGB32);
            Graphics.Blit(rt, comp, post, 2);
            final = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
            Graphics.Blit(comp, final);   // redução 2× (supersampling)
            RenderTexture.ReleaseTemporary(a); RenderTexture.ReleaseTemporary(c); RenderTexture.ReleaseTemporary(comp);
        }
        RenderTexture.active = final;
        var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, w, h), 0, 0); tex.Apply();
        File.WriteAllBytes(Path.Combine(Saida, nome), tex.EncodeToPNG());
        RenderTexture.active = null;
    }
}
