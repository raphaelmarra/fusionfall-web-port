// Fase 1: câmera em linha reta cruzando o mundo, com o CarregadorDeTiles; mede quadros, travadas e memória.
using System.Linq;
using UnityEngine;

public class F1Voo : MonoBehaviour
{
    public float duracao = 60f, altura = 60f;
    public string tileInicio = "Map_04_05", tileFim = "Map_10_05";
    CarregadorDeTiles carregador;
    Vector3 a, b;
    float inicio = -1f, piorQuadro, acumulado, marca;
    int quadros, noSegundo, travadas;
    long memMeio;
    bool terminou;

    void Start()
    {
        // Percurso pela URL: ?de=Map_04_09&ate=Map_12_09
        foreach (string par in (Application.absoluteURL.Split('?').Skip(1).FirstOrDefault() ?? "").Split('&'))
        {
            var kv = par.Split('=');
            if (kv.Length == 2 && kv[0] == "de") tileInicio = kv[1];
            if (kv.Length == 2 && kv[0] == "ate") tileFim = kv[1];
            if (kv.Length == 2 && kv[0] == "semterreno") CarregadorDeTiles.SemTerreno = kv[1] == "1";
        }
        carregador = gameObject.AddComponent<CarregadorDeTiles>();
        carregador.alvo = transform;
        GetComponent<Camera>().farClipPlane = 3000f;
    }

    void Update()
    {
        if (!carregador.Pronto) return;
        if (inicio < 0f)
        {
            var ti = carregador.tiles.FirstOrDefault(t => t.tile == tileInicio) ?? carregador.tiles[0];
            var tf = carregador.tiles.FirstOrDefault(t => t.tile == tileFim) ?? carregador.tiles[carregador.tiles.Length - 1];
            a = new Vector3(ti.cx, ti.cy + altura, ti.cz); b = new Vector3(tf.cx, tf.cy + altura, tf.cz);
            transform.position = a;
            // espera os primeiros tiles antes de começar o percurso
            if (carregador.Carregados < 4) return;
            inicio = Time.time; marca = Time.unscaledTime;
            Debug.Log($"[F1Voo] percurso de {tileInicio} a {tileFim}: {Vector3.Distance(a, b):0} unidades em {duracao} s");
        }
        float t = Mathf.Clamp01((Time.time - inicio) / duracao);
        transform.position = Vector3.Lerp(a, b, t);
        transform.rotation = Quaternion.LookRotation((b - a).normalized + Vector3.down * 0.25f);
        if (terminou) return;
        float dt = Time.unscaledDeltaTime;
        if (quadros > 5) { acumulado += dt; piorQuadro = Mathf.Max(piorQuadro, dt); if (dt > 0.1f) { travadas++; Debug.Log($"[F1Voo] quadro longo: {dt * 1000f:0} ms; tiles ativos {carregador.Carregados}"); } }
        quadros++; noSegundo++;
        if (Time.unscaledTime - marca >= 1f) { Debug.Log($"[F1Voo] {noSegundo / (Time.unscaledTime - marca):0.0} FPS; tiles ativos {carregador.Carregados}"); noSegundo = 0; marca = Time.unscaledTime; }
        if (memMeio == 0 && t >= 0.5f) memMeio = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong();
        if (t >= 1f)
        {
            terminou = true;
            long mem = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong();
            Debug.Log($"[F1Voo] RESUMO: média {(quadros - 6) / acumulado:0.0} FPS; pior quadro {piorQuadro * 1000f:0} ms; quadros acima de 100 ms: {travadas}; memória no meio {memMeio / 1048576} MB, no fim {mem / 1048576} MB; tela {Screen.width}x{Screen.height}");
        }
    }
}
