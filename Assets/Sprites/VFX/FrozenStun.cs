using Cinemachine;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class FrozenStun : MonoBehaviour
{
    public UnityEvent OnBegin, OnDone, OnShake;

    [SerializeField] private bool startFrozen;

    [SerializeField] private float cameraOrthSize = 5f, mashDelay = 0.75f;
    [SerializeField] private int hitsRequired = 5;

    private bool mashOnCooldown, firstShake;

    private CharacterMovement movement;
    private ObjectShake shake;
    private SlowMotion slowMo;
    private ButtonTutorial bt;

    private Rigidbody2D rb;

    [SerializeField] private AudioSource iceSound, iceBreak;

    [SerializeField] private ParticleSystem explosion;
    [SerializeField] private CinemachineVirtualCamera vCam;

    PlayerControls playerControls;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        movement = GetComponent<CharacterMovement>();
        shake = GetComponent<ObjectShake>();
        slowMo = GetComponent<SlowMotion>();

        if (startFrozen)
        {
            movement.isFrozen = true;
        }

    }

    private void Awake()
    {
        playerControls = new PlayerControls();
    }

    private void OnEnable()
    {
        playerControls.Enable();
    }

    private void OnDisable()
    {
        playerControls.Disable();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (movement.isFrozen)
        {

            if (playerControls.PlayerInput.Jump.ReadValue<float>() > 0.1f) //Cambiar por Movement
            {

                if (mashOnCooldown == false && hitsRequired > 0)
                {
                    iceSound.Play();
                    shake.Shake();

                    hitsRequired -= 1;

                    mashOnCooldown = true;

                    movement.UpdateAnimationState();

                    StartCoroutine(StartMashCooldown());
                }
            }

            if (mashOnCooldown == false && hitsRequired <= 0)
            {
                movement.isFrozen = false;

                iceBreak.PlayDelayed(1.35f);
                explosion.Play();


                DOTween.To(() => vCam.m_Lens.OrthographicSize, x => vCam.m_Lens.OrthographicSize = x, cameraOrthSize, 1.35f); //ORTH SIZE 6

                slowMo.EnableSlowMotion();

                Vector2 direction = (transform.position - new Vector3(-15, -7, 0)).normalized;
                rb.AddForce(direction * 24, ForceMode2D.Impulse);

                movement.CreateDust();

                OnBegin?.Invoke();

                StartCoroutine(EndCinematic());
            }
        }
    }

    private IEnumerator StartMashCooldown()
    {
        yield return new WaitForSeconds(mashDelay);
        mashOnCooldown = false;
    }

    private IEnumerator EndCinematic()
    {
        yield return new WaitForSeconds(1.25f);

        slowMo.DisableSlowMotion();

        rb.linearVelocity = Vector3.zero;
        OnDone?.Invoke();
    }
}
