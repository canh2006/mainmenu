using UnityEngine;

public class ButtonPulse : MonoBehaviour
{
    Vector3 startScale;

    [Header("Pulse Settings")]
    public float pulseSpeed = 2f;

    public float pulseAmount = 0.02f;

    void Start()
    {
        startScale = transform.localScale;
    }

    void Update()
    {
        float scale =
            1 + Mathf.Sin(Time.time * pulseSpeed)
            * pulseAmount;

        transform.localScale =
            startScale * scale;
    }
}