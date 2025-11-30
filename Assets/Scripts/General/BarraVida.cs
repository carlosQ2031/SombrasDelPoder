using UnityEngine;
using UnityEngine.UI;

public class BarraVida : MonoBehaviour
{
    public Image rellenoBarraVida;
    public Health objetivo;

    void Update()
    {
        if (objetivo != null)
        {
            float fill = (float)objetivo.currentHealth / objetivo.maxHealth;
            rellenoBarraVida.fillAmount = fill;
        }
    }

    public void SetObjetivo(Health nuevoObjetivo)
    {
        objetivo = nuevoObjetivo;
    }
}
