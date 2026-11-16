// Parte da camada de compatibilidade Unity 2.5 -> Unity 6 (ver Compat25.cs).
// Um arquivo por classe: o Unity só liga um componente salvo numa cena a um script
// cujo arquivo tem o nome da classe.
using UnityEngine;

// Partículas legadas, removidas no Unity 2018.3. Os campos seguem os nomes
// serializados nos assets (m_WidthCurve, m_HeightCurve, UV Animation...).
// O comportamento entra na Fase 2, na conversão para ParticleSystem.
public class ParticleEmitter : MonoBehaviour
{
    public bool emit = true;
    public float minSize, maxSize, minEnergy, maxEnergy, minEmission, maxEmission;
    public Vector3 worldVelocity, localVelocity, rndVelocity;
    public bool useWorldSpace;
    public int particleCount;

    public void Emit() { }
    public void Emit(int count) { }
    public void Emit(Vector3 pos, Vector3 velocity, float size, float energy, Color color) { }
    public void ClearParticles() { }
}
