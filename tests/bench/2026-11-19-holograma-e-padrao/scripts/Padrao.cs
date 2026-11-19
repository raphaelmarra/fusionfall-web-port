// Item 3 (só leitura): o que o Unity 6 tem em «Library/unity default resources» nos IDs que o 2.5 usava.
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class Padrao
{
    static long Id(Object o) => AssetDatabase.TryGetGUIDAndLocalFileIdentifier(o, out string g, out long l) ? l : -1;
    public static void Roda()
    {
        var r = new StringBuilder();
        var todos = AssetDatabase.LoadAllAssetsAtPath("Library/unity default resources");
        r.AppendLine("objetos em unity default resources: " + todos.Length);
        foreach (var o in todos.OrderBy(Id))
        {
            long id = Id(o);
            if (o is Mesh m) r.AppendLine($"malha {id}\t{m.name}\tvert={m.vertexCount}\ttri={m.triangles.Length / 3}\tbounds={m.bounds}");
            else if ((id >= 11000 && id <= 11030) || (id >= 10100 && id <= 10110) || id < 300 || id == 12000 || id == 12001)
                r.AppendLine($"obj {id}\t{o.GetType().Name}\t{o.name}" + (o is Texture2D t ? $"\t{t.width}x{t.height} {t.format}" : ""));
        }
        var skin = EditorGUIUtility.GetBuiltinSkin(EditorSkin.Game);
        r.AppendLine("skin do jogo: " + skin.name + " id=" + Id(skin));
        void E(string nome, GUIStyle s)
        {
            foreach (var (st, v) in new[] { ("Normal", s.normal), ("Hover", s.hover), ("Active", s.active), ("Focused", s.focused), ("OnNormal", s.onNormal), ("OnHover", s.onHover), ("OnActive", s.onActive), ("OnFocused", s.onFocused) })
                if (v.background != null) r.AppendLine($"estilo {nome}.{st}\t{Id(v.background)}\t{v.background.name}\t{v.background.width}x{v.background.height}");
        }
        E("box", skin.box); E("button", skin.button); E("toggle", skin.toggle); E("window", skin.window); E("textField", skin.textField); E("textArea", skin.textArea);
        E("horizontalSlider", skin.horizontalSlider); E("horizontalSliderThumb", skin.horizontalSliderThumb); E("verticalSlider", skin.verticalSlider); E("verticalSliderThumb", skin.verticalSliderThumb);
        E("horizontalScrollbar", skin.horizontalScrollbar); E("horizontalScrollbarThumb", skin.horizontalScrollbarThumb); E("verticalScrollbar", skin.verticalScrollbar); E("verticalScrollbarThumb", skin.verticalScrollbarThumb);
        File.WriteAllText(System.Environment.GetEnvironmentVariable("PROVA_SAIDA") ?? "padrao.txt", r.ToString());
    }
}
