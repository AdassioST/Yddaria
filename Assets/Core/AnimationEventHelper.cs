using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class AnimatorHelper : MonoBehaviour
{
    public UnityEvent OnAttackPerformed, OnAnimationEventTriggered, OnAnimationEndTriggered;

    public void TriggerAnimationEvent()

    {
        OnAnimationEventTriggered?.Invoke();
    }
    public void TriggerAttack()

    {
        OnAttackPerformed?.Invoke();
    }

    public void TriggerAnimationEnd()

    {
        OnAnimationEndTriggered?.Invoke();
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
