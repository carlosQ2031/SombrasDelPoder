using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class HUDController : MonoBehaviour
{
    public Image imgPersonaje;
    public TMP_Text txtTimer;
    public float tiempoInicial = 60f;
    public string nombreEscenaMenu = "Menu"; // Cambia si tu menú tiene otro nombre

    private float tiempoRestante;
    private bool terminado = false;

    void Start()
    {
        tiempoRestante = tiempoInicial;
    }

    void Update()
    {
        if (terminado) return;

        tiempoRestante -= Time.deltaTime;
        if (tiempoRestante < 0)
        {
            tiempoRestante = 0;
            terminado = true;
            IrAlMenu();
        }

        txtTimer.text = Mathf.CeilToInt(tiempoRestante).ToString();
    }

    void IrAlMenu()
    {
        SceneManager.LoadScene(nombreEscenaMenu);
    }

    public void CambiarImagen(Sprite nuevaImagen)
    {
        imgPersonaje.sprite = nuevaImagen;
    }
}
