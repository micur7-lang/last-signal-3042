using UnityEngine;

public class BlinkingBeacon : MonoBehaviour
{
    public Light beaconLight;          // the red point light
    public Renderer beaconRenderer;    // the glowing sphere
    public float blinkSpeed = 1f;      // blinks per second
    public float maxIntensity = 8f;    // brightest the light gets

    private Material beaconMaterial;
    private Color baseEmission;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (beaconRenderer != null)
        {
            beaconMaterial = beaconRenderer.material;
            beaconMaterial.EnableKeyword("_EMISSION");
            baseEmission = beaconMaterial.GetColor("_EmissionColor");
        }
    }

    // Update is called once per frame
    void Update()
    {
        // Smooth pulse from 0 to 1, squared so it "flashes" instead of fading evenly
        float pulse = (Mathf.Sin(Time.time * blinkSpeed * Mathf.PI * 2f) + 1f) / 2f;
        pulse = pulse * pulse;

        if (beaconLight != null) beaconLight.intensity = maxIntensity * pulse;
        if (beaconMaterial != null) beaconMaterial.SetColor("_EmissionColor", baseEmission * pulse);
    }
}