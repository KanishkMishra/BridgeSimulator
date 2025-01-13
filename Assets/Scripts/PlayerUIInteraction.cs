using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class PlayerUIInteraction : MonoBehaviour
{
    public Camera playerCamera;
    public float rayLength = 5f;
    public LayerMask interactableLayer;
    public Material rayMaterial; // Assign a visible material for the ray
    public float mouseSensitivity = 100f;

    private LineRenderer lineRenderer;
    private float xRotation = 0f;

    void Start()
    {
        // Lock the cursor to the center of the screen (optional, can be removed for VR)
        Cursor.lockState = CursorLockMode.Locked;

        // Add and configure the LineRenderer
        lineRenderer = gameObject.AddComponent<LineRenderer>();
        lineRenderer.startWidth = 0.02f;
        lineRenderer.endWidth = 0.02f;
        lineRenderer.material = rayMaterial;
        lineRenderer.positionCount = 2;
    }

    void Update()
    {
        HandleMouseLook();
        RenderRayAndInteract();
    }

    void HandleMouseLook()
    {
        // Mouse look control (optional for VR setup)
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        playerCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    void RenderRayAndInteract()
    {
        // Raycasting to interact with the environment/UI
        Vector3 rayOrigin = playerCamera.transform.position;
        Vector3 rayDirection = playerCamera.transform.forward;

        Ray ray = new Ray(rayOrigin, rayDirection);
        RaycastHit hit;

        Vector3 rayEnd = rayOrigin + rayDirection * rayLength;

        Debug.DrawRay(rayOrigin, rayDirection * rayLength, Color.red);
        Debug.Log("Ray Direction: " + rayDirection);

        // Check if the ray hits an object in the interactable layer
        if (Physics.Raycast(ray, out hit, rayLength, interactableLayer))
        {
            rayEnd = hit.point;

            // Interaction with buttons if clicked
            if (Input.GetMouseButtonDown(0)) // Left mouse button
            {
                var pointerEventData = new PointerEventData(EventSystem.current);
                pointerEventData.position = new Vector2(Screen.width / 2, Screen.height / 2); // Center screen

                var raycastResults = new List<RaycastResult>();
                EventSystem.current.RaycastAll(pointerEventData, raycastResults);

                foreach (var result in raycastResults)
                {
                    Button button = result.gameObject.GetComponent<Button>();
                    if (button != null)
                    {
                        button.onClick.Invoke(); // Click the button
                        break;
                    }
                }
            }
        }

        // Update LineRenderer to visualize the ray
        lineRenderer.SetPosition(0, rayOrigin);
        lineRenderer.SetPosition(1, rayEnd);
    }
}
