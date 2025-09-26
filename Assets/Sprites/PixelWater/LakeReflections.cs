using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LakeReflections : MonoBehaviour
{
    [SerializeField] private Transform cam;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(cam.position.x, transform.position.y, transform.position.z);
    }
}
