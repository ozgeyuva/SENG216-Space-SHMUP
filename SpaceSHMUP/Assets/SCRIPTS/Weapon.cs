using UnityEngine;

public enum eWeaponType { None, Blaster, Spread, Shield }

[System.Serializable]
public class WeaponDefinition
{
    public eWeaponType type;
    public GameObject model;
    public Color color = Color.white;
    [Min(0)] public float damageOnHit = 1;
    [Min(1)] public float velocity = 50;
    [Min(.01f)] public float delayBetweenShots = .2f;
    public float[] angles = { 0 };
    public string powerUpLetter;
    public Color powerUpColor = Color.white;
    [Min(0)] public float dropWeight = 1;
}

public class Weapon : MonoBehaviour
{
    public WeaponDefinition[] definitions;
    [SerializeField] private ProjectileHero projectile;
    [SerializeField] private Transform shotPoint;
    [SerializeField] private eWeaponType initialType = eWeaponType.Blaster;
    public eWeaponType type => current?.type ?? eWeaponType.None;

    private Hero owner;
    private WeaponDefinition current;
    private GameObject model;
    private float nextShot;
    private static Transform anchor;

    private void Start()
    {
        if (!shotPoint) shotPoint = transform.Find("ShotPoint");
        owner = GetComponentInParent<Hero>();
        if (!anchor) anchor = new GameObject("PROJECTILE_ANCHOR").transform;
        if (owner) owner.fireEvent += Fire;
        SetType(initialType);
    }

    private void OnDestroy()
    {
        if (owner) owner.fireEvent -= Fire;
    }

    public void SetType(eWeaponType value)
    {
        initialType = value;
        if (type == value) return;
        if (model)
        {
            model.SetActive(false);
            Destroy(model);
        }
        current = value == eWeaponType.None ? null :
            Main.GET_WEAPON_DEFINITION(value);
        if (current?.model) model = Instantiate(current.model, transform, false);
    }

    public void Fire()
    {
        if (!isActiveAndEnabled || current == null || Time.time < nextShot) return;
        nextShot = Time.time + current.delayBetweenShots;
        foreach (float angle in current.angles) MakeProjectile(angle);
    }

    private void MakeProjectile(float angle)
    {
        // Keep shots in the gameplay plane even while the ship banks.
        Vector3 origin = shotPoint.position;
        origin.z = 0;
        Quaternion direction = Quaternion.Euler(0, 0, angle);
        ProjectileHero bolt = Instantiate(projectile, origin, direction, anchor);
        bolt.SetType(current.type);
        bolt.velocity = direction * Vector3.up * current.velocity;
    }
}
