using UnityEngine;
using UnityEngine.UI;

public class BlackBody : MonoBehaviour
{
    public Slider tempSlider;

    public float baseIntensity = 3f;
    public float flickerAmount = 0.3f;
    public float flickerSpeed = 15f;

    public float rotationSpeed = 3f;

    private Material mat;
    private Vector3 axis;

    void Start()
    {
        mat = GetComponent<Renderer>().material;
        mat.EnableKeyword("_EMISSION");

        axis = new Vector3(0.2f, 1f, 0.1f).normalized;
    }

    void Update()
    {
        float T = tempSlider.value;

        Color color = TemperatureToColor(T);

        float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, 0f);
        float flicker = (noise - 0.5f) * flickerAmount;

        float normalizedTemp = Mathf.InverseLerp(1000f, 10000f, T);
        float intensity = Mathf.Lerp(baseIntensity, 1.5f, normalizedTemp) + flicker;
        intensity = Mathf.Clamp(intensity, 0f, 4f);

        mat.color = color;
        mat.SetColor("_EmissionColor", color * intensity);

        transform.Rotate(axis * rotationSpeed * Time.deltaTime, Space.World);
    }

    Color TemperatureToColor(float temp)
    {
        temp /= 100f;

        float r, g, b;

        if (temp <= 66)
        {
            r = 255;
            g = temp <= 0 ? 0 : 99.47f * Mathf.Log(temp) - 161.12f;

            if (temp <= 19)
                b = 0;
            else
                b = 138.52f * Mathf.Log(temp - 10) - 305.04f;
        }
        else
        {
            float t = Mathf.Clamp01((temp - 66f) / 100f);

            r = Mathf.Lerp(255f, 120f, t) * 0.7f;
            g = Mathf.Lerp(255f, 180f, t) * 0.8f;
            b = 255f;
        }

        return new Color(
            Mathf.Clamp01(r / 255f),
            Mathf.Clamp01(g / 255f),
            Mathf.Clamp01(b / 255f)
        );
    }
}