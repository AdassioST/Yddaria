using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class KnockbackFeedback : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;

    public float knockbackStrength = 16, stunTime = 0.5f;

    public UnityEvent OnBegin, OnDone;

    private CharacterStats stats;

    // Start is called before the first frame update
    void Start()
    {
        stats = GetComponent<CharacterStats>();

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void PlayFeedback(GameObject sender)
    {
        StopAllCoroutines();
        OnBegin?.Invoke();

        Vector2 direction = (transform.position - sender.transform.position).normalized;

        rb.AddForce(direction * knockbackStrength, ForceMode2D.Impulse);

        StartCoroutine(Reset());
    }

    private IEnumerator Reset()
    {
        yield return new WaitForSeconds(stunTime * (1 - stats.tenacity));
        rb.linearVelocity = Vector3.zero;
        OnDone?.Invoke();
    }
}
