using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using DG.Tweening;

public class Anima : MonoBehaviour, ICollectible
{
    public static event Action OnAnimaCollected;
    private Rigidbody2D rb;

    [SerializeField] private float magnetSpeed = 5f;

    bool hasTarget;
    public Vector3 targetPos;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    public void Collect()
    {
        Debug.Log("Anima Collected.");
        Destroy(gameObject);
        OnAnimaCollected?.Invoke();
    }

    private void FixedUpdate()
    {
        if (hasTarget)
        {
            Vector2 targetDirection = (targetPos - transform.position).normalized;
            rb.linearVelocity = new Vector2(targetDirection.x, targetDirection.y) * magnetSpeed;
        }
    }

    public void SetTarget(Vector3 position)
    {
        targetPos = position;
        hasTarget = true;
    }

}
