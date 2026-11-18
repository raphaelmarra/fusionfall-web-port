// Parte da camada de compatibilidade Unity 2.5 -> Unity 6 (item C05 de docs/CONTRATO.md, pacote U11).
// As fontes do FusionFall são de bitmap: atlas + retângulo de cada letra, desenhadas 1:1 em pixels.
// No Unity 6 o IMGUI desenha texto pelo TextCore, que pede um FontAsset e tenta montá-lo a partir do
// arquivo da fonte (que não existe) — daí os avisos "Unable to load font face" e o texto em fonte genérica.
// Este componente monta, em execução, um FontAsset de bitmap com o atlas e as letras originais e o registra
// na tabela que o IMGUI consulta (RuntimeTextSettings.defaultTextSettings.m_FontLookup).
// Geometria do 2.5 (medida em ChaletBook-Regular Small): eixo y a partir do topo da linha, para baixo;
// vert = (x, topo, largura, -altura). O conversor grava m_FontSize = distância do topo à linha de base,
// e o FontAsset usa o mesmo pointSize: escala 1:1, como no original.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.TextCore;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.TextCore.Text;

public class FontesBitmap : MonoBehaviour
{
    static readonly HashSet<int> vistas = new HashSet<int>();
    static Dictionary<int, FontAsset> tabela;
    static FieldInfo fLargura, fAltura, fModo, fMargem;
    static bool semTabela;
    float proxima;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Inicia()
    {
        var go = new GameObject("FontesBitmap") { hideFlags = HideFlags.HideAndDontSave };
        DontDestroyOnLoad(go);
        go.AddComponent<FontesBitmap>();
    }

    // As fontes chegam com os bundles (skins); o registro procura fontes novas duas vezes por segundo.
    void Update()
    {
        if (Time.unscaledTime < proxima) return;
        proxima = Time.unscaledTime + 0.5f;
        Registra();
    }

    void OnGUI() { if (Event.current.type == EventType.Layout) Registra(); }

    static void Registra()
    {
        if (semTabela || (tabela == null && !PreparaTabela())) return;
        foreach (Font f in Resources.FindObjectsOfTypeAll<Font>())
        {
            if (f == null || !vistas.Add(f.GetInstanceID())) continue;
            if (f.characterInfo == null || f.characterInfo.Length == 0 || f.material == null || !(f.material.mainTexture is Texture2D)) continue;
            try
            {
                FontAsset fa = Monta(f);
                if (fa != null) tabela[f.GetHashCode()] = fa;
            }
            catch (Exception e) { Debug.LogWarning("[fontes] " + f.name + ": " + e.Message); }
        }
    }

    static bool PreparaTabela()
    {
        const BindingFlags tudo = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        Type rts = typeof(GUIStyle).Assembly.GetType("UnityEngine.RuntimeTextSettings");
        var ts = rts?.GetProperty("defaultTextSettings", tudo)?.GetValue(null) as TextSettings;
        FieldInfo campo = typeof(TextSettings).GetField("m_FontLookup", tudo);
        fLargura = typeof(FontAsset).GetField("m_AtlasWidth", tudo);
        fAltura = typeof(FontAsset).GetField("m_AtlasHeight", tudo);
        fModo = typeof(FontAsset).GetField("m_AtlasRenderMode", tudo);
        fMargem = typeof(FontAsset).GetField("m_AtlasPadding", tudo);
        if (ts == null || campo == null || fLargura == null || fAltura == null || fModo == null)
        {
            semTabela = true;
            Debug.LogWarning("[fontes] tabela de fontes do IMGUI não encontrada; o texto fica com a fonte padrão");
            return false;
        }
        var d = campo.GetValue(ts) as Dictionary<int, FontAsset>;
        if (d == null)
        {
            d = new Dictionary<int, FontAsset>();
            campo.SetValue(ts, d);
            typeof(TextSettings).GetMethod("InitializeFontReferenceLookup", tudo)?.Invoke(ts, null);
        }
        tabela = d;
        return true;
    }

