using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class PopulateEndGameScores : MonoBehaviour
{
    // Summary: This script counts the number of each kind of damage in the scene to be displayed in the endgame scene

    Damage[] damages;
    //public Debugger debugger;

    // finds the parents for each damage type from the parentID in the damage object and counts the number of children
    void Start()
    {
        damages = Resources.LoadAll<Damage>("Damage");

        GameObject[] damageParents = new GameObject[damages.Length];

        for (int i = 0; i < damages.Length; i++)
        {
            damageParents[i] = FindObjectByName(damages[i].parentID);
            if (damageParents[i] != null)
            {
                damages[i].SetTotalAmount(damageParents[i].transform.childCount);
                //debugger.AddText("\n?!" + damages[i].parentID + " : " + damageParents[i].transform.childCount);
            }
            else
            {
                damages[i].SetTotalAmount(0);
                //debugger.AddText("\nNo Parent found");
            }
        }

    }

    //Finds an object in the scene by name
    GameObject FindObjectByName(string name)
    {
        GameObject[] objects = Resources.FindObjectsOfTypeAll<GameObject>();

        foreach (GameObject obj in objects)
        {
            if (obj.name == name)
            {
                return obj;
            }
        }

        return null;
    }
}
