using System;
using System.Collections;
using System.Diagnostics;
using System.Reflection;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.Text;
using Debug = UnityEngine.Debug;

public class Teste : MonoBehaviour
{
    static bool bFlag;
    static void Log(string s) => Debug.Log("[spike] " + s);

    static IEnumerator Espera()   // como GameFrame.SetLocalState: cede um pedido de rede
    {
        var r = UnityEngine.Networking.UnityWebRequest.Get("index.html");
        yield return r.SendWebRequest();
        bFlag = true;
    }

    void Awake()
    {
        // T1: Thread.Sleep
        var sw = Stopwatch.StartNew(); float t0 = Time.realtimeSinceStartup;
        Thread.Sleep(1000);
        Log($"T1 Thread.Sleep(1000): stopwatch {sw.ElapsedMilliseconds} ms, realtime {(Time.realtimeSinceStartup - t0) * 1000f:0} ms");
        // T2: laço do GameFrame.Awake, copiado
        sw.Restart();
        StartCoroutine(Espera());
        int num = 0, voltas = 0;
        while (!bFlag) { voltas++; num++; Thread.Sleep(1000); if (num > 0) break; }
        Log($"T2 laço GameFrame: {voltas} volta(s), {sw.ElapsedMilliseconds} ms, bFlag={bFlag}, Awake segue");
        // T3: espera ocupada proposta
        int f0 = Time.frameCount; sw.Restart(); t0 = Time.realtimeSinceStartup;
        Compat25.Dorme(2000);
        Log($"T3 Compat25.Dorme(2000): stopwatch {sw.ElapsedMilliseconds} ms, realtime {(Time.realtimeSinceStartup - t0) * 1000f:0} ms, frames no meio {Time.frameCount - f0}");
    }

    IEnumerator Start()
    {
        // T4: SendMessage com null
        var alvo = new GameObject("alvo").AddComponent<Alvo>();
        alvo.gameObject.SendMessage("SetAvatar", null);
        Log($"T4a SendMessage(\"SetAvatar\", null): chamadas={alvo.chamadas}");
        alvo.gameObject.SendMessage("SetAvatar", (Transform)null);
        Log($"T4b SendMessage(\"SetAvatar\", (Transform)null): chamadas={alvo.chamadas}");
        alvo.gameObject.SendMessage("SetAvatar", alvo.transform);
        Log($"T4c SendMessage(\"SetAvatar\", transform): chamadas={alvo.chamadas} null={alvo.recebeuNull}");
        // T5: LoadSceneAsync de cena fora do build
        AsyncOperation op = null;
        try { op = SceneManager.LoadSceneAsync("Map_03_11", LoadSceneMode.Additive); } catch (Exception e) { Log("T5 exceção " + e.GetType().Name); }
        Log($"T5 LoadSceneAsync(cena fora do build) = {(op == null ? "null" : "op")}");
        // T6: alvos de reflexão do FontesBitmap
        const BindingFlags tudo = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        Type rts = typeof(GUIStyle).Assembly.GetType("UnityEngine.RuntimeTextSettings");
        Log($"T6 RuntimeTextSettings={rts != null} defaultTextSettings={rts?.GetProperty("defaultTextSettings", tudo) != null} " +
            $"m_FontLookup={typeof(TextSettings).GetField("m_FontLookup", tudo) != null} InitializeFontReferenceLookup={typeof(TextSettings).GetMethod("InitializeFontReferenceLookup", tudo) != null} " +
            $"m_AtlasWidth={typeof(FontAsset).GetField("m_AtlasWidth", tudo) != null} m_AtlasHeight={typeof(FontAsset).GetField("m_AtlasHeight", tudo) != null} " +
            $"m_AtlasRenderMode={typeof(FontAsset).GetField("m_AtlasRenderMode", tudo) != null} m_AtlasPadding={typeof(FontAsset).GetField("m_AtlasPadding", tudo) != null}");
        yield return null;
        Log("FIM");
    }
}
