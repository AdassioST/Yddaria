using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectShake : MonoBehaviour
{
    private bool shaking = false;

    [SerializeField] private float shakeStrength = 4f;
    [SerializeField] private float duration = 0.25f;

    // Update is called once per frame
    private void Update()
    {
        if (shaking)
        {
            Vector3 newPos = transform.position + Random.insideUnitSphere * (Time.deltaTime * shakeStrength);
            newPos.y = transform.position.y;
            newPos.z = transform.position.z;

            transform.position = newPos;
        }
    }

    public void Shake()
    {
        StartCoroutine(ShakeNow());
    }

    private IEnumerator ShakeNow()
    {
        Vector3 originalPos = transform.position;

        if (shaking == false)
        {
            shaking = true;
        }

        yield return new WaitForSeconds(duration);

        shaking = false;
        transform.position = originalPos;
    }
}
