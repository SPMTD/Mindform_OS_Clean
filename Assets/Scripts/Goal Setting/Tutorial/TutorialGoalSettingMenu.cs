using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class TutorialGoalSettingMenu : MonoBehaviour
{
    /// <summary>
    /// --------------------- OBSOLETE --------------------
    /// </summary>

    //UI objects
    public Canvas tutorialCanvas;

    /*public Toggle missionToggle;
    public Toggle goalToggle;*/
    public Toggle todoToggle1, todoToggle2, todoToggle3;


    // Start is called before the first frame update
    void Start()
    {
        //Initialize objects
        tutorialCanvas = GameObject.Find("GoalSettingTutorial").GetComponent<Canvas>();
/*
        missionToggle = GameObject.Find("TutorialMissionToggle").GetComponent<Toggle>();
        goalToggle = GameObject.Find("TutorialGoalToggle").GetComponent<Toggle>();*/
        todoToggle1 = GameObject.Find("TutorialTodoToggle1").GetComponent<Toggle>();
        todoToggle2 = GameObject.Find("TutorialTodoToggle2").GetComponent<Toggle>();
        todoToggle3 = GameObject.Find("TutorialTodoToggle3").GetComponent<Toggle>();

        //Untoggle the toggles
        /*missionToggle.isOn = false;
        goalToggle.isOn = false;*/
        todoToggle1.isOn = false;
        todoToggle2.isOn = false;
        todoToggle3.isOn = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
