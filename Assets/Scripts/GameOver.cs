using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// Displays scores and saves them to the SQL database when the endgame scene is loaded

public class GameOver : MonoBehaviour
{
    public bool save = false;
    public GameObject gameOverCanvas;
    public TMP_Text[] allText;

    public GameObject player;

    public Damage[] damages;

    public SaveScore saveScore;

    // Start is called before the first frame update
    void Start()
    {
        if (save)
        {
            string result = "";
            for (int i = 0; i < allText.Length; i++)
        {
            result +=PlayerPrefs.GetInt(damages[i].GetDamageName()) + "/" + damages[i].GetTotalAmount() + "    ";
        }
            saveScore.SendScore(result);
            save = false;
        }
        /*
        gameOverCanvas.transform.LookAt(player.transform);
        gameOverCanvas.transform.Rotate(Vector3.up, -180);
        gameOverCanvas.transform.position = player.transform.position - player.transform.forward * 5f;
        */
        /*
        damages = Resources.LoadAll<Damage>("Damage");
        foreach (Damage damage in damages)
        {
            Score.instance.SetScore(damage, PlayerPrefs.GetInt(damage.name));
        }
        */
    }

    void Update()
    {

        for (int i = 0; i < allText.Length; i++)
        {
            allText[i].text = damages[i].GetDamageName() + "\n" + PlayerPrefs.GetInt(damages[i].GetDamageName()) + " / " + damages[i].GetTotalAmount();
        }
    }

    public void LoadScene(string name)
    {
        SceneManager.LoadScene(name);
    }
}
