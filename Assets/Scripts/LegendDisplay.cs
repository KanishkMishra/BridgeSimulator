using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using TMPro;
using Oculus.Interaction.Input;
using UnityEditor;
using static UnityEngine.GraphicsBuffer;
using Unity.VisualScripting;

namespace Oculus.Interaction
{

}
public class LegendDisplay : MonoBehaviour
{
    // This script control toggling the legend display and finds an initial position until the lookAtPlayer script takes over
    public GameObject Legend;
    public Transform player;

    public bool toggleAllowed;
    // Start is called before the first frame update
    void Start()
    {
        toggleAllowed = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (OVRInput.Get(OVRInput.RawButton.B))
        {
            if (toggleAllowed)
            {
                UpdateCanvasPos();
            }
            StartCoroutine(ToggleLegendCanvas());
        }
    }

    IEnumerator ToggleLegendCanvas()
    {
        if (toggleAllowed)
        {
            toggleAllowed = false;
            //debugger.AddText("X button pressed");
            if (CanvasEnabled(Legend))
            {
                //debugger.AddText("Legend Canvas was enabled so disabling it");
                DisableCanvas(Legend);
                yield return new WaitForSeconds(0.4f);
            }
            else
            {
                //debugger.AddText("Legend Canvas was disabled so enabling it");
                EnableCanvas(Legend);
                yield return new WaitForSeconds(0.4f);
            }
            toggleAllowed = true;
        }


    }

    public bool CanvasEnabled(GameObject Canvas)
    {
        return Canvas.activeSelf;
    }
    public void EnableCanvas(GameObject Canvas)
    {
        Canvas.SetActive(true);
    }

    public void DisableCanvas(GameObject Canvas)
    {
        Canvas.SetActive(false);
    }

    public void UpdateCanvasPos()
    {
        Vector3 targetForward = player.forward;
        Vector3 newPosition = player.position + targetForward;
        Legend.transform.position = newPosition;
        Legend.transform.LookAt(player);
        Legend.transform.Rotate(Vector3.up, -180);
    }
}
