using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterStats : MonoBehaviour
{
    public int willPower, resolve, courage, fervor, soul, mortality, relicSlots, criticalChance, maxDashes, expiation, absolution, lifeline, dashEvasion;
    public float finalWish, attackSpeed, tenacity, criticalDamage, movementSpeed, radiantRes, spiritualRes, corporealRes;

    [SerializeField] private int baseWillPower = 5, baseResolve = 5, baseCourage = 5, baseFervor = 0, baseSoul = 0, baseMortality = 0, baseRelic = 1, baseChance = 0, baseDashes = 0, baseExpiation = 0, baseAbsolution = 0, baselifeline = 0, basedashEvasion = 0;
    [SerializeField] private float baseFinalWish = 0, baseAttackSpeed = 0.3f, baseTenacity = 0.5f, baseCritical = 0.5f, baseMovementSpeed = 7f, baseRadiantRes = 0, baseSpiritualRes = 0, baseCorporealRes = 0;

    // Start is called before the first frame update
    void Start()
    {
        resetToBaseStats();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void resetToBaseStats()
    {
        willPower = baseWillPower; resolve = baseResolve; courage = baseCourage; tenacity = baseTenacity; fervor = baseFervor; soul = baseSoul; mortality = baseMortality;  relicSlots = baseRelic; criticalChance = baseChance; maxDashes = baseDashes; expiation = baseExpiation; absolution = baseAbsolution; lifeline = baselifeline; dashEvasion = basedashEvasion;
        finalWish = baseFinalWish; attackSpeed = baseAttackSpeed; criticalDamage = baseCritical; movementSpeed = baseMovementSpeed; radiantRes = baseRadiantRes; spiritualRes = baseSpiritualRes; corporealRes = baseCorporealRes;
    }
}
