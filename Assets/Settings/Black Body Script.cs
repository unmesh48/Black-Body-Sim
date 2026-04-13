using UnityEngine;
using UnityEngine.UI;

public class BlackBody : MonoBehaviour
{
    public Slider tempSlider;
    private Renderer rend;

    void Start()
    {
        rend = GetComponent<Renderer>();
    }

    void Update()
    {
        float T = tempSlider.value;
        Color color = TemperatureToColor(T);

        rend.material.SetColor("_EmissionColor", color * 5f);
    }

    Color TemperatureToColor(float temp)
    {
        temp /= 100;

        float r, g, b;

        if (temp <= 66)
        {
            r = 255;
            g = 99.47f * Mathf.Log(temp) - 161.12f;

            if (temp <= 19)
                b = 0;
            else
                b = 138.52f * Mathf.Log(temp - 10) - 305.04f;
        }
        else
        {
            r = 329.69f * Mathf.Pow(temp - 60, -0.133f);
            g = 288.12f * Mathf.Pow(temp - 60, -0.075f);
            b = 255;
        }

        return new Color(
            Mathf.Clamp01(r / 255),
            Mathf.Clamp01(g / 255),
            Mathf.Clamp01(b / 255)
        );
    }
}