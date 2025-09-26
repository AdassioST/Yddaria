using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlashHit : MonoBehaviour
{
    [SerializeField] private Material flashMaterial;

    [SerializeField] private float flashDuration = 0.2f;

    private SpriteRenderer sprite;
    private Material originalMaterial;
    private Coroutine flashRoutine;

    // Start is called before the first frame update
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();

        originalMaterial = sprite.material;

        flashMaterial = new Material(flashMaterial);
       
    }

    private IEnumerator FlashRoutine(Color color, bool darken)
    {
        sprite.material = flashMaterial;

        Color finalColor = color;

        if (darken)
        {
            finalColor = finalColor * 0.35f;
            finalColor.a = 0.65f;
        }

        flashMaterial.color = finalColor;

        yield return new WaitForSeconds(flashDuration);

        sprite.material = originalMaterial;

        flashRoutine = null;
    }

    public void Flash(Color color, bool darken)
    {
        if(flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
        }

        flashRoutine = StartCoroutine(FlashRoutine(color, darken));

    }

}
