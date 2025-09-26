using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AnimatedScroll : MonoBehaviour
{


    [SerializeField] private Image image;
    [SerializeField] private Vector2 movSpeed;

    [SerializeField] private Material material;

    private Vector2 offset;

    // Start is called before the first frame update
    void Start()
    {
        image.material = material;
    }

    // Update is called once per frame
    void Update()
    {
        offset = movSpeed * Time.deltaTime;
        image.material.mainTextureOffset += offset;
    }
}
