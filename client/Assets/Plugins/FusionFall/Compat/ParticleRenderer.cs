// Parte da camada de compatibilidade Unity 2.5 -> Unity 6 (ver Compat25.cs).
// Um arquivo por classe: o Unity só liga um componente salvo numa cena a um script
// cujo arquivo tem o nome da classe.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

// API própria do Unity do FusionFall: o ParticleRenderer original (classe 26) salva m_WidthCurve, m_HeightCurve
// e m_RotationCurve; o ParticleEmitterController grava uvTiles. As curvas têm o tempo na idade normalizada da
// partícula (0 a 1). Cada gravação repassa ao ParticleSystem do mesmo objeto (tests/bench/2026-11-19-particulas).
public class ParticleRenderer : MonoBehaviour
{
    [SerializeField, FormerlySerializedAs("widthCurve")] AnimationCurve m_WidthCurve = new AnimationCurve();
    [SerializeField, FormerlySerializedAs("heightCurve")] AnimationCurve m_HeightCurve = new AnimationCurve();
    [SerializeField, FormerlySerializedAs("rotationCurve")] AnimationCurve m_RotationCurve = new AnimationCurve();
    [SerializeField, FormerlySerializedAs("uvTiles")] Rect[] m_UvTiles = new Rect[0];

    // Largura e altura: tamanho por idade, multiplicado pelo tamanho do Emit. Altura vazia = segue a largura.
    public AnimationCurve widthCurve { get => m_WidthCurve; set { m_WidthCurve = value ?? new AnimationCurve(); Repassa(); } }
    public AnimationCurve heightCurve { get => m_HeightCurve; set { m_HeightCurve = value ?? new AnimationCurve(); Repassa(); } }
    // Rotação: ângulo em graus por idade.
    public AnimationCurve rotationCurve { get => m_RotationCurve; set { m_RotationCurve = value ?? new AnimationCurve(); Repassa(); } }
    // Quadros em UV (x, y, largura, altura), trocados ao longo da vida como o UV Animation.
    public Rect[] uvTiles { get => m_UvTiles; set { m_UvTiles = value ?? new Rect[0]; Repassa(); } }

    public int uvAnimationXTile = 1, uvAnimationYTile = 1;
    public float uvAnimationCycles = 1f;
    public float lengthScale, velocityScale, cameraVelocityScale, maxParticleSize = 0.25f;
    public Material[] materials = new Material[0];

    void OnEnable() => Repassa();

    public void Repassa()
    {
        var ps = GetComponent<ParticleSystem>();
        if (ps != null) Repassa(ps);
    }

    public void Repassa(ParticleSystem ps)
    {
        RepassaTamanho(ps);
        RepassaRotacao(ps);
        RepassaQuadros(ps);
    }

