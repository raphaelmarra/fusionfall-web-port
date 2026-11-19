using System; using System.Collections.Generic; using System.IO; using System.Linq; using OpenFusion.Unity25; using UnityEditor; using UnityEngine;
public static class Spike {
    static StreamWriter log; static int falhas;
    static void L(string s) { log.WriteLine(s); log.Flush(); }
    static void Crit(string nome, bool ok, string detalhe) { if (!ok) falhas++; L((ok ? "PASSOU " : "FALHOU ") + nome + ": " + detalhe); }
    static Camera cam; static RenderTexture rt; const int N = 64;
    static string[] ALVOS = { "normal_blendOneOne_zwriteOff", "normal_blendOneOne_zwriteOff_cullOff", "normal_blendOneOne_zwriteOff_cullOff_vertexColorAD",
        "normal_blendSrcalphaInvsrcalpha", "normal_blendSrcalphaInvsrcalphaTest_cullOff", "normal_blendSrcalphaInvsrcalphaTest_zwriteOff",
        "normal_blendSrcalphaInvsrcalpha_zwriteOff", "normal_blendSrcalphaOne", "normal_blendSrcalphaOne_zwriteOff_cullOff", "normal_glow_blendSrcalphaInvsrcalpha" };

    public static void Roda() {
        string saida = Environment.GetCommandLineArgs().SkipWhile(a => a != "--").Skip(1).First();
        log = new StreamWriter(saida);
        try { Tudo(); } catch (Exception e) { falhas++; L("EXCECAO " + e); }
        L(falhas == 0 ? "VEREDITO: PASSOU (todos os critérios)" : "VEREDITO: FALHOU (" + falhas + " critério(s))");
        log.Close();
    }

    static Color32[] Render() {
        cam.Render(); RenderTexture.active = rt;
        var t = new Texture2D(N, N, TextureFormat.RGBA32, false, true); t.ReadPixels(new Rect(0, 0, N, N), 0, 0); t.Apply();
        RenderTexture.active = null; var p = t.GetPixels32(); UnityEngine.Object.DestroyImmediate(t); return p;
    }

