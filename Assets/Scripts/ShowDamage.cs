using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ShowDamage : MonoBehaviour
{
    // prepares the damage info to be displayed in the pop-up menu

    public TMP_Text damageInfo;
    Damage hoveredDamage;

    public Debugger debugger;

    // Start is called before the first frame update
    void Start()
    {
        //damageInfo = GetComponent<TMP_Text>();
        damageInfo.text = "\nFeature: ---\nDescription: ---";
    }

    //Populates the damage info canvas for the appropriate damage
    public void PopulateCanvas(DamageType damage)
    {
        //debugger.AddText("Entered Populate Canavs");
        if (damage != null && damage.damageType != null)
        {
            // debugger.AddText("Feature exists for canvas population");
            hoveredDamage = damage.damageType;
            damageInfo.text = "\nFeature: " + hoveredDamage.damageName + "\nDescription: " + hoveredDamage.damageDescription;
            // debugger.AddText("canvas populated with feature info");
        }
        else
        {
            //debugger.AddText("Feature doesn't exist");
            damageInfo.text = "\nFeature: ---\nDescription: ---";
            //debugger.AddText("canvas populated with empty feature");
        }
        
    }

    public string GetText()
    {
        return damageInfo.text;
    }
}
