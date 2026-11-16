// Parte da camada de compatibilidade Unity 2.5 -> Unity 6 (ver Compat25.cs).
// Um arquivo por classe: o Unity só liga um componente salvo numa cena a um script
// cujo arquivo tem o nome da classe.
using UnityEngine;

public class ParticleRenderer : MonoBehaviour
{
    public AnimationCurve widthCurve = new AnimationCurve();
    public AnimationCurve heightCurve = new AnimationCurve();
    public AnimationCurve rotationCurve = new AnimationCurve();
    public Rect[] uvTiles = new Rect[0];
    public int uvAnimationXTile = 1, uvAnimationYTile = 1;
    public float uvAnimationCycles = 1f;
    public float lengthScale, velocityScale, cameraVelocityScale, maxParticleSize = 0.25f;
    public Material[] materials = new Material[0];
}
