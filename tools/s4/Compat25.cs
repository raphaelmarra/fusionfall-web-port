// Camada mínima de compatibilidade Unity 2.5 -> Unity 6, só para MEDIR o S4.
// Estes tipos existem para destravar a próxima camada de erros do compilador;
// o comportamento real entra na camada de compatibilidade de verdade (Fase 1).
using UnityEngine;

public class WWWCached { }
public class AsynchronousOperation { public bool isDone; public float progress; }
public class ParticleEmitter : MonoBehaviour { }
public class ParticleAnimator : MonoBehaviour { }
public class ParticleRenderer : MonoBehaviour { }