    static FontAsset Monta(Font f)
    {
        var atlas = (Texture2D)f.material.mainTexture;
        int L = atlas.width, A = atlas.height;
#pragma warning disable 618
        var letras = f.characterInfo.Select(c => (indice: c.index, uv: c.uv, vert: c.vert, avanco: c.width)).ToList();
#pragma warning restore 618
        // linha de base: a parte de baixo das maiúsculas e dígitos (no 2.5, y cresce para baixo a partir do topo da linha)
        var bases = letras.Where(l => (l.indice >= 'A' && l.indice <= 'Z' || l.indice >= '0' && l.indice <= '9') && l.vert.height != 0)
            .Select(l => Mathf.Min(l.vert.y, l.vert.y + l.vert.height)).ToList();
        float linhaDeBase = bases.Count > 0 ? bases.GroupBy(b => b).OrderByDescending(g => g.Count()).First().Key
                                            : letras.Select(l => Mathf.Min(l.vert.y, l.vert.y + l.vert.height)).DefaultIfEmpty(-f.fontSize).Max();
        float ascendente = -linhaDeBase;
        float descendente = letras.Select(l => Mathf.Min(l.vert.y, l.vert.y + l.vert.height) - linhaDeBase).DefaultIfEmpty(0).Min();

        var fa = ScriptableObject.CreateInstance<FontAsset>();
        fa.name = f.name + " (bitmap 2.5)";
        fLargura.SetValue(fa, L);
        fAltura.SetValue(fa, A);
        fModo.SetValue(fa, GlyphRenderMode.RASTER);
        fMargem?.SetValue(fa, 0);
        fa.atlasTextures = new[] { atlas };
        fa.atlasPopulationMode = AtlasPopulationMode.Static;
        fa.material = new Material(f.material) { name = fa.name };

        var porCodigo = new Dictionary<uint, Glyph>();
        uint id = 1;
        foreach (var l in letras)
        {
            Rect uv = l.uv; Rect v = l.vert;
            float ux = uv.x, uy = uv.y, uw = uv.width, uh = uv.height;
            if (uw < 0) { ux += uw; uw = -uw; }
            if (uh < 0) { uy += uh; uh = -uh; }
            float topo = Mathf.Max(v.y, v.y + v.height);
            var glifo = new Glyph(id++,
                new GlyphMetrics(Mathf.Abs(v.width), Mathf.Abs(v.height), v.x, topo - linhaDeBase, l.avanco),
                new GlyphRect(Mathf.RoundToInt(ux * L), Mathf.RoundToInt(uy * A), Mathf.RoundToInt(uw * L), Mathf.RoundToInt(uh * A)), 1f, 0);
            fa.glyphTable.Add(glifo);
            uint codigo = (uint)l.indice;
            if (!porCodigo.ContainsKey(codigo)) { porCodigo[codigo] = glifo; fa.characterTable.Add(new Character(codigo, glifo)); }
        }
        // m_ConvertCase do 2.5: fonte só de maiúsculas (ou só de minúsculas) desenha a outra caixa com as mesmas letras
        for (char c = 'a'; c <= 'z'; c++)
        {
            uint mi = c, ma = char.ToUpperInvariant(c);
            if (!porCodigo.ContainsKey(mi) && porCodigo.TryGetValue(ma, out Glyph g1)) fa.characterTable.Add(new Character(mi, g1));
            else if (!porCodigo.ContainsKey(ma) && porCodigo.TryGetValue(mi, out Glyph g2)) fa.characterTable.Add(new Character(ma, g2));
        }
        float altura = f.lineHeight > 0 ? f.lineHeight : ascendente - descendente;
        var fi = new FaceInfo
        {
            familyName = f.name, styleName = "Regular",
            pointSize = Mathf.Max(1, Mathf.RoundToInt(ascendente)),   // = S5.Mundo.TamanhoBitmap, gravado no fontSize dos estilos
            scale = 1f, lineHeight = altura,
            ascentLine = ascendente, capLine = ascendente, meanLine = ascendente * 0.6f,
            baseline = 0f, descentLine = descendente,
            underlineOffset = descendente * 0.5f, underlineThickness = 1f,
            strikethroughOffset = ascendente * 0.3f, strikethroughThickness = 1f,
            tabWidth = porCodigo.TryGetValue(' ', out Glyph esp) ? esp.metrics.horizontalAdvance * 4 : ascendente,
        };
        fa.faceInfo = fi;
        fa.ReadFontAssetDefinition();
        return fa;
    }
}
