using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class Spike
{
    public static void Nivel()
    {
        Debug.Log("[spike] stripping WebGL = " + PlayerSettings.GetManagedStrippingLevel(NamedBuildTarget.WebGL) +
                  "; stripEngineCode = " + PlayerSettings.stripEngineCode);
    }

    public static void Editor()
    {
        var a = new GameObject("alvo").AddComponent<Alvo>();
        a.gameObject.SendMessage("SetAvatar", null);
        Debug.Log("[spike] editor SendMessage(null): chamadas=" + a.chamadas);
    }

    public static void Build()
    {
        Nivel();
        string saida = System.Environment.GetEnvironmentVariable("SAIDA") ?? "Build";
        var cena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        new GameObject("teste").AddComponent<Teste>();
        Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(cena, "Assets/Scenes/Spike.unity");
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        PlayerSettings.WebGL.template = "APPLICATION:Default";
        var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/Spike.unity" },
            locationPathName = saida,
            target = BuildTarget.WebGL,
            options = BuildOptions.Development,
        });
        Debug.Log("[spike] build " + r.summary.result + " " + r.summary.totalSize + " bytes");
    }
}
