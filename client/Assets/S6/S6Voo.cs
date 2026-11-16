// S6a: câmera que voa um percurso fixo sobre os tiles e registra o desempenho no console
// do navegador (Debug.Log vira console.log no build Web).
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class S6Voo : MonoBehaviour
{
    public float duracao = 60f;
    public float altura = 35f;
    Bounds area;
    float inicio = -1f, primeiroQuadro = -1f, acumulado, piorQuadro;
    int quadros, quadrosNoSegundo;
    float marcaSegundo;
    readonly List<float> fpsPorSegundo = new List<float>();
    bool terminou;

    void Start()
    {
        var rs = FindObjectsByType<Renderer>(FindObjectsSortMode.None).Where(r => r.bounds.size.magnitude < 5000f).ToArray();
        area = rs.Length > 0 ? rs[0].bounds : new Bounds(Vector3.zero, Vector3.one * 100f);
        foreach (Renderer r in rs) area.Encapsulate(r.bounds);
        foreach (Terrain t in Terrain.activeTerrains) area.Encapsulate(new Bounds(t.transform.position + t.terrainData.size / 2f, t.terrainData.size));
        Debug.Log($"[S6] área: centro {area.center}, tamanho {area.size}; renderizadores {rs.Length}; terrenos {Terrain.activeTerrains.Length}");
    }

    float Chao(Vector3 p)
    {
        foreach (Terrain t in Terrain.activeTerrains)
        {
            Vector3 l = p - t.transform.position;
            if (l.x >= 0 && l.z >= 0 && l.x <= t.terrainData.size.x && l.z <= t.terrainData.size.z) return t.SampleHeight(p) + t.transform.position.y;
        }
        return area.min.y;
    }

    void Update()
    {
        if (primeiroQuadro < 0f) { primeiroQuadro = Time.realtimeSinceStartup; inicio = Time.time; marcaSegundo = Time.unscaledTime; Debug.Log($"[S6] primeiro quadro em {primeiroQuadro:0.00} s"); }
        float t = (Time.time - inicio) / duracao;
        // percurso: elipse dentro da área, olhando para a frente e um pouco para baixo
        float ang = t * Mathf.PI * 2f;
        Vector3 c = area.center;
        Vector3 pos = c + new Vector3(Mathf.Cos(ang) * area.extents.x * 0.6f, 0f, Mathf.Sin(ang) * area.extents.z * 0.6f);
        pos.y = Chao(pos) + altura;
        Vector3 frente = c + new Vector3(Mathf.Cos(ang + 0.15f) * area.extents.x * 0.6f, 0f, Mathf.Sin(ang + 0.15f) * area.extents.z * 0.6f);
        frente.y = Chao(frente) + altura * 0.4f;
        transform.position = pos;
        transform.LookAt(frente);

        if (terminou) return;
        float dt = Time.unscaledDeltaTime;
        if (quadros > 5) { acumulado += dt; piorQuadro = Mathf.Max(piorQuadro, dt); }
        quadros++; quadrosNoSegundo++;
        if (Time.unscaledTime - marcaSegundo >= 1f)
        {
            float fps = quadrosNoSegundo / (Time.unscaledTime - marcaSegundo);
            fpsPorSegundo.Add(fps);
            Debug.Log($"[S6] {fpsPorSegundo.Count,2} s: {fps:0.0} FPS");
            quadrosNoSegundo = 0; marcaSegundo = Time.unscaledTime;
        }
        if (Time.time - inicio >= duracao)
        {
            terminou = true;
            long mem = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong();
            long reservado = UnityEngine.Profiling.Profiler.GetTotalReservedMemoryLong();
            Debug.Log($"[S6] RESUMO: média {(quadros - 6) / acumulado:0.0} FPS; mínimo por segundo {fpsPorSegundo.Min():0.0}; pior quadro {piorQuadro * 1000f:0.0} ms; " +
                      $"memória alocada {mem / 1048576} MB, reservada {reservado / 1048576} MB; tela {Screen.width}x{Screen.height}");
        }
    }
}
