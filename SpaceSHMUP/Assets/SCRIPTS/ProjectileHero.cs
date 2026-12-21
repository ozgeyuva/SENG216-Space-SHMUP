using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(BoundsCheck), typeof(BoxCollider))]
public class ProjectileHero : MonoBehaviour
{
    public eWeaponType type { get; private set; }
    public Vector3 velocity
    {
        get => body.linearVelocity;
        set => body.linearVelocity = value;
    }

    private Rigidbody body;
    private BoundsCheck bounds;
    private Renderer visual;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        bounds = GetComponent<BoundsCheck>();
        visual = GetComponent<Renderer>();
    }

    public void SetType(eWeaponType weaponType)
    {
        type = weaponType;
        WeaponDefinition definition = Main.GET_WEAPON_DEFINITION(type);
        var block = new MaterialPropertyBlock();
        block.SetColor("_Color", definition.color);
        visual.SetPropertyBlock(block);
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Enemy destroys the bolt at frame end. Stop contacts during intervening physics steps.
        body.detectCollisions = false;
    }

    private void Update()
    {
        if (!bounds.isOnScreen) Destroy(gameObject);
    }
}
