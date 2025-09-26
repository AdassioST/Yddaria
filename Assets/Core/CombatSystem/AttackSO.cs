using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu (menuName = "Attacks/Base Attack")]
public class AttackSO : ScriptableObject
{
    public AnimatorOverrideController animatorOV;

    //ADD HERE PARAMETERS OF EACH INDIVIDUAL ATTACK
    public float damage, knockbackStrength, stunTime;
}
