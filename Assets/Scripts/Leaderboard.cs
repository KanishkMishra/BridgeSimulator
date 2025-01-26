using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Text.RegularExpressions;


public class Leaderboard : MonoBehaviour
{
    public TMP_Text[] nameText;
    public TMP_Text[] scoreText;
    public SaveScore saveScore;

    // Start is called before the first frame update
    void Start()
    {
        saveScore.RetrieveScore();
        StartCoroutine(PostScores());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator PostScores()
    {
        string[] splitNames = Regex.Split(saveScore.TempName(), @",");
        string[] splitScores = Regex.Split(saveScore.TempScore(), @",");

        for (int i = 0; i < nameText.Length; i++)
        {
            nameText[i].text = splitNames[i];
            scoreText[i].text = splitScores[i];
        }
        yield break;
    }
}
