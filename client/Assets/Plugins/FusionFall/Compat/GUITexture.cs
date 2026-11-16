// Parte da camada de compatibilidade Unity 2.5 -> Unity 6 (ver Compat25.cs).
// Um arquivo por classe: o Unity só liga um componente salvo numa cena a um script
// cujo arquivo tem o nome da classe.
using UnityEngine;

// GUITexture saiu no Unity 2019. Guarda os campos para o código compilar; o desenho
// na tela entra na camada de interface da Fase 1.
public class GUITexture : MonoBehaviour
{
    public Texture texture;
    public Color color = Color.gray;
    public Rect pixelInset;
    public RectOffset border = new RectOffset();
    public bool HitTest(Vector3 posicaoTela) => false;
    public Rect GetScreenRect() => pixelInset;
}
