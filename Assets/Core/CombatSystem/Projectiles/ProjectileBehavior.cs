using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileBehavior : MonoBehaviour
{
    public GameObject target;
    private Rigidbody2D rb;

    private Animator animator;

    public float projectileSpeed = 2f;

    [SerializeField] private float projectileLifespan = 10f;
    private float timer;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        target = GameObject.FindGameObjectWithTag("Player");

        Vector3 direction = target.transform.position - transform.position;

        rb.linearVelocity = new Vector2 (direction.x, direction.y).normalized * projectileSpeed;

        float rotation = Mathf.Atan2(-direction.y, -direction.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0, 0, rotation + 180);
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if(timer > projectileLifespan)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D sender)
    {
        if (sender.gameObject.tag == "Player")
        {
            WeaponParent weaponParent = transform.parent.gameObject.GetComponentInChildren<WeaponParent>();

            HealthSystem health = sender.gameObject.GetComponent<HealthSystem>();

            health.GetHit(weaponParent.CalculateBaseDamage(), transform.parent.gameObject, weaponParent.weaponDamageType, false);

            TriggerExplosion();
        }

        if (sender.gameObject.tag == "Terrain")
        {
            TriggerExplosion();
        }
    }

    public void DestroyProjectile()
    {
        Destroy(gameObject, 0.01f);

    }

    public void TriggerExplosion()
    {
        rb.linearVelocity = Vector2.zero;
        animator.SetTrigger("Explode");
    }
}
