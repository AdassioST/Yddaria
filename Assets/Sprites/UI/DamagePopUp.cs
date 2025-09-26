using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DamagePopUp : MonoBehaviour
{
    private Color textColor;

    private TextMeshPro text;

    private void Awake()
    {
        text = transform.GetComponent<TextMeshPro>();
    }

    public void SetupPopUp(int damageAmount, bool isCriticalHit)
    {
        text.SetText(damageAmount.ToString());

        if(isCriticalHit)
        {
            text.fontSize = 8;
            textColor = Color.red;
        }

        else
        {
            text.fontSize = 5;
            textColor = Color.white;
        }

        text.color = textColor;
    }

    public void DestroyPopUp()
    {
        Destroy(gameObject);

    }

}
