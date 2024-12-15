using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Oculus.Interaction;
using Oculus.Interaction.Input;

// This script controls objects that are highlighted when hovered by the controller ray
// and display pop up menus with feature info when selected

public class LearningObject : MonoBehaviour
{
    GameObject DamageInfoCurvedCanvas;
    DamageType selectedDamage;
    ShowDamage showDamage;
    GameObject player;
    Debugger debugger;

    //bool isMeshOn;

    //Gets all the neccessary objects from the scene
    private void Start()
    {

        selectedDamage = gameObject.GetComponent<DamageType>();
        if (selectedDamage == null)
        {
            debugger.AddText("Damage not found");
        }

        DamageInfoCurvedCanvas = FindObjectByName("See Damage Canvas");
        if (DamageInfoCurvedCanvas == null)
        {
            Debug.LogError("Damage info curved canvas not found");
        }

        showDamage = FindObjectByName("GameController").GetComponent<ShowDamage>();
        if (showDamage == null)
        {
            debugger.AddText("show damage not found");
        }


        player = FindObjectByName("PlayerController");
        if (player == null)
        {
            Debug.LogError("player not found");
        }


        Transform parentTransform = FindObjectByName("DebugPanel").transform;
        Transform childTransform = parentTransform.Find("Debugger");
        debugger = childTransform.gameObject.GetComponent<Debugger>();
        if (debugger == null)
        {
            Debug.LogError("Debugger not found");
        }

        //isMeshOn = false;
    }

    //Finds an object in the scene by name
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

    //Called when the pin is hovered at and unhovered from
    public void HandlePointerEvent(PointerEvent pointerEvent)
    {
        Pose pointedTransform = (Pose)pointerEvent.Pose;

        PointerEventType pointerEventType = pointerEvent.Type;

        ChooseAction(pointerEventType, pointedTransform);

        //DamageInfoCurvedCanvas = Instantiate(DamageInfoCurvedCanvasPrefab);
    }

    //Called if the pin is hovered at
    void HoveredAction(Pose hoverData)
    {
        debugger.AddText("Hovered on damage");
        //debugger.AddText("Hovered On Curved Canvas: Position: " + DamageInfoCurvedCanvas.transform.position + " Canvas Text: " + showDamage.GetText() + " Is Canvas Active: " + DamageInfoCurvedCanvas.activeSelf);

        //DamageInfoCurvedCanvas.transform.position = hoverData.position + Vector3.up;
        //DamageInfoCurvedCanvas.transform.LookAt(player.transform);
        //DamageInfoCurvedCanvas.transform.Rotate(Vector3.up, 180);

        debugger.AddText("Populated Show canvas");
        transform.GetComponent<MeshRenderer>().enabled = true;
                
        //isMeshOn = true;
    }

    //Called if the pin is unhovered from
    void UnHoveredAction()
    {
        //debugger.AddText("Not Hovered on Pin");
        transform.GetComponent<MeshRenderer>().enabled = false;
        //debugger.AddText("Unhovered on Curved Canvas: Is canvas Active: " + DamageInfoCurvedCanvas.activeSelf);
        //isMeshOn = false;
        DamageInfoCurvedCanvas.SetActive(false);
    }

    //Called if the pin is selected
    void SelectedAction(Pose rayTransformData)
    {
        showDamage.PopulateCanvas(selectedDamage);

        // LeftHandUIController.instance.ToggleUI(RemoveDamageCanvas);        
        DamageInfoCurvedCanvas.transform.localPosition = rayTransformData.position + Vector3.up;
        DamageInfoCurvedCanvas.SetActive(true);
    }

    //Depending on the pointer event type the hover or unhover function is called
    void ChooseAction(PointerEventType pointerEventType, Pose pointedTransform)
    {
        if (pointerEventType.Equals(PointerEventType.Hover))
        {
            HoveredAction(pointedTransform);
        }
        if (pointerEventType.Equals(PointerEventType.Unhover))
        {
            UnHoveredAction();
        }
        if (pointerEventType.Equals(PointerEventType.Select))
        {
            SelectedAction(pointedTransform);
            //debugger.AddText("Pin Selected!");
        }
    }
}