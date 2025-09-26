using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WeaponParent : MonoBehaviour
{
    public SpriteRenderer characterRenderer, weaponRenderer;
    public Vector2 PointerPosition { get; set; }

    public Animator animator;

    private bool attackOnCooldown;
    private bool weaponFlippled;
    public bool isAttacking { get; private set; }

    public AudioSource audioSource;
    public AudioClip[] audios;

    [SerializeField] private Transform circleOrigin, offset;
    [SerializeField] private float radius;

    public float baseWeaponDamage = 10;
    public string weaponDamageType = "corporeal";

    private CharacterStats stats;
    private KnockbackFeedback knockback;

    public List<AttackSO> combo;

    private float lastComboEnd;
    private int comboCounter;

    // Start is called before the first frame update
    void Start()
    {
        stats = GetComponentInParent<CharacterStats>();
        knockback = GetComponentInParent<KnockbackFeedback>();
    }

    // Update is called once per frame
    private void Update()
    {
        ExitAttack();

        if (isAttacking)
            return;

        Vector2 direction = (PointerPosition - (Vector2)transform.position).normalized;

        transform.right = direction;

        Vector2 scale = transform.localScale;
        Vector2 position = transform.localPosition;

        if (direction.x < 0)
        {
            scale.y = -1;
            position.x = offset.position.x * -1;
        }

        else if (direction.x > 0)
        {
            scale.y = 1;
            position.x = offset.position.x;
        }

        transform.localScale = scale;

    }

    public void Attack()
    {

        if(Time.time - lastComboEnd > 0.1f && comboCounter < combo.Count)
        {
            CancelInvoke("EndCombo");

            if (attackOnCooldown)
            {
                return;
            }

            if (weaponFlippled == false)
            {
                weaponRenderer.sortingOrder = characterRenderer.sortingOrder - 2;
                weaponFlippled = !weaponFlippled;
            }

            else
            {
                weaponRenderer.sortingOrder = characterRenderer.sortingOrder + 2;
                weaponFlippled = !weaponFlippled;
            }

            isAttacking = true;
            attackOnCooldown = true;

            animator.runtimeAnimatorController = combo[comboCounter].animatorOV;
            animator.Play("Attack", 0, 0);

            //ADD FOR CHARACTER: charAnimator.SetTrigger("Attack1");

            //ADD KNOCKBACK EFFECT HERE AND ALL VARIABLES PASSED FROM ASSET WITH COMBO[COMBOCOUNTER].PROPERTY

            //audioSource.clip = audios[comboCounter - 1];
            //audioSource.Play();

            baseWeaponDamage = combo[comboCounter].damage;

            knockback.knockbackStrength = combo[comboCounter].knockbackStrength;

            knockback.stunTime = combo[comboCounter].stunTime;

            comboCounter++;

            StartCoroutine(DelayAttack());

            if (comboCounter >= combo.Count)
            {
                comboCounter = 0;
            }

        }

    }

    private void ExitAttack()
    {
        if(animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.9f && animator.GetCurrentAnimatorStateInfo(0).IsTag("Attack"))
        {
            Invoke("EndCombo", 1);
        }
    }
    private void EndCombo()
    {
        comboCounter = 0;
        lastComboEnd = Time.time;

        //ADD PROPERTIES HERE AT THE END OF THE COMBO
    }

    public void ResetIsAttacking()
    {
        isAttacking = false;
    }

    private IEnumerator DelayAttack()
    {
        yield return new WaitForSeconds(stats.attackSpeed);
        attackOnCooldown = false;
    }

    //Draw Weapon Hitbox
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 position = circleOrigin == null ? Vector3.zero : circleOrigin.position;
        Gizmos.DrawWireSphere(position, radius);
    }

    //Detect Hitbox Collision
    public void DetectColliders()
    {
        //Melee Weapons

        foreach (Collider2D collider in Physics2D.OverlapCircleAll(circleOrigin.position,radius))
        {

            HealthSystem health;

            if (health = collider.GetComponent<HealthSystem>())
            {
                health.GetHit(CalculateBaseDamage(),transform.parent.gameObject, weaponDamageType, false);
            }
        }
    }

    public float CalculateBaseDamage()
    {
        float rollModifier = Random.Range(0.8f, 1.2f);

        float damage = (1 + stats.willPower / 100) * baseWeaponDamage * rollModifier;

        return damage;
    }
}
