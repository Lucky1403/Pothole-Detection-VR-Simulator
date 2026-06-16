using UnityEngine;
using UnityEngine.UI;

public class AlertPulseWithSeverity : MonoBehaviour
{
    public enum Severity { Low, Medium, High }

    public Severity severity;

    public Image panelImage;
    public AudioSource audioSource;

    [Header("Pulse")]
    public float speed = 2f;
    public float minAlpha = 0.2f;
    public float maxAlpha = 0.5f;

    [Header("Sound Timing")]
    public float mediumBeepInterval = 1.5f;
    public float highThreshold = 0.95f;

    private float lastT = 0f;
    private float mediumTimer = 0f;

    void OnEnable()
    {
        lastT = 0f;
        mediumTimer = 0f;
    }

    void Update()
    {
        float t = Mathf.PingPong(Time.time * speed, 1f);

        // 🔁 Pulse
        float alpha = Mathf.Lerp(minAlpha, maxAlpha, t);
        Color c = panelImage.color;
        c.a = alpha;
        panelImage.color = c;

        // 🔴 HIGH → beep at pulse peak
        if (severity == Severity.High)
        {
            if (t > highThreshold && lastT <= highThreshold)
            {
                PlayBeep();
            }
        }

        // 🟡 MEDIUM → timed repeat beep
        if (severity == Severity.Medium)
        {
            mediumTimer += Time.deltaTime;

            if (mediumTimer >= mediumBeepInterval)
            {
                PlayBeep();
                mediumTimer = 0f;
            }
        }

        lastT = t;
    }

    void PlayBeep()
    {
        if (audioSource != null)
        {
            audioSource.Stop();   // force replay
            audioSource.Play();
        }
    }
}