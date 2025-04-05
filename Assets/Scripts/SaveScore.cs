using System;
using System.Collections;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class SaveScore : MonoBehaviour
// This script is meant to save the score to an SQL database

{
    private string secretKey = "Key4812"; // **Do not change this key without also changing the php code

    // To set up score saving on another device, these links would need to be updated to that device's ip address, i.e. http://*IP address*/*file directory path*/addscore.php?
    private string addScoreURL = "http://129.100.224.119/Inspection/addscore.php?";
    private string retrieveScoreURL = "http://129.100.224.119/Inspection/display.php";

    string tempName = "";
    public string TempName()
    {
        return tempName;
    }
    string tempScore = "";

    public string TempScore()
    {
        return tempScore;
    }

    public void RetrieveScore()
    {
        StartCoroutine(GetScores());
    }
    public void SendScore(string score)
    {
        StartCoroutine(PostScores(score));
    }

    // A currently unused coroutine to retrieve the scores from the sql data base
    IEnumerator GetScores()
    {
        UnityWebRequest hs_get = UnityWebRequest.Get(retrieveScoreURL);
        yield return hs_get.SendWebRequest();
        if (hs_get.error != null)
            Debug.Log("There was an error getting the high score: " + hs_get.error);
        else
        {
            string dataText = hs_get.downloadHandler.text;
            MatchCollection mc = Regex.Matches(dataText, @"_");
            if (mc.Count > 0)
            {
                string[] splitData = Regex.Split(dataText, @"_");
                for (int i = 0; i < mc.Count; i++)
                {
                    if (i % 2 == 0)
                        tempName += splitData[i] + ",";
                    else
                        tempScore += splitData[i] + ",";
                }
                tempName = tempName.TrimEnd(',');
                tempScore = tempScore.TrimEnd(',');
            }
        }
    }

    // Sends the score string the php code to save the scores into the sql database
    IEnumerator PostScores(string score)
    {
        string hash = HashInput(score + secretKey); // basic security precaution
        string post_url = addScoreURL + "score=" + UnityWebRequest.EscapeURL(score) + "&hash=" + hash;
        UnityWebRequest hs_post = UnityWebRequest.PostWwwForm(post_url, hash);
        yield return hs_post.SendWebRequest();
        if (hs_post.error != null)
            Debug.Log("There was an error posting the high score: " + hs_post.error);
        yield break;
    }

    // Hashes the input to the SQL server as a basic secuirty precaution
    public string HashInput(string input)
    {
        SHA256Managed hm = new SHA256Managed();
        byte[] hashValue = hm.ComputeHash(System.Text.Encoding.ASCII.GetBytes(input));
        string hash_convert = BitConverter.ToString(hashValue).Replace("-", "").ToLower();
        return hash_convert;
    }
}
