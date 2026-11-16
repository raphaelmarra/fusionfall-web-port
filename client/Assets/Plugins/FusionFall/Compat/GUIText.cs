// Parte da camada de compatibilidade Unity 2.5 -> Unity 6 (ver Compat25.cs).
// Um arquivo por classe: o Unity só liga um componente salvo numa cena a um script
// cujo arquivo tem o nome da classe.
using UnityEngine;

// GUIText saiu no Unity 2019. Guarda os campos para o código compilar; o desenho
// na tela entra na camada de interface da Fase 1.
public class GUIText : MonoBehaviour
{
    public string text = "";
    public Color color = Color.white;
    public Font font;
    public Material material;
    public int fontSize;
    public FontStyle fontStyle;
    public TextAnchor anchor;
    public TextAlignment alignment;
    public Vector2 pixelOffset;
    public float lineSpacing = 1f, tabSize = 4f;
    public bool richText = true;
    public bool HitTest(Vector3 posicaoTela) => false;
    public Rect GetScreenRect() => default;
}
