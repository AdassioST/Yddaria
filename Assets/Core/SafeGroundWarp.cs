using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SafeGroundWarp : MonoBehaviour
{
    [SerializeField] private float saveFrequency = 3f;
    [SerializeField] private GameObject player;
    public Vector2 safeGroundPosition { get; private set; } = Vector2.zero;

    private CharacterMovement movement;

    private Coroutine safeGroundCoroutine;


    // Start is called before the first frame update
    private void Start()
    {
        movement = player.GetComponent<CharacterMovement>();

        safeGroundCoroutine = StartCoroutine(SaveGroundLocation());
        safeGroundPosition = player.transform.position;
    }

    private IEnumerator SaveGroundLocation()
    {
        float time = 0f;

        while (time < saveFrequency)
        {
            time += Time.deltaTime;
            yield return null;
        }

        if (movement.isGrounded())
        {
            safeGroundPosition = player.transform.position;
        }

        safeGroundCoroutine = StartCoroutine(SaveGroundLocation());
    }

    public void WarpToSafeGround()
    {
        //Effects

        player.transform.position = safeGroundPosition;
        movement.rb.linearVelocity = Vector2.zero;
    }

    private void OnTriggerEnter2D(Collider2D coll)
    {
        if (coll.tag == "Player")
        {
            player.transform.position = safeGroundPosition;
            WarpToSafeGround();
        }
    }

}
