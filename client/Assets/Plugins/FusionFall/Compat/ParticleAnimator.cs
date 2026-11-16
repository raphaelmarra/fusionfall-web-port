// Parte da camada de compatibilidade Unity 2.5 -> Unity 6 (ver Compat25.cs).
// Um arquivo por classe: o Unity só liga um componente salvo numa cena a um script
// cujo arquivo tem o nome da classe.
using UnityEngine;

public class ParticleAnimator : MonoBehaviour
{
    public bool doesAnimateColor, autodestruct;
    public Color[] colorAnimation = new Color[5];
    public Vector3 worldRotationAxis, localRotationAxis, rndForce, force;
    public float sizeGrow, damping;
}
