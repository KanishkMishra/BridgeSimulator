using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// A Scriptable Object that holds information of a damage

[CreateAssetMenu(fileName = "Damage", menuName = "Damage", order = 0)]
public class Damage : ScriptableObject
{
    public string damageName;
    public string damageDescription;
    public string parentID;
    public Material color;

    int totalAmount;

    public void SetTotalAmount(int amount)
    {
        totalAmount = amount;
    }

    public int GetTotalAmount()
        { return totalAmount; }

    public string GetDamageName()
        { return damageName; }
}
