using UnityEngine;

public class IndicatorFloatFX : MonoBehaviour
{
    [Header("Float FX")]
    public float amplitude = 0.15f;
    public float frequency = 2f;

    private Vector3 originPosition;

    void Awake()
    {
        originPosition = transform.localPosition;
    }

    void Update()
    {
        float offset = Mathf.Sin(Time.time * frequency * Mathf.PI * 2f) * amplitude;
        transform.localPosition = originPosition + new Vector3(offset, 0f, 0f);
    }

    void OnDisable()
    {
        transform.localPosition = originPosition;
    }
}