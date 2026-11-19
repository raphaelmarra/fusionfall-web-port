using UnityEngine;
public class Alvo : MonoBehaviour
{
    public int chamadas; public bool recebeuNull;
    // mesma assinatura do cnSimpleCharRenderCamera.SetAvatar
    public void SetAvatar(Transform tr) { chamadas++; recebeuNull = tr == null; }
}
