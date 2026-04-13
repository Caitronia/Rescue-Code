using UnityEngine;

public class KeySystem : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotateSpeed = 60f;

    [Header("Floating Settings")]
    public float floatSpeed = 2f;
    public float floatHeight = 0.3f;

    [Header("Glow Settings")]
    public Color glowColor = new Color(1f, 0.85f, 0.3f); // golden-yellow
    public float glowIntensity = 2f;

    private Vector3 startPos;
    private Renderer keyRenderer;

    void Start()
    {
        startPos = transform.position;

        // Try to get Renderer safely
        keyRenderer = GetComponent<Renderer>();
        if (keyRenderer != null)
        {
            keyRenderer.material.EnableKeyword("_EMISSION");
            keyRenderer.material.SetColor("_EmissionColor", glowColor * glowIntensity);
        }
    }

    void Update()
    {
        // Rotate key
        transform.Rotate(0, rotateSpeed * Time.deltaTime, 0);

        // Floating motion
        float newY = startPos.y + Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
}
