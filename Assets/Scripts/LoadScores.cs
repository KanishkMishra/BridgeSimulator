using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System;


public class LoadScores : MonoBehaviour
{
    public TMP_Text score1, score2, score3, score4, score5, name1, name2, name3, name4, name5;
    private string emptyScore = ": 000";
    private string emptyName = "AAA";
    void Start()
    {
        score1.text = ": " + ((int)PlayerPrefs.GetFloat("Score1")).ToString("D3");
        score2.text = ": " + ((int)PlayerPrefs.GetFloat("Score2")).ToString("D3");
        score3.text = ": " + ((int)PlayerPrefs.GetFloat("Score3")).ToString("D3");
        score4.text = ": " + ((int)PlayerPrefs.GetFloat("Score4")).ToString("D3");
        score5.text = ": " + ((int)PlayerPrefs.GetFloat("Score5")).ToString("D3");

        name1.text = PlayerPrefs.GetString("Name1");
        name2.text = PlayerPrefs.GetString("Name2");
        name3.text = PlayerPrefs.GetString("Name3");
        name4.text = PlayerPrefs.GetString("Name4");
        name5.text = PlayerPrefs.GetString("Name5");

        Debug.Log("score1.text: "+score1.text);
        Debug.Log("score2.text: "+score2.text);
        Debug.Log("score3.text: "+score3.text);
        Debug.Log("score4.text: "+score4.text);
        Debug.Log("score5.text: "+score5.text);

        // correct empty score
        if (score1.text == ": 9999")
        {
            score1.text = emptyScore;
        }
        if (score2.text == ": 9999")
        {
            score2.text = emptyScore;
        }
        if (score3.text == ": 9999")
        {
            score3.text = emptyScore;
        }
        if (score4.text == ": 9999")
        {
            score4.text = emptyScore;
        }
        if (score5.text == ": 9999")
        {
            score5.text = emptyScore;
        }

        // correct empty name
        if (name1.text == "")
        {
            name1.text = emptyName;
        }
        if (name2.text == "")
        {
            name2.text = emptyName;
        }
        if (name3.text == "")
        {
            name3.text = emptyName;
        }
        if (name4.text == "")
        {
            name4.text = emptyName;
        }
        if (name5.text == "")
        {
            name5.text = emptyName;
        }
    }
}
