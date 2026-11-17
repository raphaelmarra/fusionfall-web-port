// Parte da camada de compatibilidade Unity 2.5 -> Unity 6 (ver Compat25.cs).
// Um arquivo por classe: o Unity só liga um componente salvo numa cena a um script
// cujo arquivo tem o nome da classe.
using UnityEngine;

// Partículas legadas (removidas no Unity 2018.3). O conversor (S5Tile.Nativo, classes 15, 12 e 26)
// cria um ParticleSystem com os dados do original e põe este componente no mesmo objeto. O código do
// jogo continua usando a API antiga; este componente repassa os comandos ao ParticleSystem.
public class ParticleEmitter : MonoBehaviour
{
    public bool emit = true;
    public float minSize, maxSize, minEnergy, maxEnergy, minEmission, maxEmission;
    public Vector3 worldVelocity, localVelocity, rndVelocity;
    public bool useWorldSpace, oneShot;

    ParticleSystem ps;
    bool? ultEmit;
    float ultMinE = float.NaN, ultMaxE = float.NaN;
    bool teveParticulas;

    ParticleSystem Ps => ps != null ? ps : (ps = GetComponent<ParticleSystem>());
    public int particleCount => Ps != null ? Ps.particleCount : 0;

    void Update()
    {
        var p = Ps;
        if (p == null) return;
        if (ultEmit != emit)
        {
            var em = p.emission; em.enabled = emit;
            if (emit && !p.isPlaying) p.Play();
            ultEmit = emit;
        }
        if (minEnergy != ultMinE || maxEnergy != ultMaxE)
        {
            var m = p.main; m.startLifetime = new ParticleSystem.MinMaxCurve(minEnergy, maxEnergy);
            ultMinE = minEnergy; ultMaxE = maxEnergy;
        }
        // autodestruct do ParticleAnimator legado: some quando parou de emitir e não sobrou partícula
        if (p.particleCount > 0) teveParticulas = true;
        var an = GetComponent<ParticleAnimator>();
        if (an != null && an.autodestruct && teveParticulas && !emit && p.particleCount == 0) Destroy(gameObject);
    }

    public void Emit() { if (Ps != null) Ps.Emit(Mathf.RoundToInt(Random.Range(minEmission, maxEmission))); }
    public void Emit(int count) { if (Ps != null) Ps.Emit(count); }

    // Uma partícula com posição, velocidade, tamanho, energia e cor (ParticleEmitterController).
    public void Emit(Vector3 pos, Vector3 velocity, float size, float energy, Color color)
    {
        var p = Ps;
        if (p == null) return;
        if (p.main.simulationSpace == ParticleSystemSimulationSpace.Local)
        {
            pos = transform.InverseTransformPoint(pos);
            velocity = transform.InverseTransformDirection(velocity);
        }
        p.Emit(new ParticleSystem.EmitParams { position = pos, velocity = velocity, startSize = size, startLifetime = energy, startColor = color }, 1);
        teveParticulas = true;
    }

    public void ClearParticles() { if (Ps != null) Ps.Clear(); }
}
