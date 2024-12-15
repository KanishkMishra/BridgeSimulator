using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Score : MonoBehaviour
{
    // This class contains a dictionarty that stores the scores and methods for viewing and changing them
    Dictionary<string, int> score;
    public static Score instance;
    public Debugger debugger;

    // Start is called before the first frame update
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start() // Creates a dictionary with a key for each type of damage
    {
        score = new Dictionary<string, int>();
        Damage[] damages = Resources.LoadAll<Damage>("Damage");
        debugger.AddText("Damages Length: " + damages.Length);
        foreach (Damage damage in damages)
        {
            debugger.AddText("Damages: " + damage);
            score.Add(damage.damageName, 0);
            debugger.AddText("Error");
        }

    }

    public void SetScore(Damage damage, int amount)
    {
        score[damage.damageName] += amount;
    }

    public int GetScore(Damage damage)
    {
        return score[damage.damageName];
    }

    public void IncreaseScore(Damage damage)
    {
        score[damage.damageName]++;
    }

    public void DecreaseScore(Damage damage)
    {
        score[damage.damageName]--;
    }

    public void SetScore(string damageName, int amount)
    {
        score[damageName] += amount;
    }

    public int GetScore(string damageName)
    {
        return score[damageName];
    }

    public void IncreaseScore(string damageName)
    {
        score[damageName]++;
    }

    public void DecreaseScore(string damageName)
    {
        score[damageName]--;
    }
}
