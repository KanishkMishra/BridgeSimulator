using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Leaderboard : MonoBehaviour
{
    public string GameMode = "Standard";
    public TMP_Text[] nameText;
    public TMP_Text[] scoreText;
    private string emptyScore = "000";  
    private string emptyName = "(Player Name)";
    private int totalScoresStored = 100; // Keep more than 5 for statistical purposes

    void Start()
    {
        LoadScores();
    }

    void LoadScores()
    {
        // Display top 5
        for (int i = 0; i < 5; i++) 
        {
            // Default is 0 defects found
            int score = PlayerPrefs.GetInt(GameMode + "Score" + (i + 1), 0); 
            string name = PlayerPrefs.GetString(GameMode + "Name" + (i + 1), "");

            scoreText[i].text = score.ToString("D3"); 
            nameText[i].text = string.IsNullOrEmpty(name) ? emptyName : name;
        }
    }

    public void SaveScores(int defectsFound, string playerName)
    {
        List<int> scores = new List<int>();
        List<string> names = new List<string>();

        // Load existing scores and names (keeping up to totalScoresStored)
        for (int i = 0; i < totalScoresStored; i++)
        {
            int score = PlayerPrefs.GetInt(GameMode + "Score" + (i + 1), 0);
            string name = PlayerPrefs.GetString(GameMode + "Name" + (i + 1), emptyName);
            scores.Add(score);
            names.Add(name);
        }

        // Insert new score in the correct position
        for (int i = 0; i < scores.Count; i++)
        {
            if (defectsFound > scores[i] || names[i] == emptyName) 
            {
                scores.Insert(i, defectsFound);
                names.Insert(i, playerName);
                break;
            }
        }

        // Ensure we store only the top totalScoresStored scores
        if (scores.Count > totalScoresStored)
        {
            scores.RemoveAt(totalScoresStored);
            names.RemoveAt(totalScoresStored);
        }

        // Save updated list back to PlayerPrefs
        for (int i = 0; i < totalScoresStored; i++)
        {
            PlayerPrefs.SetInt(GameMode + "Score" + (i + 1), scores[i]);
            PlayerPrefs.SetString(GameMode + "Name" + (i + 1), names[i]);
        }

        PlayerPrefs.Save(); // Ensure data is saved
    }
}