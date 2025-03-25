using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonController : MonoBehaviour
{
    // This script contains code for all of the level select and pause menu buttons

    // These two references are only required when this script is attatched to the pause menu
    public GameObject pauseCanvas;
    public GameObject teleporter; // This is the closeRangeTeleporter in the player controller

    // CHANGE BRIDGE SCENE NAME HERE
    private string bridgeOne = "InfoScene";

    // Loads the Level Selection Screen when Play button is pressed
    public void OnPlayClick()
    {
        SceneManager.LoadSceneAsync("levelSelect");
    }
    // Loads the Main Menu Screen when Back button is pressed
    public void onBackClick()
    {
        SceneManager.LoadSceneAsync("mainMenu");
    }
    // Application terminates when Exit button is pressed
    public void onExitClick()
    {
        Application.Quit();
    }
    // Loads the first bridge when the Bridge 1 button is pressed
    public void onLevelOneSelect()
    {
        SceneManager.LoadSceneAsync(bridgeOne);
    }

    public void onTutorialSelect()
    {
        SceneManager.LoadSceneAsync("TutorialScene");
    }

    public void onResumeSelect()
    {
        Time.timeScale = 1;
        pauseCanvas.SetActive(false);
        teleporter.SetActive(true);        
    }

    public void onTimeTrial()
    {
        SceneManager.LoadSceneAsync("UpdatedTimeTrial");
    }

    public void onFullTimeTrial()
    {
        SceneManager.LoadSceneAsync("TrueTimeTrial");
    }

    public void OnEvaluation()
    {
        SceneManager.LoadSceneAsync("Evaluation");
    }

    /*public void onTestLevelSelect()
    {
        SceneManager.LoadScene("TestScene");
    }*/

    // This function finds all damage objects in the scene through their parents and enables the mesh renderer to make them visable
    public void onRevealAllDamageSelect()
    {
        Damage[] damages = Resources.LoadAll<Damage>("Damage");
        
        foreach (Damage damage in damages)
        {
            GameObject d = FindObjectByName(damage.parentID);
            if (d != null) {
                for (int i = 0; i < d.transform.childCount; i++)
                {
                    d.transform.GetChild(i).gameObject.GetComponent<MeshRenderer>().enabled = true;
                }
            }
        }
        
        Time.timeScale = 1;
        pauseCanvas.SetActive(false);
        teleporter.SetActive(true);
    }

    // Used by onRevealAllDamageSelect to find the instances of damage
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

    public void onEndEval()
    {
        Time.timeScale = 1;
        pauseCanvas.SetActive(false);
        CountUpTimer.instance.EndGame();
    }
}
