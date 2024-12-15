using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class LeftHandUIController : MonoBehaviour
{
    // Makes it so that activating one of the referenced UI elements deactivates all others
    public GameObject[] LeftHandUIs;
    public static LeftHandUIController instance;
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

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ToggleUI(GameObject onUI)
    {
        foreach(GameObject LeftHandUI in LeftHandUIs)
        {
            if (LeftHandUI != onUI)
            {
                LeftHandUI.SetActive(false);
            }
            else
            {
                LeftHandUI.SetActive(true);
            }
        }
    }
}
