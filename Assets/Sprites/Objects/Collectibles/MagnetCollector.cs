using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagnetCollector : MonoBehaviour
{
    private void OnTriggerStay2D(Collider2D coll)
    {
        if(coll.gameObject.TryGetComponent<Anima>(out Anima anima))
        {
            anima.SetTarget(transform.parent.position);
        }
    }
}

