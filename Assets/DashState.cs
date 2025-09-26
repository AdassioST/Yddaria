using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DashState : MonoBehaviour
{
    // Start is called before the first frame update

    public bool state = true;
    private Image sprite;

    [SerializeField] private Sprite dashFull, dashEmpty;

    void Start()
    {
        sprite = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void RefreshDashState()
    {
        if (state)
        {
            sprite.sprite = dashEmpty;
        }

        else
        {
            sprite.sprite = dashFull;
        }
    }
}
