using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class VideoIntroController : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public string nombreSiguienteEscena = "Nivel1";

    void Start()
    {
        videoPlayer.loopPointReached += OnVideoEnd;
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        SceneManager.LoadScene(nombreSiguienteEscena);
    }
}
