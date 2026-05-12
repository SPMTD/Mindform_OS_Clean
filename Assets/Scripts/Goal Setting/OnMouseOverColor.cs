using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class OnMouseOverColor : MonoBehaviour
{
    //Scripts
    GoalSettingMenu gsm;

    //When the mouse hovers over the GameObject, it turns to this color (red)
    Color goParent_MouseOverColor = Color.red;

    //This stores the GameObject’s original color
    Color goParent_OriginalColor;

    //Store gameobjects
    public Toggle toggle;
    public Image goParent;
    public GameObject goParentObject;

    //Bools
    bool selected = false;

    //Strings
    public string selectedMission = "";
    public string selectedGoal = "";

    void Start()
    {
        //Initiate scripts
        gsm = GetComponentInParent<GoalSettingMenu>();

        //Fetch the mesh renderer component from the GameObject
        toggle = GetComponentInChildren<Toggle>();
        goParent = toggle.GetComponentInParent<Image>();
        goParentObject = GameObject.Find("Image").GetComponent<GameObject>();

        //Store original color
        goParent_OriginalColor = goParent.color;

        AssignEvent();
    }

    //Create event triggers for mouse hover and exit 
    void AssignEvent()
    {
        //Create trigger
        EventTrigger eventTrigger = goParent.gameObject.AddComponent<EventTrigger>();

        //Create entries
        EventTrigger.Entry eventEntry = new EventTrigger.Entry();
        EventTrigger.Entry eventExit = new EventTrigger.Entry();

        //Define event
        eventEntry.eventID = EventTriggerType.PointerEnter;
        eventExit.eventID = EventTriggerType.PointerExit;

        //define callbacks
        eventEntry.callback.AddListener((data) => { OnPointerEnterDelegate((PointerEventData)data); });
        eventExit.callback.AddListener((data) => { OnPointerExitDelegate((PointerEventData)data); });

        //Add triggers
        eventTrigger.triggers.Add(eventEntry);
        eventTrigger.triggers.Add(eventExit);
    }

    //Mouse hover event
    public void OnPointerEnterDelegate(PointerEventData data)
    {
        goParent.color = goParent_MouseOverColor;
    }

    //Mouse exit event
    public void OnPointerExitDelegate(PointerEventData data)
    {        
        goParent.color = goParent_OriginalColor;
    }

    public void MissionPointerClick(RectTransform rt)
    {
        Debug.Log(rt.name);
        selectedMission = rt.name;

        //goParent.color = Color.yellow;

        gsm.GenerateGoalsForSelectedMission(rt);
    }

    public void GoalPointerClick(RectTransform rt)
    {
        Debug.Log(rt.name);
        selectedGoal = rt.name;

        //goParent.color = Color.yellow;

        gsm.GenerateTodosForSelectedGoal(rt);
    }
}