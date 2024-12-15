using System.Collections;
using UnityEngine;
using Oculus.Interaction.Input;
using static UnityEngine.GraphicsBuffer;
using Unity.VisualScripting;

public class PauseScript : MonoBehaviour
{
    // Toggles the pause menu and stops the time
    public GameObject pauseCanvas;

    // Coroutine reference
    Coroutine toggleCoroutine;

    private void Awake()
    {
        Time.timeScale = 1;
    }

    // Check each frame if the pause button is being pressed
    void Update()
    {
        if (OVRInput.Get(OVRInput.RawButton.Start))
        {
            // Check if coroutine is running before starting another instance
            if (toggleCoroutine == null)
                toggleCoroutine = StartCoroutine(TogglePauseCanvas());
        }
    }

    IEnumerator TogglePauseCanvas()
    {
        if (Time.timeScale == 1)
        {
            Time.timeScale = 0;
            // Pause to prevent rapid toggling
            yield return new WaitForSecondsRealtime(0.2f);
            pauseCanvas.SetActive(true);
            // Disable movement when puased
            transform.Find("LocomotionControllerClose").gameObject.SetActive(false);
            
            // Position the pause menu
            Vector3 targetForward = transform.forward;
            // Calculate the new position based on the target's position, forward direction, and distance
            Vector3 newPosition = transform.position + (targetForward * 2) + Vector3.up * 0.3f;
            // Set the GameObject's position to the new position
            pauseCanvas.transform.position = newPosition;
            pauseCanvas.transform.LookAt(transform);
            pauseCanvas.transform.Rotate(Vector3.up, -180);
        }
        else
        {
            Time.timeScale = 1;
            // Pause to prevent rapid toggling
            yield return new WaitForSecondsRealtime(0.2f);
            pauseCanvas.SetActive(false);
            // Enable movement on resume
            transform.Find("LocomotionControllerClose").gameObject.SetActive(true);
        }

        // Reset coroutine reference
        toggleCoroutine = null;
    }
}
