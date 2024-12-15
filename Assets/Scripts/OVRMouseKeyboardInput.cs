using UnityEngine;
using UnityEngine.EventSystems;
// Access code (gitlab): glpat-j_iaG6g6SJoYUUMF4_1U
public class OVRMouseKeyboardInput : MonoBehaviour
{
    public Transform cameraRig; // The parent object of the OVRCameraRig
    public float rotationSpeed = 2.0f;
    public float moveSpeed = 2.0f;
    public EventSystem eventSystem; // Reference to the Event System

    private Vector3 moveDirection;

    void Update()
    {
        // Rotate the camera rig using mouse input
        float mouseX = Input.GetAxis("Mouse X") * rotationSpeed;
        float mouseY = Input.GetAxis("Mouse Y") * rotationSpeed;

        Vector3 rotation = cameraRig.eulerAngles;
        rotation.x -= mouseY;
        rotation.y += mouseX;
        cameraRig.eulerAngles = rotation;

        // Move the camera rig using keyboard input
        moveDirection = Vector3.zero;
        if (Input.GetKey(KeyCode.W)) moveDirection += cameraRig.forward;
        if (Input.GetKey(KeyCode.S)) moveDirection -= cameraRig.forward;
        if (Input.GetKey(KeyCode.A)) moveDirection -= cameraRig.right;
        if (Input.GetKey(KeyCode.D)) moveDirection += cameraRig.right;

        cameraRig.position += moveDirection * moveSpeed * Time.deltaTime;

        // Temporarily enable the Event System for UI interaction
        if (Input.anyKey)
        {
            if (!eventSystem.gameObject.activeSelf)
            {
                eventSystem.gameObject.SetActive(true);
            }

            HandleUIInput();
        }
    }

    private void HandleUIInput()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            GameObject selectedObject = EventSystem.current.currentSelectedGameObject;

            if (selectedObject != null)
            {
                Debug.Log($"Selected Object: {selectedObject.name}");
                var button = selectedObject.GetComponent<UnityEngine.UI.Button>();

                if (button != null)
                {
                    Debug.Log($"Invoking button click for: {button.name}");
                    button.onClick.Invoke();
                }
                else
                {
                    Debug.LogWarning("Selected object is not a button.");
                }
            }
            else
            {
                Debug.LogWarning("No UI element is currently selected.");
            }
        }
    }
}
