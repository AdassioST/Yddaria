using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterMovement : MonoBehaviour
{
    public ParticleSystem dust;

    public Rigidbody2D rb;
    private CapsuleCollider2D pCollider;
    private SpriteRenderer sprite;

    private Animator anim;
    private Shadows shadows;

    private CharacterStats stats;

    [SerializeField] private LayerMask jumpableGround;

    [SerializeField] private bool isMelee = true, useMoveState = true;

    private bool facingRight = true;
    private float velocityDelta = 0f;

    public WeaponParent weaponParent;

    private Vector2 pointerInput, movementInput, pointerDirection;

    public Vector2 PointerInput { get => pointerInput; set => pointerInput = value; }
    public Vector2 MovementInput { get => movementInput; set => movementInput = value; }

    [SerializeField] private float jumpForce = 4f;
    
    public float jumpStartTime = 0.25f;

    private float jumpTime;
    private bool isJumping, spawnDust;

    public bool canDash = true, isDashing;
    public int dashAmount;

    public bool isFrozen, canAttack, canLeaveDust;

    [SerializeField] private float dashingPower = 24f, dashingTime = 0.2f, dashingCooldown = 1f;

    private enum MoveState { idle, running, jumping, falling, frozen }

    public GameObject bullet;
    public Transform bulletPos;

    private void Awake()
    {
        weaponParent = GetComponentInChildren<WeaponParent>();
    }

    // Start is called before the first frame update
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        pCollider = GetComponent<CapsuleCollider2D>();
        sprite = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        shadows = GetComponent<Shadows>();
        stats = GetComponent<CharacterStats>();

        dashAmount = stats.maxDashes;
    }



    // Update is called once per frame
    private void Update()
    {

        if (isDashing || isFrozen)
        {
            UpdateAnimationState();
            return;
        }

        pointerDirection = (pointerInput - (Vector2)transform.position).normalized;

        if (pointerDirection.x < 0)
        {
            sprite.flipX = true;
        }

        else if (pointerDirection.x > 0)
        {
            sprite.flipX = false;
        }

        if (canAttack)
        {
            weaponParent.PointerPosition = pointerInput;
            weaponParent.weaponRenderer.color = new Color(255, 255, 255, 255);
        }

        else if (!canAttack)
        {
            weaponParent.weaponRenderer.color = new Color(255, 255, 255, 0);
        }

        if (isMelee)
        {
            rb.linearVelocity = new Vector2(movementInput.x * stats.movementSpeed, rb.linearVelocity.y);
        }

        else
        {
            rb.linearVelocity = new Vector2(movementInput.x * stats.movementSpeed, movementInput.y * stats.movementSpeed);
        }

        UpdateAnimationState();

        if (isGrounded() && rb.linearVelocity.y <= 0)
        {
            dashAmount = stats.maxDashes;

            if(spawnDust == true)
            {
                CreateDust();
                spawnDust = false;
            }
        }
        else
        {
            spawnDust = true;
        }

    }

    public void UpdateAnimationState()
    {
        if (!useMoveState)
        {
            return;
        }

        MoveState state;

        if (isDashing)
        {
            state = MoveState.jumping;
        }

        if (movementInput.x > 0f)
        {
            state = MoveState.running;

            if (!facingRight && isGrounded())
            {
                facingRight = !facingRight;
                if(canLeaveDust)
                {
                    CreateDust();
                }
            }
        }

        else if (movementInput.x < 0f)
        {
            state = MoveState.running;

            if (facingRight && isGrounded())
            {
                facingRight = !facingRight;

                if (canLeaveDust)
                {
                    CreateDust();
                }
            }
        }
    

        else
        {
            if (isFrozen)
            {
                state = MoveState.frozen;
            }

            else
            {
                state = MoveState.idle;
            }
        }


        velocityDelta = rb.linearVelocity.y;

        if (velocityDelta > -2 && 2 > velocityDelta)
        {
            velocityDelta = 0;
        }

        if (velocityDelta > 0)
        {
            state = MoveState.falling;
        }

        else if (velocityDelta < 0)
        {
            state = MoveState.jumping;
        }

        anim.SetInteger("MoveState", (int)state);
    }

    public bool isGrounded()
    {
        return Physics2D.BoxCast(pCollider.bounds.center, pCollider.bounds.size, 0f, Vector2.down, .1f, jumpableGround);
    }
    
    public void CreateDust()
    {
        dust.Play();
    }

    public void PerformJump()
    {
        if (isGrounded() && !isFrozen)
        {
            isJumping = true;
            jumpTime = jumpStartTime;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

            if (canLeaveDust)
            {
                CreateDust();
            }
        }

        //Long Jump
        if (isJumping == true) 
        {
            if (jumpTime > 0)
            {

                //rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                jumpTime -= Time.deltaTime;
            }
            else
            {
                isJumping = false;
            }
        }

        isJumping = false;
    }

    public void PerformAttack()
    {

        if (!isFrozen && canAttack)
        {
            weaponParent.Attack();
            anim.SetTrigger("Attack");

        }

    }

    public void PerformDash()
    {

        if (canDash && dashAmount > 0)
        {
            StartCoroutine(Dash());
            dashAmount -= 1;

        }
    }

    public void ToggleAttack(bool enable)
    {

        if (canAttack)
        {
            weaponParent.weaponRenderer.color = new Color32(255,255,255,0);
        }

        else
        { 
            canAttack = false; 
        }
    }

    private IEnumerator Dash()
    {
        canDash = false;
        isDashing = true;
        shadows.activateEcho = true;

        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0f;

        rb.linearVelocity = pointerDirection * dashingPower;

        yield return new WaitForSeconds(dashingTime);

        rb.gravityScale = originalGravity;
        isDashing = false;
        shadows.activateEcho = false;

        yield return new WaitForSeconds(dashingCooldown);

        canDash = true;

    }

    public void StopAllMovement()
    {

        float originalGravity = rb.gravityScale;

        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;

        rb.gravityScale = originalGravity;

        UpdateAnimationState();

        if (isMelee)
        {
            anim.SetInteger("MoveState", 0);
        }

    }

    private void Shoot()
    {
        Instantiate(bullet, bulletPos.position, Quaternion.identity, transform);
    }
}

