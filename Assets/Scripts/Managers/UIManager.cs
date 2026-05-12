using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIManager : MonoBehaviour
{
    //Scripts
    InputManager im;
    GoalSettingMenu gsm;
    TutorialGoalSettingMenu tgsm;
    SavePoints sp;
    PlayerMove pm;
    Arms arms;
    GetUserDataForSession gudfs;

    //UI Objects
    GameObject UIParent;
    GameObject gsmObject;
    GameObject gsmSmooth, gsmMission, gsmGoal, gsmTodo;
    GameObject placeAbleObjectCounter, placeAbleObjectCanvas;
    public GameObject playerForceCanvas;

    //Tutorial UI Objects
    GameObject tgsmObject;

    //bools
    public bool UIIsActive = false;
    public bool isGoalSettingActive = false;    
    public bool isTutorialGoalSettingActive = false;
    public bool isPlayerPlaceObjectActive = false;

    // Start is called before the first frame update
    void Start()
    {
        //Initiate scripts
        im = GameObject.Find("InputManager").GetComponentInChildren<InputManager>();
        arms = GameObject.Find("Player").GetComponentInChildren<Arms>();
        sp = GameObject.Find("Player").GetComponent<SavePoints>();        
        pm = GameObject.Find("Player").GetComponent<PlayerMove>();        
        /*gsm = GameObject.Find("Goal Setting").GetComponent<GoalSettingMenu>();        */
        /*gudfs = GameObject.Find("Goal Setting").GetComponentInChildren<GetUserDataForSession>();*/

        //Initiate objects
        UIParent = GameObject.Find("UI Objects");
        gsmObject = GameObject.Find("Goal Setting");
        /*
        gsmSmooth = GameObject.Find("SmoothGoal");
        gsmMission = GameObject.Find("Missions");
        gsmGoal = GameObject.Find("Goals");
        gsmTodo = GameObject.Find("Todos");
        placeAbleObjectCounter = GameObject.Find("PlaceableObjectsCounter");
        placeAbleObjectCanvas = GameObject.Find("PlaceableObjectsCanvas");
        */
        playerForceCanvas = GameObject.Find("PlayerForceCanvas");

        /*
        //Tutorial objects
        tgsmObject = GameObject.Find("GoalSettingTutorial");
        */

        //Get the player data
        /*gudfs.GetData();*/

        //Hide objects
        /*gsmObject.SetActive(false);
        tgsmObject.SetActive(false);*/
    }

    // Update is called once per frame
    void Update()
    {
        //If the player is on a save point and presses the goalsetting menu key
        /*if (Input.GetKeyDown(im.goalSettingMenu) && EventSystem.current.currentSelectedGameObject == null)
        {
            if (!UserSession.tutorial)
            {
                //If the goal setting menu is not active, activate it.
                if (!isGoalSettingActive)
                {
                    //Set menu active
                    gsmObject.SetActive(true);
                    gsmSmooth.SetActive(true);
                    *//*gsmMission.SetActive(true);
                    gsmGoal.SetActive(true);*//*
                    gsmTodo.SetActive(true);

                    UIIsActive = true;
                    isGoalSettingActive = true;
                }
                //If the goal setting menu is active, deactivate it.
                else
                {
                    //Set inactive
                    gsmObject.SetActive(false);
                    gsmSmooth.SetActive(false);
                    *//*gsmMission.SetActive(false);
                    gsmGoal.SetActive(false);*//*
                    gsmTodo.SetActive(false);
                    *//*tgsmObject.SetActive(false);*//*
                    isGoalSettingActive = false;
                    UIIsActive = false;
                }
            }            
            else
            {
                //If the tutorial goal setting menu is not active, activate it.
                if (!isTutorialGoalSettingActive)
                {
                    tgsmObject.SetActive(true);

                    UIIsActive = true;
                }
                //If the tutorial goal setting menu is active, deactivate it.
                else
                {
                    tgsmObject.SetActive(false);

                    UIIsActive = false;
                }
            }
        }     */

        //Allow for use of escape button
        /*if (Input.GetKeyDown(im.escape) && (isGoalSettingActive || isTutorialGoalSettingActive))
        {
            //Set inactive
            gsmObject.SetActive(false);
            gsmSmooth.SetActive(false);
            gsmMission.SetActive(false);
            gsmGoal.SetActive(false);
            gsmTodo.SetActive(false);

            tgsmObject.SetActive(false);

            isGoalSettingActive = false;
        }*/

        if (UIIsActive)
        {
            //Disable arms and player movement
            arms.enabled = false;
            pm.enabled = false;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (isGoalSettingActive)
            {
                sp.isOnSavePoint = true;
            }
        }
        else
        {
            //Lock Cursor again
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            //Enable arms and player movement
            arms.enabled = true;
            pm.enabled = true;
        }
    }

    private void LateUpdate()
    {
        
    }

    /// <summary>
    /// Sets parameters so that the player cannot interact with anything other than the ui.
    /// </summary>
    public void OpenUI()
    {
        UIIsActive = true;

        //Disable arms and player movement
        arms.enabled = false;
        pm.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    /// <summary>
    /// Does the opposite of the previous function
    /// </summary>
    public void CloseUi()
    {
        UIIsActive = false;

        //Lock Cursor again
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        //Enable arms and player movement
        arms.enabled = true;
        pm.enabled = true;
    }

    public void OpenFunctional()
    {       
        //Activate only functional part
        gsmObject.SetActive(true);

        //Deactivate the rest
        gsmSmooth.SetActive(false);
        gsmMission.SetActive(false);
        gsmGoal.SetActive(false);
        gsmTodo.SetActive(false);

        OpenUI();
    }

    public void CloseFunctional()
    {
        //Activate only functional part
        gsmObject.SetActive(false);

        //redundant deactivation of the rest
        gsmSmooth.SetActive(false);
        gsmMission.SetActive(false);
        gsmGoal.SetActive(false);
        gsmTodo.SetActive(false);

        CloseUi();
    }
}
                                                                                    