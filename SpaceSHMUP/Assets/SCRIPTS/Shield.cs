using UnityEngine;

public class Shield : MonoBehaviour
{
    public float rotationsPerSecond = 0.1f;

    [Header("Appearance")]
    public float baseOpacity = 0.15f;
    public float opacityPerLevel = 0.025f;

    [Header("Runtime")]
    public int levelShown;

    private Renderer shieldRenderer;
    private MaterialPropertyBlock properties;
    private string opacityProperty;

    private void Start()
    {
        shieldRenderer = GetComponent<Renderer>();
        properties = new MaterialPropertyBlock();

        Shader shader = shieldRenderer.sharedMaterial.shader;

        // Inspector'da "Opacity" olarak görünen alanı bul.
        for (int i = 0; i < shader.GetPropertyCount(); i++)
        {
            if (shader.GetPropertyDescription(i) == "Opacity")
            {
                opacityProperty = shader.GetPropertyName(i);
                break;
            }
        }

        if (string.IsNullOrEmpty(opacityProperty))
        {
            Debug.LogError(
                "Kalkan materyalinde Opacity alanı bulunamadı.",
                this
            );

            enabled = false;
        }
    }

    private void LateUpdate()
    {
        if (Hero.S == null)
            return;

        levelShown = Mathf.Clamp(
            Mathf.FloorToInt(Hero.S.shieldLevel),
            0,
            4
        );

        shieldRenderer.enabled = levelShown > 0;

        if (levelShown > 0)
        {
            float opacity = Mathf.Clamp01(
                baseOpacity + (levelShown - 1) * opacityPerLevel
            );

            shieldRenderer.GetPropertyBlock(properties);
            properties.SetFloat(opacityProperty, opacity);
            shieldRenderer.SetPropertyBlock(properties);
        }

        transform.Rotate(
            0f,
            0f,
            rotationsPerSecond * 360f * Time.deltaTime
        );
    }
}