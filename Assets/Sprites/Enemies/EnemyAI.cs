using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EnemyAI : MonoBehaviour
{
    public UnityEvent<Vector2> OnMovementInput, OnPointerInput;

    public UnityEvent OnDash, OnJump, OnAttack;

    private Transform target;

    private Vector2 wayPoint;

    [SerializeField] private float chaseDistanceThreshold = 3, attackDistanceThreshold = 0.8f, wanderRange = 6f, wanderDistance = 3f;

    [SerializeField] private float attackDelay = 1;

    private float passedTime = 1;

    private bool chaseAI, casterAI, bossAI, chase = true, wander = true;

    public string AIType = "chase";

    private void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();

        SwitchAIType(AIType);
    }
    private void Update()
    {
        if (target == null)
            return;

        float distance = Vector2.Distance(target.position, transform.position);

        //Wander Movement
        if (wander)
        {
            OnMovementInput?.Invoke(wayPoint);

            if(Vector2.Distance(transform.position, wayPoint) < wanderRange)
            {
                SetNewDestination();
            }
        }

        //Chase on Distance Threshhold
        if (chaseAI || casterAI)
        {
            if (distance < chaseDistanceThreshold)
            {
                OnPointerInput?.Invoke(target.position);
                wander = false;

                //Attack behavior
                if (distance <= attackDistanceThreshold)
                {
                    OnMovementInput?.Invoke(Vector2.zero);

                    if (passedTime >= attackDelay)
                    {
                        passedTime = 0;
                        OnAttack?.Invoke();
                    }
                }

                //Chasing behavior
                else
                {
                    if (chase)
                    {
                        Vector2 direction = target.position - transform.position;
                        direction = direction.normalized;
                        OnMovementInput?.Invoke(direction);

                    }
                }
            }

            //Idle
            if (passedTime < attackDelay)
            {
                passedTime += Time.deltaTime;

            }
        }

        wander = true;

        if (bossAI)
        {
            Debug.Log("Boss AI Triggered");
            return;
        }

    }

    private void SwitchAIType(string AIType)
    {
        switch (AIType)
        {
            case "chase":
                chaseAI = true;

                break;

            case "caster":
                casterAI = true;

                break;

            case "boss":
                bossAI = true;

                break;


            default:
                Debug.LogWarning("AI Switch came in but is not currently being handled:" + AIType);
                break;
        }
    }

    private void SetNewDestination()
    {
        wayPoint = new Vector2(Random.Range(-wanderDistance, wanderDistance), Random.Range(-wanderDistance,wanderDistance));
    }

}