    void RepassaTamanho(ParticleSystem ps)
    {
        var sz = ps.sizeOverLifetime;
        if (m_WidthCurve == null || m_WidthCurve.length == 0) { if (sz.separateAxes) { sz.enabled = false; sz.separateAxes = false; } return; }
        var altura = m_HeightCurve != null && m_HeightCurve.length > 0 ? m_HeightCurve : m_WidthCurve;
        sz.enabled = true; sz.separateAxes = true;
        sz.x = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(m_WidthCurve.keys));
        sz.y = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(altura.keys));
        sz.z = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(m_WidthCurve.keys));
    }

    // O Unity 6 não tem ângulo por idade: ângulo inicial = curva(0); velocidade angular = derivada / vida.
    // As 218 curvas do original são lineares por trecho, então a derivada é constante em cada trecho.
    void RepassaRotacao(ParticleSystem ps)
    {
        var rot = ps.rotationOverLifetime;
        var m = ps.main;
        if (m_RotationCurve == null || m_RotationCurve.length == 0) { if (rot.enabled) { rot.enabled = false; m.startRotation = 0f; } return; }
        var k = m_RotationCurve.keys;
        m.startRotation = k[0].value * Mathf.Deg2Rad;
        float vida = Vida(ps);
        if (k.Length < 2 || vida <= 0f) { rot.enabled = false; return; }
        rot.enabled = true; rot.separateAxes = false;
        float escala = Mathf.Deg2Rad / vida;
        if (k.Length == 2)
        {
            float dt = k[1].time - k[0].time;
            rot.z = dt > 0f ? (k[1].value - k[0].value) / dt * escala : 0f;
            return;
        }
        var degraus = new List<Keyframe>();
        for (int i = 0; i < k.Length - 1; i++)
        {
            float dt = k[i + 1].time - k[i].time;
            if (dt <= 0f) continue;
            float s = (k[i + 1].value - k[i].value) / dt;
            degraus.Add(new Keyframe(k[i].time, s, 0f, 0f));
            degraus.Add(new Keyframe(Mathf.Max(k[i].time, k[i + 1].time - 1e-4f), s, 0f, 0f));
        }
        rot.z = new ParticleSystem.MinMaxCurve(escala, new AnimationCurve(degraus.ToArray()));
    }

    // Vida de cada partícula: o ParticleEmitterController emite com lifeTime; sem ele, a energia do emissor.
    float Vida(ParticleSystem ps)
    {
        var pec = GetComponent<ParticleEmitterController>();
        if (pec != null && pec.lifeTime > 0f) return pec.lifeTime;
        var e = GetComponent<ParticleEmitter>();
        if (e != null && e.maxEnergy > 0f) return e.maxEnergy;
        return ps.main.startLifetime.constantMax;
    }

    static readonly Dictionary<(Texture2D, string), Sprite[]> quadros = new Dictionary<(Texture2D, string), Sprite[]>();

    void RepassaQuadros(ParticleSystem ps)
    {
        var ts = ps.textureSheetAnimation;
        if (m_UvTiles == null || m_UvTiles.Length == 0)
        {
            if (ts.mode == ParticleSystemAnimationMode.Sprites)
            {
                while (ts.spriteCount > 0) ts.RemoveSprite(0);
                ts.mode = ParticleSystemAnimationMode.Grid;
                ts.enabled = uvAnimationXTile * uvAnimationYTile > 1;
            }
            return;
        }
        var psr = GetComponent<ParticleSystemRenderer>();
        var tex = psr != null && psr.sharedMaterial != null ? psr.sharedMaterial.mainTexture as Texture2D : null;
        if (tex == null) return;
        var chave = (tex, string.Join(";", System.Array.ConvertAll(m_UvTiles, r => r.ToString("R"))));
        if (!quadros.TryGetValue(chave, out var sprites) || sprites[0] == null)
            quadros[chave] = sprites = System.Array.ConvertAll(m_UvTiles, r => Sprite.Create(tex, RetanguloEmPixels(r, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect));
        ts.enabled = true;
        ts.mode = ParticleSystemAnimationMode.Sprites;
        while (ts.spriteCount > 0) ts.RemoveSprite(0);
        foreach (var s in sprites) ts.AddSprite(s);
        ts.frameOverTime = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0f, 1f, 1f));
        ts.cycleCount = Mathf.Max(1, Mathf.RoundToInt(uvAnimationCycles));
    }

    // Quadro em UV -> retângulo em pixels dentro da textura. Os retângulos do original passam de 1 em v
    // (textura em repetição); o quadro é deslocado por inteiros, ancorado no canto superior esquerdo, e tem
    // pelo menos 1 pixel (quadro de tamanho 0 = um texel).
    public static Rect RetanguloEmPixels(Rect uv, int w, int h)
    {
        float esq = uv.x - Mathf.Floor(uv.x);
        float topo = uv.y + uv.height; topo -= Mathf.Ceil(topo) - 1f;
        float x0 = Mathf.Clamp(Mathf.Round(esq * w), 0f, w - 1f), y1 = Mathf.Clamp(Mathf.Round(topo * h), 1f, h);
        float lw = Mathf.Clamp(Mathf.Round(uv.width * w), 1f, w - x0), lh = Mathf.Clamp(Mathf.Round(uv.height * h), 1f, y1);
        return new Rect(x0, y1 - lh, lw, lh);
    }
}
