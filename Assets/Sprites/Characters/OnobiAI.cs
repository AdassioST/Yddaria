using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class OnobiAI : MonoBehaviour
{
    public UnityEvent<Vector2> OnMovementInput, OnPointerInput;

    [SerializeField] private Transform player;
    [SerializeField] private float idleDistanceThreshold = 3;

    [SerializeField] private Vector3 followOffset;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null)
            return;

        float distance = Vector2.Distance(player.position, transform.position);

        idleDistanceThreshold = distance;

        Vector2 direction = player.position - transform.position;
        direction = direction.normalized;

        OnMovementInput?.Invoke(direction);
    }
}
