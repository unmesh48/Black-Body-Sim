using UnityEngine;

public class PulsingSim : MonoBehaviour
{
    public float baseIntensity = 3f;      // main brightness
    public float flickerAmount = 0.4f;    // how much it varies
    public float flickerSpeed = 20f;      // how fast it flickers

    private Material mat;
    private Color emissionColor = new Color(1f, 0.6f, 0.2f);

    void Start()
    {
        mat = GetComponent<Renderer>().material;
        mat.EnableKeyword("_EMISSION");
    }

    void Update()
    {
        float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, 0f);
        float intensity = baseIntensity + (noise - 0.5f) * flickerAmount;

        mat.SetColor("_EmissionColor", emissionColor * intensity);
    }
}