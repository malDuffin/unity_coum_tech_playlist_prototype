using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
public class CoumTech_ScaleImageWithOpacity : MonoBehaviour
{
    [Header("Scale Settings")]
    public Vector3 scaleDown = new Vector3(1f, 1f, 1f); // Minimum scale
    public Vector3 scaleUp = new Vector3(1.5f, 1.5f, 1f); // Maximum scale

    [Header("Opacity Settings")]
    [Range(0f, 1f)] public float opacityDown = 0.5f; // Minimum alpha
    [Range(0f, 1f)] public float opacityUp = 1f;     // Maximum alpha

    [Header("Timing")]
    public float cycleTime = 2f; // Time for one full up + down cycle

    private RawImage rawImage;
    private Vector3 initialScale;

    void Awake()
    {
        rawImage = GetComponent<RawImage>();
        initialScale = transform.localScale;
    }

    void Update()
    {
        if (cycleTime <= 0f) return;

        // Normalized time between 0 and 1
        float t = (Mathf.Sin(Time.time * Mathf.PI * 2f / cycleTime) + 1f) / 2f;

        // Scale interpolation
        transform.localScale = Vector3.Lerp(scaleDown, scaleUp, t);

        // Opacity interpolation
        Color c = rawImage.color;
        c.a = Mathf.Lerp(opacityDown, opacityUp, t);
        rawImage.color = c;
    }
}
