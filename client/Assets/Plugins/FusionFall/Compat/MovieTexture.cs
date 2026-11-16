// Parte da camada de compatibilidade Unity 2.5 -> Unity 6 (ver Compat25.cs).
// Um arquivo por classe: o Unity só liga um componente salvo numa cena a um script
// cujo arquivo tem o nome da classe.
using UnityEngine;

// MovieTexture saiu no Unity 2019. Nos assets não há vídeo; o cnMoviePlayer também
// baixa vídeo por URL. Sem fonte de vídeo provada, esta classe só mantém o código
// compilando: não toca nada e informa "pronto" para o jogo seguir.
// Como o código do jogo está no namespace global, esta classe tem prioridade sobre
// a UnityEngine.MovieTexture obsoleta.
public class MovieTexture : ScriptableObject
{
    public AudioClip audioClip;
    public bool isPlaying { get; private set; }
    public bool isReadyToPlay => true;
    public bool loop;
    public void Play() { isPlaying = false; }
    public void Stop() { isPlaying = false; }
    public void Pause() { isPlaying = false; }
    public static implicit operator Texture(MovieTexture m) => null;
}
