using UnityEngine;

public class DirectionalLight : MonoBehaviour
{
    [Tooltip("Duration of a full day in seconds")]
    public float dayDuration = 120f; // Default: 2 minutes for a full day

    private float rotationSpeed;

    void Start()
    {
        // 360 degrees per day, so calculate speed
        rotationSpeed = 360f / dayDuration;
    }

    void Update()
    {
        // Rotate around the X axis to simulate sun movement
        transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime);
    }
}
