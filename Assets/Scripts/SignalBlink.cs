using UnityEngine;
using TMPro;

public class SignalBlink : MonoBehaviour
{
    public float speed = 2f;        // how fast it pulses
    public float minAlpha = 0.25f;  // how faint it gets

    private TextMeshProUGUI text;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        // Smoothly fades the text in and out like a signal light (works even while the game is paused)
        float alpha = Mathf.Lerp(minAlpha, 1f, (Mathf.Sin(Time.unscaledTime * speed) + 1f) / 2f);
        Color c = text.color;
        c.a = alpha;
        text.color = c;
    }
}