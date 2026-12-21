using UnityEngine;

public class EnergyRings : MonoBehaviour
{
    [Header("Appearance")]
    public Material ringMaterial;
    public Color ringColor = new Color(0f, 1f, 1f, 0.8f);

    [Header("Ring Settings")]
    public float radius = 2.8f;
    public float lineWidth = 0.1f;
    public int segments = 80;

    [Header("Animation")]
    public float rotationSpeed = 35f;
    public float tiltAngle = 60f;

    private LineRenderer ring1;
    private LineRenderer ring2;

    private void Awake()
    {
        ring1 = CreateRing("Ring_01", radius);
        ring2 = CreateRing("Ring_02", radius * 1.1f);
    }

    private LineRenderer CreateRing(string ringName, float size)
    {
        GameObject ringObject = new GameObject(ringName);

        ringObject.transform.SetParent(transform, false);

        LineRenderer line = ringObject.AddComponent<LineRenderer>();

        line.sharedMaterial = ringMaterial;
        line.useWorldSpace = false;
        line.loop = true;
        line.positionCount = segments;

        line.startWidth = lineWidth;
        line.endWidth = lineWidth;

        line.startColor = ringColor;
        line.endColor = ringColor;

        line.shadowCastingMode =
            UnityEngine.Rendering.ShadowCastingMode.Off;

        line.receiveShadows = false;

        for (int i = 0; i < segments; i++)
        {
            float angle = i * Mathf.PI * 2f / segments;

            float x = Mathf.Cos(angle) * size;
            float y = Mathf.Sin(angle) * size;

            line.SetPosition(i, new Vector3(x, y, 0f));
        }

        return line;
    }

    private void Update()
    {
        float angle = Time.time * rotationSpeed;

        ring1.transform.localRotation =
            Quaternion.AngleAxis(angle, Vector3.forward)
            * Quaternion.Euler(tiltAngle, 0f, 0f);

        ring2.transform.localRotation =
            Quaternion.AngleAxis(-angle + 90f, Vector3.forward)
            * Quaternion.Euler(tiltAngle, 0f, 0f);
    }

    public void SetOpacity(float opacity)
    {
        Color color = ringColor;
        color.a *= Mathf.Clamp01(opacity);

        ring1.startColor = color;
        ring1.endColor = color;

        ring2.startColor = color;
        ring2.endColor = color;
    }
}