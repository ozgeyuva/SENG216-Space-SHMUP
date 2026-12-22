using UnityEngine;

public class Hero : MonoBehaviour
{
    public delegate void WeaponFireDelegate();
    public event WeaponFireDelegate fireEvent;
    public static Hero S { get; private set; }

    [SerializeField] private Weapon weaponPrefab;
    [SerializeField] private bool keepSideWeaponsOnSwitch;
    private Weapon[] weapons;

    private void Start()
    {
        Main.RegisterWeapons(weaponPrefab.definitions);
        weapons = new Weapon[5];
        for (int i = 0; i < weapons.Length; i++)
        {
            Transform mount = transform.Find("hardpoint_" + i);
            weapons[i] = Instantiate(weaponPrefab, mount, false);
            // Mounts use the imported ship model's axes. Our barrels point along local Y.
            weapons[i].transform.rotation = transform.rotation;
            if (i > 0) weapons[i].SetType(eWeaponType.None);
        }
    }

    public void Equip(eWeaponType type)
    {
        if (isDead)
            return;

        if (type == eWeaponType.Shield)
        {
            shieldLevel = Mathf.Clamp(shieldLevel + 1f, 0f, 4f);
            return;
        }
        if (type == eWeaponType.None || weapons[0].type != type)
        {
            if (!keepSideWeaponsOnSwitch || type == eWeaponType.None)
                for (int i = 1; i < weapons.Length; i++)
                    weapons[i].SetType(eWeaponType.None);
            weapons[0].SetType(type);
            return;
        }
        foreach (Weapon weapon in weapons)
        {
            if (weapon.type != eWeaponType.None) continue;
            weapon.SetType(type);
            return;
        }
    }

    public WeaponDefinition RollWeapon()
    {
        float total = 0;
        foreach (var entry in weaponPrefab.definitions)
            if (entry.type != eWeaponType.None) total += entry.dropWeight;
        float roll = Random.value * total;
        foreach (var entry in weaponPrefab.definitions)
        {
            if (entry.type == eWeaponType.None || entry.dropWeight <= 0) continue;
            roll -= entry.dropWeight;
            if (roll <= 0) return entry;
        }
        return null;
    }

    [Header("Shield")]
    [Range(0f, 4f)]
    public float shieldLevel = 1f;
    [Header("Movement")]
    public float speed = 30f;
    public float rollMult = -45f;
    public float pitchMult = 30f;

    private void Awake()
    {
        S = this;
    }

    private void Update()
    {
        if (isDead)
            return;

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 position = transform.position;

        position.x += horizontal * speed * Time.deltaTime;
        position.y += vertical * speed * Time.deltaTime;

        transform.position = position;

        transform.rotation = Quaternion.Euler(
            vertical * pitchMult,
            horizontal * rollMult,
            0f
        );

        if (Input.GetKey(KeyCode.Space))
        {
            fireEvent?.Invoke();
        }
    }
    public static event System.Action HeroDied;

    private bool isDead;

    private void OnTriggerEnter(Collider other)
    {
        if (isDead)
            return;

        // Yalnızca Enemy katmanındaki nesneler hasar verir.
        if (other.gameObject.layer != LayerMask.NameToLayer("Enemy"))
            return;

        GameObject enemy = other.attachedRigidbody != null
            ? other.attachedRigidbody.gameObject
            : other.gameObject;

        // Aynı düşmanın birden fazla collider'ını tekrar sayma.
        if (!enemy.activeInHierarchy)
            return;

        enemy.SetActive(false);
        Destroy(enemy);

        shieldLevel -= 1f;

        Debug.Log("Kalkan seviyesi: " + shieldLevel);

        if (shieldLevel < 0f)
        {
            isDead = true;

            Debug.Log("Game Over!");

            HeroDied?.Invoke();
            Destroy(gameObject);
        }
    }
}