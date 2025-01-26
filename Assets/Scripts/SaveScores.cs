using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SaveScores : MonoBehaviour
{
    public TMP_InputField inputField;
    public TMP_Text scoredPoints;
    float score;

    public void SetScores()
    {
        score = float.Parse(scoredPoints.text);

        List<float> scores = new List<float>();
        List<string> names = new List<string>();

        scores.Add(PlayerPrefs.GetFloat("Score1"));
        scores.Add(PlayerPrefs.GetFloat("Score2"));
        scores.Add(PlayerPrefs.GetFloat("Score3"));
        scores.Add(PlayerPrefs.GetFloat("Score4"));
        scores.Add(PlayerPrefs.GetFloat("Score5"));

        names.Add(PlayerPrefs.GetString("Name1"));
        names.Add(PlayerPrefs.GetString("Name2"));
        names.Add(PlayerPrefs.GetString("Name3"));
        names.Add(PlayerPrefs.GetString("Name4"));
        names.Add(PlayerPrefs.GetString("Name5"));

        for (int i = 0; i < 5; i++)
        {
            if(scores[i]<=0)
            {
                scores[i] = 9999f;
            }

            if(score > scores[i] || scores[i] == 9999f)
            {
                scores.Insert(i, score);
                names.Insert(i, inputField.text);
                break;
            }
        }

        PlayerPrefs.SetFloat("Score1", scores[0]);
        PlayerPrefs.SetFloat("Score2", scores[1]);
        PlayerPrefs.SetFloat("Score3", scores[2]);
        PlayerPrefs.SetFloat("Score4", scores[3]);
        PlayerPrefs.SetFloat("Score5", scores[4]);

        PlayerPrefs.SetString("Name1", names[0]);
        PlayerPrefs.SetString("Name2", names[1]);
        PlayerPrefs.SetString("Name3", names[2]);
        PlayerPrefs.SetString("Name4", names[3]);
        PlayerPrefs.SetString("Name5", names[4]);
    }
}
