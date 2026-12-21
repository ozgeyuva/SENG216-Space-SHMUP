using UnityEngine;

public class Hero : MonoBehaviour
{
    public delegate void WeaponFireDelegate();
    public event WeaponFireDelegate fireEvent;
    public static Hero S { get; private set; }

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