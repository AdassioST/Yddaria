using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EchoTrail : MonoBehaviour
{
    private SpriteRenderer sprite;
    private Shader shader;
    public Color _color;
    
    // Start is called before the first frame update
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        shader = Shader.Find("GUI/Text Shader");
    }

    void ColorSprite()
    {
        sprite.material.shader = shader;
        sprite.color = _color;
    }

    public void FinishTrail()
    {
        gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        ColorSprite();
    }
}