    static void Tudo() {
        L("Unity " + Application.unityVersion + "; espaço de cor " + PlayerSettings.colorSpace + "; API " + SystemInfo.graphicsDeviceType);
        rt = new RenderTexture(N, N, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
        var cgo = new GameObject("cam"); cam = cgo.AddComponent<Camera>();
        cam.orthographic = true; cam.orthographicSize = 0.5f; cam.transform.position = new Vector3(0, 0, -1); cam.nearClipPlane = 0.1f; cam.farClipPlane = 10f;
        cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black; cam.targetTexture = rt; cam.aspect = 1f; cam.enabled = false;

        // ---------------- C1 controle: θ = 0, shader atual × shader novo, com luz
        var grad = new Texture2D(32, 32, TextureFormat.RGBA32, false, true) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear };
        for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++) grad.SetPixel(x, y, new Color(x / 31f, y / 31f, (x * y % 7) / 7f, 0.3f + 0.7f * x / 31f));
        grad.Apply();
        RenderSettings.ambientLight = new Color(0.2f, 0.25f, 0.3f);
        var dl = new GameObject("dir").AddComponent<Light>(); dl.type = LightType.Directional; dl.transform.rotation = Quaternion.Euler(30, 40, 0); dl.color = new Color(1, 0.9f, 0.8f); dl.intensity = 1f;
        var pl = new GameObject("ponto").AddComponent<Light>(); pl.type = LightType.Point; pl.transform.position = new Vector3(0.6f, 0.3f, -0.8f); pl.range = 3f; pl.color = new Color(0.3f, 0.6f, 1f);
        var esfera = GameObject.CreatePrimitive(PrimitiveType.Sphere); esfera.transform.rotation = Quaternion.Euler(20, 30, 0);
        bool c1 = true; var det = new List<string>();
        foreach (string s in ALVOS) {
            Shader sa = Shader.Find(s), sr = Shader.Find(s + " (rot)");
            if (!sa || !sr || !sr.isSupported) { c1 = false; det.Add(s + ": shader ausente ou sem suporte"); continue; }
            Material Mat(Shader sh) { var m = new Material(sh); m.mainTexture = grad; m.SetColor("_Color", new Color(0.8f, 0.6f, 0.4f, 0.7f)); m.SetColor("_AmbColor", new Color(0.5f, 0.5f, 0.5f, 1));
                m.SetColor("_Emission", new Color(0.1f, 0.05f, 0, 0)); m.SetFloat("_Shininess", 0.5f); if (m.HasProperty("_BumpMap")) m.SetTexture("_BumpMap", grad); m.SetTextureOffset("_MainTex", new Vector2(0.1f, 0.2f)); m.SetTextureScale("_MainTex", new Vector2(1.5f, 0.75f)); return m; }
            var r = esfera.GetComponent<Renderer>();
            r.sharedMaterial = Mat(sa); var pa = Render();
            var mr = Mat(sr); mr.SetFloat("_MainTex_Rot", 0f); mr.SetVector("_MainTex_Pivot", new Vector4(0.3f, 0.7f, 0, 0)); r.sharedMaterial = mr; var pr = Render();
            int dif = 0, acesos = 0; for (int k = 0; k < pa.Length; k++) { dif = Math.Max(dif, Math.Max(Math.Abs(pa[k].r - pr[k].r), Math.Max(Math.Abs(pa[k].g - pr[k].g), Math.Abs(pa[k].b - pr[k].b)))); if (pa[k].r + pa[k].g + pa[k].b > 0) acesos++; }
            mr.SetFloat("_MainTex_Rot", 30f); var p30 = Render(); int dif30 = 0; for (int k = 0; k < pa.Length; k++) dif30 = Math.Max(dif30, Math.Abs(pa[k].r - p30[k].r) + Math.Abs(pa[k].g - p30[k].g));
            det.Add($"{s}: pixels acesos {acesos}/{pa.Length}, dif. máx. θ=0 {dif}, dif. com θ=30 (discrimina) {dif30}");
            if (dif > 1 || acesos < 100 || dif30 == 0) c1 = false;
        }
        foreach (var d in det) L("  C1 " + d);
        Crit("C1 controle (θ=0 igual ao shader atual, com luz)", c1, ALVOS.Length + " shaders");
        UnityEngine.Object.DestroyImmediate(esfera); UnityEngine.Object.DestroyImmediate(dl.gameObject); UnityEngine.Object.DestroyImmediate(pl.gameObject);

