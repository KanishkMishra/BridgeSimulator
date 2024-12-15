using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using TMPro;
using Oculus.Interaction.Input;

public class TimeDisplayCanvas : MonoBehaviour
{
    // This script toggles the timer, positions the timer, and retrieves the time to be displayed.
    public GameObject Timer;
    public TMP_Text timeText;

    public bool useCountUpTimer; // Toggle to use CountUpTimer

    public GameObject player;
    public Debugger debugger;

    public ControllerRef LeftController;

    float minDistance = 0.3f; // The closest the timer can be to the camera

    public bool toggleAllowed;

    // Start is called before the first frame update
    void Start()
    {
        toggleAllowed = true;
    }

    // Update is called once per frame
    void Update()
    {
        UpdateCanvasText();
        UpdateCanvasPos();
        if (OVRInput.Get(OVRInput.RawButton.Y))
        {
            StartCoroutine(ToggleCanvas());
        }
    }

    IEnumerator ToggleCanvas()
    {
        if (toggleAllowed)
        {
            toggleAllowed = false;
            //debugger.AddText("X button pressed");
            if (CanvasEnabled())
            {
                //debugger.AddText("Timer Canvas was enabled so disabling it");
                DisableCanvas();
                yield return new WaitForSeconds(0.4f);
            }
            else
            {
                //debugger.AddText("Timer Canvas was disabled so enabling it");
                EnableCanvas();
                //debugger.AddText("Updating Timer Canvas Postion");
                UpdateCanvasPos();
                yield return new WaitForSeconds(0.4f);
            }
            toggleAllowed = true;
        }


    }

    public bool CanvasEnabled()
    {
        return Timer.activeSelf;
    }
    public void EnableCanvas()
    {
        Timer.SetActive(true);
    }

    public void DisableCanvas()
    {
        Timer.SetActive(false);
    }

    public void UpdateCanvasText()
    {
        if (useCountUpTimer)
        {
            timeText.text = CountUpTimer.instance.GetFormattedTime(); // Use CountUpTimer if enabled
        }
        else
        {
            timeText.text = CountdownTimer.instance.GetFormattedTime();
        }
    }

    public void UpdateCanvasPos()
    {
        if (LeftController.TryGetPose(out Pose rootPose))
        {
            // Positions the timer above the left hand in the xz plane, unless it is too close to the camera,
            // and moves with a the left hands verticle movement scaled down
            Timer.transform.position = rootPose.position + Vector3.up * (player.transform.position.y - rootPose.position.y + 0.25f)*0.4f;
            Timer.transform.LookAt(player.transform.position);
            Timer.transform.Rotate(Vector3.up, -180);
            if (Vector3.Distance(Timer.transform.position, player.transform.position) < minDistance)
            {
                Timer.transform.position = Vector3.MoveTowards(Timer.transform.position, player.transform.position, -minDistance + Vector3.Distance(Timer.transform.position, player.transform.position));
            }
        }
    }
}
