using UnityEngine;

public class BackgroundUFO : MonoBehaviour
{
    [Header("Orbit Settings")]
    public float radiusX = 15f;
    public float radiusY = 7f;
    public float orbitSpeed = 0.4f;

    [Header("Rotation Settings")]
    public float tiltAmount = 20f;
    public float pitchAmount = 10f;

    private Vector3 centerPosition;
    private Quaternion initialRotation;
    private float angle;

    void Start()
    {
        centerPosition = transform.position;
        initialRotation = transform.rotation;
    }

    void Update()
    {
        angle += orbitSpeed * Time.deltaTime;

        float x = Mathf.Sin(angle) * radiusX;
        float y = Mathf.Cos(angle) * radiusY;

        transform.position = centerPosition +
                             new Vector3(x, y, 0f);

        float tilt = -Mathf.Cos(angle) * tiltAmount;
        float pitch = Mathf.Sin(angle) * pitchAmount;

        transform.rotation =
            Quaternion.Euler(pitch, 0f, tilt) * initialRotation;
    }
}