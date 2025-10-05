using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class HealthSystem : MonoBehaviour
{

    [SerializeField] private float currentHealth, maxHealth, invincibilityFrames, damageMitigationEfficiency = 1.2f, absolutionCooldown = 10f;

    public UnityEvent<GameObject> OnHitWithReference, OnDeathWithReference;

    [SerializeField] private bool isDead = false, isPlayer, isFlashingOnLowHp;


    private Animator animator;
    private Rigidbody2D rb;

    private CharacterStats stats;
    private CharacterMovement mov;
    private FlashHit flashHit;

    public HealthBar healthBar;

    private bool onInvincibility;
    public bool hasHealthBar;

    public int buffsDuration = 2;
    
    public bool lifelineTriggered, absolutionTriggered, expiationTriggered, critTriggered, dashEvasionTriggered, absolutionOnCooldown;

    public GameObject pfDamagePopUp;

    [SerializeField] GameObject waifu;

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        stats = GetComponent<CharacterStats>();
        mov = GetComponent<CharacterMovement>();
        flashHit = GetComponent<FlashHit>();
 

        InitializeHealth(maxHealth);
    }
    public void InitializeHealth(float healthValue)
    {
        currentHealth = healthValue;
        maxHealth = healthValue;
        isDead = false;

        if (hasHealthBar)
        {
            healthBar.SetMaxHealth(maxHealth);
        }
    }

    public void GetHit(float amount, GameObject sender, string type, bool isActive)
    {
        int receivedDamage;

        if (isDead)
            return;

        if (sender.layer == gameObject.layer)
            return;

        if (onInvincibility)
            return;

        receivedDamage = CalculateReceivedDamage(amount, sender, type, isActive);

        currentHealth -= receivedDamage;

        flashHit.Flash(Color.white, false);

        if(pfDamagePopUp != null)
        {
            DisplayDamagePopUp(transform.position, receivedDamage, critTriggered);
        }

        if (absolutionTriggered)
        {
            if (currentHealth < 1 && !absolutionOnCooldown)
            {
                currentHealth = 1;

                absolutionOnCooldown = true;
                StartCoroutine(AbsolutionCooldown(absolutionCooldown));
            }

            if (currentHealth < 1)
            {
                if (isPlayer)
                {
                    healthBar.SetHealth(currentHealth);
                }

                TriggerDeath(sender);

                return;
            }

            StartCoroutine(HealWithDelay(Mathf.RoundToInt(receivedDamage * 0.25f), buffsDuration, sender)); //ABSOLUTION SET TO HEAL FOR 25% OF THE RECEIVED DAMAGE
            absolutionTriggered = false;
        }

        StartCoroutine(ResetTriggers());

        if (hasHealthBar)
        {
            healthBar.timeSinceLastHit = 0f;

            healthBar.SetHealth(currentHealth);

            healthBar.FadeIn(0.25f);
        }

        if (currentHealth > 0)
        {
            OnHitWithReference?.Invoke(sender);

            onInvincibility = true;
            StartCoroutine(InvincibilityCheck());
        }

        else
        {
            TriggerDeath(sender);
        }
    }


    // Update is called once per frame
    void Update()
    {

        //QUITAR ESTO PARA CORREGIR LA VIDA
        if (Input.GetKeyDown(KeyCode.Space) && isPlayer)
        {
            TakeDamage(2, waifu);
        }

        if (Input.GetKeyDown(KeyCode.A) && isPlayer)
        {
            Heal(20, waifu);
        }

        if (Input.GetKeyDown(KeyCode.S) && isPlayer)
        {
            TakeCalculatedDamage(20, waifu);
        }

        if (currentHealth / maxHealth < 0.25 && !isFlashingOnLowHp)
        {
            isFlashingOnLowHp = true;
            StartCoroutine(FlashOnLowHealth());
        }

    }

    private IEnumerator InvincibilityCheck()
    {
        yield return new WaitForSeconds(invincibilityFrames);
        onInvincibility = false;
    }

    //DEBUGGING. ARREGLAR ESTO AL M�TODO DE ARRIBA
    public void TakeDamage(int damage, GameObject sender)
    {
        currentHealth -= damage;

        if (sender.tag == "Player")
        {
            healthBar.SetHealth(currentHealth);
        }

    }

    //DEBUGGING. A�ADIR BIEN ESTA FUNCI�N NO SOLO AL PRECIONAR UN BOT�N
    public void Heal(int healAmount, GameObject sender)
    {
        currentHealth += healAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (sender.tag == "Player")
        {
            healthBar.SetHealth(currentHealth);
        }

    }
    public void TakeCalculatedDamage(int damage, GameObject sender)
    {
        float rollModifier = UnityEngine.Random.Range(0.8f, 1.2f);

        int receivedDamage;

        float realdamage = (1 + stats.willPower / 100) * damage * rollModifier;

        receivedDamage = CalculateReceivedDamage(realdamage, sender, "corporeal", false);
        currentHealth -= receivedDamage;

        if (absolutionTriggered)
        {
            if (currentHealth < 1 && !absolutionOnCooldown)
            {
                currentHealth = 1;

                absolutionOnCooldown = true;
                StartCoroutine(AbsolutionCooldown(absolutionCooldown));
            }

            if (currentHealth < 1)
            {
                healthBar.SetHealth(currentHealth);

                TriggerDeath(sender);

                return;
            }

            StartCoroutine(HealWithDelay(Mathf.RoundToInt(receivedDamage * 0.25f), buffsDuration, sender)); //ABSOLUTION SET TO HEAL FOR 25% OF THE RECEIVED DAMAGE

            absolutionTriggered = false;
        }

        healthBar.SetHealth(currentHealth);

        StartCoroutine(ResetTriggers());

        if (currentHealth > 0)
        {
            OnHitWithReference?.Invoke(sender);

            onInvincibility = true;
            StartCoroutine(InvincibilityCheck());
        }

        else
        {
            TriggerDeath(sender);
        }
    }

    private int CalculateReceivedDamage(float premitigationDamage, GameObject sender, string damageType, bool isActive)
    {
        float postMitigationDamage;

        CharacterStats senderStats = sender.GetComponent<CharacterStats>();

        CharacterMovement mov = sender.GetComponent<CharacterMovement>();

        //TYPE PERCENTAGE INCREASES

        switch (damageType)
        {
            case "radiant":

                premitigationDamage = premitigationDamage + premitigationDamage * senderStats.fervor / 100f;

                premitigationDamage = premitigationDamage * (1 - senderStats.radiantRes);

                break;

            case "spiritual":

                premitigationDamage = premitigationDamage + premitigationDamage * senderStats.soul / 100f;

                premitigationDamage = premitigationDamage * (1 - senderStats.spiritualRes);

                break;

            case "corporeal":

                premitigationDamage = premitigationDamage + premitigationDamage * senderStats.mortality / 100f;

                premitigationDamage = premitigationDamage * (1 - senderStats.corporealRes);

                break;

            default:

                Debug.LogWarning("Damage type came in but is not currently being handled: " + damageType);

                break;
        }

        if(isActive)
        {
            premitigationDamage = premitigationDamage + premitigationDamage * senderStats.courage / 100f;
        }

        //CALCULATE CRITICAL HITS

        if (UnityEngine.Random.Range(0,100) >= (100 - senderStats.criticalChance))
        {
            premitigationDamage = premitigationDamage + premitigationDamage * senderStats.criticalDamage;
            critTriggered = true;
        }

        //RESISTANCES CALCULATION

        if (stats.resolve >= 0)
        {
            if (UnityEngine.Random.Range(0, 100) >= (100 - senderStats.expiation))
            {
                postMitigationDamage = premitigationDamage * (100f / (100f + stats.resolve * 0.3f) / damageMitigationEfficiency) ; //EXPIATION SET TO REDUCE ARMOR TO 30%
                expiationTriggered = true;

                Debug.Log("Expiation Triggered");
            }

            else
            {
                postMitigationDamage = premitigationDamage * (100f / (100f + stats.resolve) / damageMitigationEfficiency);

            }

        }

        else
        {
            postMitigationDamage = premitigationDamage * (2f - (100f / (100f + stats.resolve) / damageMitigationEfficiency));
        }

        //POST MITIGATION MODIFIERS

        int finalDamage = Mathf.RoundToInt(postMitigationDamage + postMitigationDamage * stats.finalWish / 100f);

        if (UnityEngine.Random.Range(0, 100) >= (100 - senderStats.absolution))
        {
            absolutionTriggered = true;
        }

        if (UnityEngine.Random.Range(0, 100) >= (100 - senderStats.lifeline))
        {
            finalDamage = 1;
            lifelineTriggered = true;

            Debug.Log("Lifeline Triggered");
        }

        if (UnityEngine.Random.Range(0, 100) >= (100 - senderStats.dashEvasion) && mov.isDashing)
        {
            finalDamage = 0;
            dashEvasionTriggered = true;

            Debug.Log("Dash Evasion Triggered");
        }

        return finalDamage;
    }

    private IEnumerator HealWithDelay(int amount, int healthDiv, GameObject sender)
    {
        for (int i = 1; i <= healthDiv; i++)
        {
            yield return new WaitForSeconds((i / healthDiv) + 0.75f);

            Heal(amount / healthDiv, sender);

            healthBar.SetHealth(currentHealth);
        }
    }

    private IEnumerator AbsolutionCooldown(float delay)
    {

        yield return new WaitForSeconds(delay);
        absolutionOnCooldown = false;
    }

    public void TriggerDeath(GameObject sender)
    {
        mov.rb.linearVelocity = Vector2.zero;

        OnDeathWithReference?.Invoke(sender);
        isDead = true;

        //ADD DEATH CINEMATIC AND EFFECTS HERE
        if (sender.tag != "Player")
        {
            StopAllCoroutines();

            Debug.Log("No mame compa, s� se muri�");

            Respawn();
        }

        else
        {
            healthBar.gameObject.SetActive(false);

            animator.SetTrigger("Die");
            rb.linearVelocity = Vector2.zero;

            Debug.Log("La chingadera esa " + this.gameObject + " se muri�");
        }
    }

    private IEnumerator ResetTriggers()
    {
        yield return new WaitForSeconds(0.05f);

        critTriggered = false;
        expiationTriggered = false;
        lifelineTriggered = false;
        dashEvasionTriggered = false;
    }

    private void Respawn()
    {
        transform.position = Vector3.zero;

        stats.resetToBaseStats();
        InitializeHealth(maxHealth);

        isDead = false;

        Debug.Log("No se ocupe, ya lo reviv�");
    }

    private IEnumerator FlashOnLowHealth()
    {
        flashHit.Flash(Color.red, true);

        yield return new WaitForSeconds(2.5f);

        isFlashingOnLowHp = false;

    }

    public void DestroyEnemy()
    {
        Destroy(gameObject, 0.01f);

    }

    private void DisplayDamagePopUp(Vector2 position, int damageAmount, bool critTriggered)
    {
        GameObject damagePopUp = Instantiate(pfDamagePopUp, position, Quaternion.identity, transform);

        DamagePopUp popUp = damagePopUp.GetComponent<DamagePopUp>();

        popUp.SetupPopUp(damageAmount, critTriggered);
    }

}
