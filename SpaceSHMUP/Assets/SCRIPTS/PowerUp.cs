using UnityEngine;
using UnityEngine.Serialization;

public class PowerUp : MonoBehaviour
{
    [Header("Movement Settings")]
    public Vector2 driftMinMax = new Vector2(0.25f, 2f);

    [Header("Rotation Settings")]
    public Vector2 rotMinMax = new Vector2(15f, 90f);

    [Header("Lifetime Settings")]
    public float lifeTime = 10f;
    public float fadeTime = 4f;

    [Header("Pulse Settings")]
    public float pulseSpeed = 3f;
    public float pulseAmount = 0.08f;

    [Header("References")]
    [FormerlySerializedAs("cube")]
    public GameObject sphere;
    public TextMesh letter;
    public EnergyRings energyRings;
    public ParticleSystem sparkles;

    private Rigidbody rigid;
    private BoundsCheck boundsCheck;
    private Material sphereMaterial;

    private Vector3 rotPerSecond;
    private Vector3 initialScale;
    private float birthTime;

    private Color letterColor;
    private float initialOpacity;
    private string opacityProperty;

    private bool isFading;

    private void Awake()
    {
        rigid = GetComponent<Rigidbody>();
        boundsCheck = GetComponent<BoundsCheck>();

        sphereMaterial = sphere.GetComponent<Renderer>().material;

        initialScale = sphere.transform.localScale;
        letterColor = letter.color;

        Shader shader = sphereMaterial.shader;

        for (int i = 0; i < shader.GetPropertyCount(); i++)
        {
            if (shader.GetPropertyDescription(i) == "Opacity")
            {
                opacityProperty = shader.GetPropertyName(i);
                break;
            }
        }

        if (!string.IsNullOrEmpty(opacityProperty))
        {
            initialOpacity =
                sphereMaterial.GetFloat(opacityProperty);
        }
        else
        {
            Debug.LogWarning("Opacity property not found.", this);
        }
    }

    public eWeaponType type = eWeaponType.Blaster;

    private void OnTriggerEnter(Collider other)
    {
        Hero hero = other.GetComponentInParent<Hero>();
        if (!hero || !gameObject.activeSelf) return;
        hero.Equip(type);
        gameObject.SetActive(false);
        Destroy(gameObject);
    }

    private void Start()
    {
        WeaponDefinition drop = Hero.S ? Hero.S.RollWeapon() : null;

        if (drop != null)
        {
            type = drop.type;
            letter.text = drop.powerUpLetter;

            ApplyPowerUpColor(drop.powerUpColor);
        }
        birthTime = Time.time;

        Vector2 direction = Random.insideUnitCircle.normalized;

        float speed = Random.Range(
            driftMinMax.x,
            driftMinMax.y
        );

        rigid.linearVelocity = new Vector3(
            direction.x,
            direction.y,
            0f
        ) * speed;

        rotPerSecond = new Vector3(
            Random.Range(rotMinMax.x, rotMinMax.y),
            Random.Range(rotMinMax.x, rotMinMax.y),
            Random.Range(rotMinMax.x, rotMinMax.y)
        );
    }

    private void Update()
    {
        RotateSphere();
        Pulse();
        HandleLifetime();

        if (!boundsCheck.isOnScreen)
        {
            Destroy(gameObject);
        }
    }

    private void ApplyPowerUpColor(Color color)
    {
        // Keep the letter readable.
        letterColor = Color.white;
        letter.color = letterColor;

        // Create brighter variations of the main color.
        Color rimColor = Color.Lerp(
            color, Color.white, 0.35f
        );

        Color bandColor = Color.Lerp(
            color, Color.white, 0.55f
        );

        // Update the holographic sphere.
        sphereMaterial.SetColor("_BaseColor", color);
        sphereMaterial.SetColor("_RimColor", rimColor);
        sphereMaterial.SetColor("_BandColor", bandColor);
        sphereMaterial.SetColor("_HitColor", bandColor);
        sphereMaterial.SetColor("_RevealEdgeColor", rimColor);
        sphereMaterial.SetColor("_DissolveEdgeColor", rimColor);

        // Update the energy rings.
        if (energyRings != null)
        {
            Color ringColor = rimColor;
            ringColor.a = 0.85f;

            energyRings.ringColor = ringColor;
            energyRings.SetOpacity(1f);
        }

        // Update the sparkle particles.
        if (sparkles != null)
        {
            sparkles.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );

            var main = sparkles.main;

            main.startColor = new ParticleSystem.MinMaxGradient(
                color,
                bandColor
            );

            sparkles.Play();
        }
    }
    private void RotateSphere()
    {
        sphere.transform.Rotate(
            rotPerSecond * Time.deltaTime
        );
    }

    private void Pulse()
    {
        float pulse = 1f +
            Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;

        sphere.transform.localScale = initialScale * pulse;
    }

    private void HandleLifetime()
    {
        float age = Time.time - birthTime;

        if (age >= lifeTime + fadeTime)
        {
            Destroy(gameObject);
            return;
        }

        if (age <= lifeTime)
            return;

        if (!isFading)
        {
            isFading = true;

            if (sparkles != null)
            {
                sparkles.Stop(
                    true,
                    ParticleSystemStopBehavior.StopEmitting
                );
            }
        }

        float fadeProgress = (age - lifeTime) / fadeTime;
        float opacity = 1f - fadeProgress;

        if (!string.IsNullOrEmpty(opacityProperty))
        {
            sphereMaterial.SetFloat(
                opacityProperty,
                initialOpacity * opacity
            );
        }

        Color color = letterColor;
        color.a *= opacity;
        letter.color = color;

        if (energyRings != null)
        {
            energyRings.SetOpacity(opacity);
        }
    }

    private void OnDestroy()
    {
        if (sphereMaterial != null)
        {
            Destroy(sphereMaterial);
        }
    }
}