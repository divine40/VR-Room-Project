using UnityEngine;

public class AnimatedReticle : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotationSpeed = 100f; // degrees per second

    [Header("Scaling Settings")]
    public bool scalePulse = true;
    public float scaleSpeed = 2f;
    public float scaleAmount = 0.2f;

    private Vector3 initialScale;

    void Start()
    {
        // Store the starting scale so we can scale relative to it
        initialScale = transform.localScale;
    }

    void Update()
    {
        //Rotate the reticle around its Y-axis
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime, Space.Self);

        // Scale up and down smoothly (optional)
        if (scalePulse)
        {
            float scaleFactor = 1 + Mathf.Sin(Time.time * scaleSpeed) * scaleAmount;
            transform.localScale = initialScale * scaleFactor;
        }
    }
}
