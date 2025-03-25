using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TimeLeaderboard : MonoBehaviour
{
    public string GameMode = "TimeTrial";
    public TMP_Text[] nameText;
    public TMP_Text[] scoreText;
    private string emptyScore = "--:--";
    private string emptyName = "(Player Name)";
    private float nullScore = 99999f;
    private int totalScoresStored = 100; // Keep more than 5 for statistical purposes

    void Start()
    {
        LoadScores();
    }

    string FloatToClock(float _currentTime)
    {
        if (_currentTime <= 0 || _currentTime >= nullScore) return emptyScore;
        TimeSpan time = TimeSpan.FromSeconds(_currentTime);
        return time.Minutes.ToString("D2") + ":" + time.Seconds.ToString("D2");
    }

    void LoadScores()
    {
        for (int i = 0; i < 5; i++) // Only displaying top 5
        {
            float score = PlayerPrefs.GetFloat(GameMode+"Score" + (i + 1), nullScore);
            string name = PlayerPrefs.GetString(GameMode+"Name" + (i + 1), "");

            scoreText[i].text = FloatToClock(score);
            nameText[i].text = string.IsNullOrEmpty(name) ? emptyName : name;
        }
    }

    public void SaveScores(float timeScore, string playerName)
    {
        List<float> scores = new List<float>();
        List<string> names = new List<string>();

        // Load existing scores and names (keeping up to totalScoresStored)
        for (int i = 0; i < totalScoresStored; i++)
        {
            float score = PlayerPrefs.GetFloat(GameMode+"Score" + (i + 1), nullScore);
            string name = PlayerPrefs.GetString(GameMode+"Name" + (i + 1), emptyName);
            scores.Add(score);
            names.Add(name);
        }

        // Insert new score in the correct position
        for (int i = 0; i < scores.Count; i++)
        {
            if (timeScore < scores[i])
            {
                scores.Insert(i, timeScore);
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
            PlayerPrefs.SetFloat(GameMode+"Score" + (i + 1), scores[i]);
            PlayerPrefs.SetString(GameMode+"Name" + (i + 1), names[i]);
        }

        PlayerPrefs.Save(); // Ensure data is saved
    }
}