        // ---------------- C2 estático: textura que codifica o UV
        RenderSettings.ambientLight = Color.black;
        var uvt = new Texture2D(256, 256, TextureFormat.RGBA32, false, true) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Point };
        var px = new Color32[256 * 256]; for (int y = 0; y < 256; y++) for (int x = 0; x < 256; x++) px[y * 256 + x] = new Color32((byte)x, (byte)y, 0, 255);
        uvt.SetPixels32(px); uvt.Apply();
        var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        var mat = new Material(Shader.Find("normal_blendOneOne_zwriteOff_cullOff (rot)")) { mainTexture = uvt };
        mat.SetColor("_Color", Color.black); mat.SetColor("_AmbColor", Color.black); mat.SetColor("_Emission", new Color(0.5f, 0.5f, 0.5f, 0.5f));
        quad.GetComponent<Renderer>().sharedMaterial = mat;
        double Erro(Color32[] p, double th, double pvx, double pvy, double ox, double oy, double sinal, bool depois) {
            double e = 0, a = th * Math.PI / 180 * sinal, c = Math.Cos(a), s = Math.Sin(a);
            for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) {
                double u = (i + 0.5) / N, v = (j + 0.5) / N, uu, vv;
                if (depois) { double du = u + ox - pvx, dv = v + oy - pvy; uu = pvx + c * du - s * dv; vv = pvy + s * du + c * dv; }
                else { double du = u - pvx, dv = v - pvy; uu = pvx + c * du - s * dv + ox; vv = pvy + s * du + c * dv + oy; }
                var q = p[j * N + i]; double mu = (q.r + 0.5) / 256, mv = (q.g + 0.5) / 256;
                double Circ(double x, double m) { double f = x - Math.Floor(x); double d = Math.Abs(f - m); return Math.Min(d, 1 - d); }
                e = Math.Max(e, Math.Max(Circ(uu, mu), Circ(vv, mv)));
            }
            return e * 256;   // em texels
        }
        var casos = new (double th, double pvx, double pvy, double ox, double oy)[] { (0, 0.5, 0.5, 0, 0), (320, 0.5, 0.5, 0, 0), (30, 0, 0, 0.1, 0.2) };
        bool c2 = true;
        foreach (var k in casos) {
            mat.SetFloat("_MainTex_Rot", (float)k.th); mat.SetVector("_MainTex_Pivot", new Vector4((float)k.pvx, (float)k.pvy, 0, 0)); mat.SetTextureOffset("_MainTex", new Vector2((float)k.ox, (float)k.oy));
            var p = Render();
            double e = Erro(p, k.th, k.pvx, k.pvy, k.ox, k.oy, 1, true), eInv = Erro(p, k.th, k.pvx, k.pvy, k.ox, k.oy, -1, true), eOrd = Erro(p, k.th, k.pvx, k.pvy, k.ox, k.oy, 1, false);
            L($"  C2 θ={k.th} pivô=({k.pvx};{k.pvy}) offset=({k.ox};{k.oy}): erro máx. {e:F3} texel; sentido contrário {eInv:F1}; ordem contrária {eOrd:F1}; pixel (0,0) = ({p[0].r},{p[0].g}), pixel (63,63) = ({p[N*N-1].r},{p[N*N-1].g})");
            if (e > 2) c2 = false;
        }
        Crit("C2 estático (UV lido do pixel = fórmula)", c2, "tolerância 2 texels de 256");

        // ---------------- C3 curva _MainTex.rotation (chaves reais da 1ª curva do CharacterSelection)
        var c25 = new Clip25 { Name = "nif-default" };
        c25.Floats.Add(new Clip25.FloatCurve25 { Path = "", Attribute = "_MainTex.rotation", ClassId = 21, T = new[] { 0f, 1.3333333730697632f }, V = new[] { 0f, 360f }, In = new[] { 270f, 270.000244140625f }, Out = new[] { 270f, 270.000244140625f } });
        var clip = new AnimationClip { legacy = true, name = "nif-default" }; Conv.CurvasDeMaterial(c25, clip);
        var lig = AnimationUtility.GetCurveBindings(clip); L("  C3 ligações: " + string.Join(", ", lig.Select(b => b.type.Name + " " + b.propertyName)));
        mat.SetTextureOffset("_MainTex", Vector2.zero); mat.SetFloat("_MainTex_Rot", 0f); mat.SetVector("_MainTex_Pivot", new Vector4(0.25f, 0.75f, 0, 0));
        var an = quad.AddComponent<Animation>(); an.AddClip(clip, "rot"); var st = an["rot"];
        float t3 = 0.33333334f; st.enabled = true; st.time = t3; st.weight = 1f; an.Sample(); st.enabled = false;
        var mpb = new MaterialPropertyBlock(); quad.GetComponent<Renderer>().GetPropertyBlock(mpb);
        double H(double t, double t0, double t1, double p0, double p1, double m0, double m1) { double dt = t1 - t0, s = (t - t0) / dt, s2 = s * s, s3 = s2 * s; return (2 * s3 - 3 * s2 + 1) * p0 + (s3 - 2 * s2 + s) * dt * m0 + (-2 * s3 + 3 * s2) * p1 + (s3 - s2) * dt * m1; }
        double esp = H(t3, 0, 1.3333333730697632, 0, 360, 270, 270.000244140625);
        float lido = mpb.GetFloat("_MainTex_Rot"); var pivo = mat.GetVector("_MainTex_Pivot");
        var p3 = Render(); double e3 = Erro(p3, esp, 0.25, 0.75, 0, 0, 1, true);
        L($"  C3 θ no bloco = {lido:F4} (esperado {esp:F4} pela Hermite); pivô do material ({pivo.x};{pivo.y}); bloco tem pivô: {mpb.HasVector("_MainTex_Pivot")}; erro do pixel {e3:F3} texel");
        Crit("C3 curva (θ animado no bloco, pivô intacto, pixel = fórmula)", lig.Length == 1 && Math.Abs(lido - esp) < 0.01 && Math.Abs(pivo.x - 0.25f) < 1e-6 && Math.Abs(pivo.y - 0.75f) < 1e-6 && !mpb.HasVector("_MainTex_Pivot") && e3 <= 2, "");

        // ---------------- C4 _FatFactor: 10 curvas por índice → 1 ligação; sequência do ActorSkinCombiner
        Conv.Contador.Clear();
        var shape = new Clip25 { Name = "shape" };
        float[] T = { 0f, 0.5f, 1f }, V = { 0.007499999832361937f, 0f, -0.007799999788403511f }, S = { -0.014999999664723873f, -0.015300000086426735f, -0.015599999576807022f };
        for (int n = 0; n < 10; n++) shape.Floats.Add(new Clip25.FloatCurve25 { Path = "", Attribute = "[" + n + "]._FatFactor", ClassId = 21, T = T, V = V, In = S, Out = S });
        var clipS = new AnimationClip { legacy = true, name = "shape" }; Conv.CurvasDeMaterial(shape, clipS);
        var ligS = AnimationUtility.GetCurveBindings(clipS);
        L("  C4 ligações: " + string.Join(", ", ligS.Select(b => b.type.Name + " " + b.propertyName)) + "; contadores: " + string.Join("; ", Conv.Contador.Select(kv => kv.Key + "=" + kv.Value)));
        var corpo = new GameObject("m"); var osso = new GameObject("osso").transform; osso.parent = corpo.transform;
        var malha = new Mesh { vertices = new[] { new Vector3(-0.5f, -0.5f, 0), new Vector3(0.5f, -0.5f, 0), new Vector3(0.5f, 0.5f, 0), new Vector3(-0.5f, 0.5f, 0) }, subMeshCount = 2 };
        malha.SetTriangles(new[] { 0, 2, 1 }, 0); malha.SetTriangles(new[] { 0, 3, 2 }, 1);
        malha.boneWeights = Enumerable.Repeat(new BoneWeight { boneIndex0 = 0, weight0 = 1 }, 4).ToArray(); malha.bindposes = new[] { Matrix4x4.identity };
        var smr = corpo.AddComponent<SkinnedMeshRenderer>(); smr.sharedMesh = malha; smr.bones = new[] { osso };
        var fat = Shader.Find("Spike/Fat"); smr.sharedMaterials = new[] { new Material(fat), new Material(fat) };
        var anS = corpo.AddComponent<Animation>(); anS.AddClip(clipS, "shape");
        anS["shape"].wrapMode = WrapMode.ClampForever;
        var st2 = anS["shape"]; st2.enabled = true; st2.normalizedTime = 0.25f; st2.layer = 100; st2.weight = 1f; anS.Sample(); st2.enabled = false;
        var b4 = new MaterialPropertyBlock(); smr.GetPropertyBlock(b4); float f4 = b4.GetFloat("_FatFactor");
        var b40 = new MaterialPropertyBlock(); smr.GetPropertyBlock(b40, 0); var b41 = new MaterialPropertyBlock(); smr.GetPropertyBlock(b41, 1);
        double esp4 = H(0.25, 0, 0.5, V[0], V[1], S[0], S[1]);
        L($"  C4 _FatFactor no bloco do renderer = {f4:F7} (esperado {esp4:F7}); bloco por material 0 vazio {b40.isEmpty}, 1 vazio {b41.isEmpty}; materiais {smr.sharedMaterials.Length}");
        // C4b: a ordem real do Update liga height e shape juntos (camada 100, peso 1 cada); height tem as 10 curvas com valor 0
        var height = new Clip25 { Name = "height" };
        for (int n = 0; n < 10; n++) height.Floats.Add(new Clip25.FloatCurve25 { Path = "", Attribute = "[" + n + "]._FatFactor", T = new[] { 0f, 1f }, V = new[] { 0f, 0f }, In = new[] { 0f, 0f }, Out = new[] { 0f, 0f } });
        var clipH = new AnimationClip { legacy = true, name = "height" }; Conv.CurvasDeMaterial(height, clipH); anS.AddClip(clipH, "height");
        smr.SetPropertyBlock(null);
        var sh_ = anS["height"]; var ss_ = anS["shape"];
        sh_.enabled = true; sh_.normalizedTime = 0.5f; sh_.layer = 100; sh_.weight = 1f; ss_.enabled = true; ss_.normalizedTime = 0.25f; ss_.layer = 100; ss_.weight = 1f;
        anS.Sample(); sh_.enabled = false; ss_.enabled = false;
        var b4b = new MaterialPropertyBlock(); smr.GetPropertyBlock(b4b);
        L($"  C4b height e shape juntos: _FatFactor = {b4b.GetFloat("_FatFactor"):F7} (shape sozinho {esp4:F7}; metade {esp4 / 2:F7}) — informativo, mesma mistura de camada nos dois motores é hipótese");
        // divergência proposital: o índice 3 diferente vira perda contada
        Conv.Contador.Clear(); var shape2 = new Clip25 { Name = "shape" };
        for (int n = 0; n < 10; n++) shape2.Floats.Add(new Clip25.FloatCurve25 { Path = "", Attribute = "[" + n + "]._FatFactor", T = T, V = n == 3 ? new[] { 1f, 0f, 0f } : V, In = S, Out = S });
        Conv.CurvasDeMaterial(shape2, new AnimationClip { legacy = true });
        string cont2 = string.Join("; ", Conv.Contador.Select(kv => kv.Key + "=" + kv.Value)); L("  C4 com o índice 3 diferente: " + cont2);
        Crit("C4 _FatFactor (10 curvas → 1 ligação; valor na sequência do ActorSkinCombiner)", ligS.Length == 1 && ligS[0].propertyName == "material._FatFactor" && Math.Abs(f4 - esp4) < 1e-6 && cont2.Contains("diferente (perda): [3]._FatFactor=1"), "");

        // ---------------- C6 skybox RenderFX/Skybox traduzido
        UnityEngine.Object.DestroyImmediate(quad); UnityEngine.Object.DestroyImmediate(corpo);
        Texture2D Face(int id, TextureWrapMode w) { var t = new Texture2D(256, 256, TextureFormat.RGBA32, false, true) { wrapMode = w, filterMode = FilterMode.Point };
            var q = new Color32[256 * 256]; for (int y = 0; y < 256; y++) for (int x = 0; x < 256; x++) q[y * 256 + x] = new Color32((byte)x, (byte)y, (byte)(40 + id * 30), 255); t.SetPixels32(q); t.Apply(); return t; }
        string[] faces = { "_FrontTex", "_BackTex", "_LeftTex", "_RightTex", "_UpTex", "_DownTex" };
        var nosso = new Material(Shader.Find("RenderFX/Skybox (rot)")); var deles = new Material(Shader.Find("Skybox/6 Sided"));
        L("  C6 shader traduzido: " + (nosso.shader ? nosso.shader.name : "nulo") + ", passes " + nosso.passCount + ", suportado " + nosso.shader.isSupported + "; tem _UpTex_Rot " + nosso.HasProperty("_UpTex_Rot"));
        for (int f = 0; f < 6; f++) { var t = Face(f, f == 4 ? TextureWrapMode.Repeat : TextureWrapMode.Clamp); nosso.SetTexture(faces[f], t); deles.SetTexture(faces[f], t); }
        nosso.SetColor("_Tint", new Color(0.5f, 0.5f, 0.5f, 0.5f)); deles.SetColor("_Tint", new Color(0.5f, 0.5f, 0.5f, 0.5f)); deles.SetFloat("_Exposure", 1f); deles.SetFloat("_Rotation", 0f);
        cam.orthographic = false; cam.fieldOfView = 90f; cam.transform.position = Vector3.zero; cam.clearFlags = CameraClearFlags.Skybox;
        var sky = cam.gameObject.AddComponent<Skybox>();
        var dirs = new (string n, Quaternion q)[] { ("frente", Quaternion.identity), ("trás", Quaternion.Euler(0, 180, 0)), ("esquerda", Quaternion.Euler(0, -90, 0)), ("direita", Quaternion.Euler(0, 90, 0)), ("cima", Quaternion.Euler(-90, 0, 0)), ("baixo", Quaternion.Euler(90, 0, 0)) };
        bool c6a = true; var d6 = new List<string>();
        foreach (var dr in dirs) {
            cam.transform.rotation = dr.q; sky.material = nosso; var pn = Render(); sky.material = deles; var pd = Render();
            int dmax = 0; for (int k = 0; k < pn.Length; k++) dmax = Math.Max(dmax, Math.Max(Math.Abs(pn[k].r - pd[k].r), Math.Max(Math.Abs(pn[k].g - pd[k].g), Math.Abs(pn[k].b - pd[k].b))));
            int face = (pn[N / 2 * N + N / 2].b - 40 + 15) / 30; d6.Add($"{dr.n}: face no centro {face}, dif. máx. com Skybox/6 Sided {dmax}"); if (dmax > 1) c6a = false;
        }
        L("  C6a " + string.Join("; ", d6));
        Crit("C6a skybox θ=0, tint 0,5: mesmas faces e pixels do Skybox/6 Sided", c6a, "6 direções");
        // C6b: rotação do _UpTex (180 e 270, pivô (0;0), Repeat como os originais), lida pelo UV do pixel
        cam.transform.rotation = Quaternion.Euler(-90, 0, 0); sky.material = nosso; nosso.SetFloat("_UpTex_Rot", 0f); var p0 = Render();
        bool c6b = true;
        foreach (float th in new[] { 180f, 270f }) {
            nosso.SetFloat("_UpTex_Rot", th); nosso.SetVector("_UpTex_Pivot", Vector4.zero); var pr = Render();
            double a = th * Math.PI / 180, c = Math.Cos(a), sn = Math.Sin(a), e = 0, eInv = 0;
            for (int k = 0; k < pr.Length; k++) {
                double u = (p0[k].r + 0.5) / 256, v = (p0[k].g + 0.5) / 256, mu = (pr[k].r + 0.5) / 256, mv = (pr[k].g + 0.5) / 256;
                double Circ(double x, double m) { double fr = x - Math.Floor(x); double dd = Math.Abs(fr - m); return Math.Min(dd, 1 - dd); }
                e = Math.Max(e, Math.Max(Circ(c * u - sn * v, mu), Circ(sn * u + c * v, mv))); eInv = Math.Max(eInv, Math.Max(Circ(c * u + sn * v, mu), Circ(-sn * u + c * v, mv)));
            }
            L($"  C6b _UpTex_Rot={th}: erro máx. {e * 256:F2} texel (sentido contrário {eInv * 256:F1})");
            if (e * 256 > 2.5) c6b = false;   // o UV de referência já vem quantizado do render com θ=0
        }
        Crit("C6b skybox _UpTex girado (180 e 270) = fórmula", c6b, "");
        // C6c: tint do 2.5 = soma com sinal (tex + tint - 0,5); tint do material Skybox original (0,5; 0,589; 0,5; 1,5)
        nosso.SetFloat("_UpTex_Rot", 0f); nosso.SetColor("_Tint", new Color(0.5f, 0.589189350605011f, 0.5f, 1.5f)); var pt = Render();
        double dR = 0, dG = 0, dB = 0; int nn = 0; for (int k = 0; k < pt.Length; k++) if (p0[k].g < 200) { dR += pt[k].r - p0[k].r; dG += pt[k].g - p0[k].g; dB += pt[k].b - p0[k].b; nn++; }
        L($"  C6c tint: diferença média R {dR / nn:F2}, G {dG / nn:F2} (esperado {0.089189350605011 * 255:F2}), B {dB / nn:F2}; pixels {nn}");
        Crit("C6c tint como soma com sinal", Math.Abs(dR / nn) < 0.6 && Math.Abs(dB / nn) < 0.6 && Math.Abs(dG / nn - 0.089189350605011 * 255) < 1.0, "");

        // ---------------- C5 tradução do atributo
        var at = new[] { "_MainTex.rotation", "[3]._FatFactor", "_FatFactor", "_MainTex.offset.y", "_Color.r", "[x]._A", "_MainTex.qualquer" };
        string r5 = string.Join("; ", at.Select(a => a + " → " + (Conv.PropriedadeDeMaterial(a) ?? "null"))); L("  C5 " + r5);
        Crit("C5 PropriedadeDeMaterial", Conv.PropriedadeDeMaterial("_MainTex.rotation") == "material._MainTex_Rot" && Conv.PropriedadeDeMaterial("[3]._FatFactor") == "material._FatFactor"
            && Conv.PropriedadeDeMaterial("_MainTex.offset.y") == "material._MainTex_ST.w" && Conv.PropriedadeDeMaterial("[x]._A") == null && Conv.PropriedadeDeMaterial("_MainTex.qualquer") == null, "");
    }
}
