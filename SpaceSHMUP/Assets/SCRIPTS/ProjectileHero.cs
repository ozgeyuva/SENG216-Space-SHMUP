using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(BoundsCheck), typeof(BoxCollider))]
public class ProjectileHero : MonoBehaviour
{
    public eWeaponType type { get; private set; }
    public float damage { get; private set; }
    public Vector3 velocity
    {
        get => body.linearVelocity;
        set => body.linearVelocity = value;
    }

    private Rigidbody body;
    private BoundsCheck bounds;
    private Renderer visual;
    private bool spent;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        bounds = GetComponent<BoundsCheck>();
        visual = GetComponent<Renderer>();
    }

    public void SetType(WeaponDefinition definition)
    {
        type = definition.type;
        damage = definition.damageOnHit;
        var block = new MaterialPropertyBlock();
        block.SetColor("_Color", definition.color);
        visual.SetPropertyBlock(block);
    }

    private void Update()
    {
        if (!bounds.isOnScreen) Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (spent || !other.gameObject.activeInHierarchy) return;
        Enemy enemy = other.GetComponentInParent<Enemy>();
        if (!enemy) return;
        spent = true;
        enemy.TakeHit(this, other);
        Destroy(gameObject);
    }
}
