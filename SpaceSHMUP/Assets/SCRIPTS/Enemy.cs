using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent( typeof(BoundsCheck) )]
public class Enemy : MonoBehaviour
{
    [Header("Inscribed")]
    public float speed = 10f;             // The speed in m/s
    public float fireRate = 0.3f;         // Seconds/shot (Unused)
    public float health = 10;             // Damage needed to destroy this enemy
    public int score = 100;               // Points earned for destroying this
    public float powerUpDropChance = 1f;  // Chance to drop a PowerUp

    protected bool calledShipDestroyed = false;
    protected BoundsCheck bndCheck;

    void Awake()
    {
        bndCheck = GetComponent<BoundsCheck>();
    }

    // This is a Property: A method that acts like a field
    public Vector3 pos
    {
        get
        {
            return this.transform.position;
        }
        set
        {
            this.transform.position = value;
        }
    }

    void Update()
    {
        Move();

        // Check whether this Enemy has gone off the bottom of the screen
        if ( bndCheck.LocIs( BoundsCheck.eScreenLocs.offDown ) )
        {
            Destroy( gameObject );
        }
    }

    public virtual void Move()
    {
        Vector3 tempPos = pos;
        tempPos.y -= speed * Time.deltaTime;
        pos = tempPos;
    }

    public virtual void TakeHit(ProjectileHero projectile, Collider hit)
    {
        if (calledShipDestroyed || !bndCheck.isOnScreen) return;

        var blink = hit.GetComponentInParent<BlinkColorOnHit>();
        if (blink && !blink.ignoreOnCollisionEnter) blink.SetColors();
        health -= projectile.damage;
        if (health > 0) return;

        calledShipDestroyed = true;
        Main.SHIP_DESTROYED(this);
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
