using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;
using static Unity.VisualScripting.Member;
using UnityEngine.InputSystem.Android;

public class TextTrigger : MonoBehaviour
{
    [SerializeField] private float fadeSpeed = 0.35f, maxOpacity = 0.6f;

    public bool isVisible, skip;

    public TMP_Text text;

    private int counter;

    // Start is called before the first frame update
    void Start()
    {
        if (!isVisible)
        {
            text.color = new Color(text.color.r, text.color.g, text.color.b, 0);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerEnter2D(Collider2D coll)
    {
        if (coll.tag == "Player" && !isVisible)
        {
            if (counter == 0 && skip) 
            {
                counter++;

                return;
            }

            FadeText(maxOpacity, fadeSpeed);
        }
    }

    void OnTriggerExit2D(Collider2D coll)
    {

        if (coll.tag == "Player" && isVisible)
        {
            FadeText(maxOpacity, fadeSpeed);

        }
    }

    public void FadeText(float maxOpacity, float fadeSpeed)
    {
        if (isVisible)
        {
            text.color = new Color(text.color.r, text.color.g, text.color.b, 0);
            //text.DOFade(0, fadeSpeed);

            isVisible = false;
        }

        else
        {
            text.color = new Color(text.color.r, text.color.g, text.color.b, maxOpacity);
            //text.DOFade(maxOpacity, fadeSpeed);

            isVisible = true;
        }
    }
}
