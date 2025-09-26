using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target;

    public float smoothSpeed = 10f;
    public Vector3 offset;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        Vector3 movePosition = target.position + offset;
        Vector3 smoothPosition = Vector3.Lerp(transform.position, movePosition, smoothSpeed*Time.deltaTime);
        transform.position = smoothPosition;

    }
} 
