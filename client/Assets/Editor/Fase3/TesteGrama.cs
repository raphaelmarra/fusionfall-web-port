using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Teste (2026-11-18): a grama de detalhe convertida aparece? Abre a cena do tile 13_02, põe a câmera sobre o
// ponto de grama mais densa (local x=362, z=422; 207 tufos em 20×20 m no original) e renderiza duas vezes:
// com e sem drawTreesAndFoliage. A diferença de pixels mede a grama desenhada.
//   Unity -batchmode -projectPath client -executeMethod TesteGrama.Roda -logFile ... -quit
public static class TesteGrama
{
    public static void Roda()
    {
        string saida = Path.Combine(Application.dataPath, "../../tests/bench/2026-11-18-terreno/teste-grama-editor");
        Directory.CreateDirectory(saida);
        var log = new System.Text.StringBuilder();
        EditorSceneManager.OpenScene("Assets/Convertido/Cenas/Map_13_02.unity");
        Terrain ter = Object.FindFirstObjectByType<Terrain>();
        if (ter == null) { File.WriteAllText(Path.Combine(saida, "resultado.txt"), "sem Terrain na cena\n"); EditorApplication.Exit(1); return; }
        var td = ter.terrainData;
        log.AppendLine($"terreno {td.name}: protótipos {td.detailPrototypes.Length}, resolução {td.detailResolution}, distância {ter.detailObjectDistance}, densidade {ter.detailObjectDensity}");
        int soma = 0; for (int k = 0; k < td.detailPrototypes.Length; k++) foreach (int v in td.GetDetailLayer(0, 0, td.detailResolution, td.detailResolution, k)) soma += v;
        log.AppendLine($"tufos no TerrainData: {soma}");
        Vector3 alvo = ter.transform.position + new Vector3(362f, 0f, 422f);
        alvo.y = ter.SampleHeight(alvo) + ter.transform.position.y;
        var go = new GameObject("camera-teste"); var cam = go.AddComponent<Camera>();
        cam.transform.position = alvo + new Vector3(0f, 2.5f, -8f); cam.transform.LookAt(alvo);
        cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black; cam.farClipPlane = 2000f;
        var rt = new RenderTexture(1024, 640, 24);
        cam.targetTexture = rt;
        Texture2D Render(bool grama)
        {
            ter.drawTreesAndFoliage = grama;
            cam.Render();
            RenderTexture.active = rt;
            var t = new Texture2D(1024, 640, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, 1024, 640), 0, 0); t.Apply();
            RenderTexture.active = null; return t;
        }
        // a primeira renderização prepara o cache de detalhes do terreno
        Render(true);
        var com = Render(true); var sem = Render(false);
        File.WriteAllBytes(Path.Combine(saida, "com-grama.png"), com.EncodeToPNG());
        File.WriteAllBytes(Path.Combine(saida, "sem-grama.png"), sem.EncodeToPNG());
        var a = com.GetPixels32(); var b = sem.GetPixels32(); int dif = 0;
        for (int i = 0; i < a.Length; i++) if (Mathf.Abs(a[i].r - b[i].r) + Mathf.Abs(a[i].g - b[i].g) + Mathf.Abs(a[i].b - b[i].b) > 12) dif++;
        log.AppendLine($"pixels diferentes com e sem grama: {dif} de {a.Length}");
        File.WriteAllText(Path.Combine(saida, "resultado.txt"), log.ToString());
        EditorApplication.Exit(0);
    }
}
