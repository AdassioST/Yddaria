using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using TMPro;
using UnityEngine.InputSystem;
using Unity.VisualScripting;
using System;

public class ButtonTutorial : MonoBehaviour
{

    public CharacterMovement movement;
    public bool isVisible;

    [SerializeField] private bool startFaded;
    [SerializeField] private float fadeSpeed = 1.25f, maxOpacity = 1f;

    private SpriteRenderer sprite;

    private Animator animator;
    public RuntimeAnimatorController arrows, dash, attack, interact;


    public string requiredKey = "Move";

    public bool enableButtonTutorial, inTutorialZone = false;

    [SerializeField] private float inactiveMaxTime = 3f;
    
    private float inactiveTime;

    PlayerControls playerControls;

    private bool isRequiredKeyHeld;

    Dictionary<string, Func<float>> inputActions = new Dictionary<string, Func<float>>{};

    // Start is called before the first frame update
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        
    }

    private void Awake()
    {
        playerControls = new PlayerControls();

        inputActions.Add("Attack", () => playerControls.PlayerInput.Attack.ReadValue<float>());
        inputActions.Add("Move", () => playerControls.PlayerInput.Jump.ReadValue<float>()); //Cambiar por Movement
        inputActions.Add("Dash", () => playerControls.PlayerInput.Dash.ReadValue<float>());
        inputActions.Add("Interact", () => playerControls.PlayerInput.Interact.ReadValue<float>());

        //AÑADIR AQUI LOS INPUTS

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
    void Update()
    {

        if (inputActions.ContainsKey(requiredKey))
        {
            isRequiredKeyHeld = inputActions[requiredKey]() > 0.1f;
        }

        if (isRequiredKeyHeld && inTutorialZone && isVisible)
        {
            Fade();
            enableButtonTutorial = false;

        }

        inactiveTime += Time.deltaTime;

        if(Input.anyKey)
        {
            inactiveTime = 0;
        }
        
        if(inactiveTime >= inactiveMaxTime && inTutorialZone)
        {
            enableButtonTutorial = true;
        }

        if (!isVisible && enableButtonTutorial)
        {
            Fade();
        }
    }

    public void Fade()
    {
        if (isVisible)
        {
            sprite.DOFade(0, fadeSpeed);

            isVisible = false;
        }

        else
        {
            sprite.DOFade(maxOpacity, fadeSpeed);

            isVisible = true;
        }
    }

    public void toggleTutorialZone()
    {
        inTutorialZone = inTutorialZone ? false : true;
    }

    public void switchButtonSprite()
    {
        if (!isVisible)
        {
            if (requiredKey == "Move")
            {
                animator.runtimeAnimatorController = arrows;
            }

            if (requiredKey == "Dash")
            {
                animator.runtimeAnimatorController = dash;
            }

            if (requiredKey == "Attack")
            {
                animator.runtimeAnimatorController = attack;
            }

            if (requiredKey == "Interact")
            {
                animator.runtimeAnimatorController = interact;
            }
        }
    }
}
