using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerPlaceObject : MonoBehaviour
{

    /// <summary>
    /// --------------------- OBSOLETE --------------------
    /// </summary>

    //Scripts
    PlayerMove pm;
    InputManager im;
    UIManager uim;
    SavePoints sp;
    GroundPlacementController gpc;

    //Text
    public TMP_Text missionText;
    public TMP_Text goalText;
    public TMP_Text todoText;

    //Assingables
    Vector3 playerPos;
    Vector3 objectPos;

    GameObject player;
    Camera playerCam;
    
    float placeableMissions = 3;
    float placeableGoals = 2;
    float placeableTodos = 1;
    float placeableObjects = 1;
    float placedObjects = 0;

    //Mission, goals and todos
    List<MissionObject> finishedMissions = new List<MissionObject>();
    List<GoalObjectWithRelations> finishedGoals = new List<GoalObjectWithRelations>();    
    List<TodoObjectWithRelations> finishedTodos = new List<TodoObjectWithRelations>();

    //Main Panel
    public GameObject mainPanel;
    public GameObject flagArea;
    public LayerMask flagAreaLayer;
    public RaycastHit hit;

    /// <summary>
    /// TODO:
    /// Check for amount of completed Missions, Goals and todo's and add them to list
    /// When a new Mission, Goal or Todo is finished add to list
    /// </summary>

    // Start is called before the first frame update
    void Start()
    {
        //Instantiate scripts
        pm = GetComponent<PlayerMove>();
        im = GetComponent<InputManager>();
        sp = GetComponent<SavePoints>();
        gpc = GetComponent<GroundPlacementController>();
        uim = GetComponent<UIManager>();

        //Text objects
        /*missionText = GameObject.Find("MissionText").GetComponent<TMP_Text>();
        goalText = GameObject.Find("GoalText").GetComponent<TMP_Text>();*/
        todoText = GameObject.Find("TodoText").GetComponent<TMP_Text>();

        //Player
        player = GameObject.Find("Player");
        playerCam = player.GetComponentInChildren<Camera>();

        //Main panel
        mainPanel = GameObject.Find("MainFlagPanel");
        flagArea = GameObject.Find("FlagArea");

        placeableObjects = 1;
        placeableGoals = 1;

        foreach (MissionObject m in UserSession.postedMissions)
        {
            placeableObjects += 1;
            placeableMissions += 1;

            //if m.done add to local list
        }
        foreach (GoalObjectWithRelations g in UserSession.postedGoals)
        {
            placeableObjects += 1;
            placeableGoals += 1;

            //if g.done add to local list
        }
        foreach (TodoObjectWithRelations t in UserSession.postedTodos)
        {
            placeableObjects += 1;
            placeableTodos += 1;

            //if t.done add to local list
        }

        mainPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {        
        /*if (Physics.Raycast(player.transform.position, playerCam.transform.forward, out hit, 5f, flagAreaLayer))
        {
            if (Input.GetKey(im.placeObject) && *//*pm.finished &&*//* !mainPanel.activeSelf)
            {
                flagArea.SetActive(false);

                /// <summary>
                /// TODO:
                /// Create new canvas for selection of Mission / Goal / Todo object to place
                /// </summary>            
                mainPanel.SetActive(true);
                uim.isPlayerPlaceObjectActive = true;
                uim.OpenUI();
            }
            else if (Input.GetKey(im.placeObject) && *//*pm.finished &&*//* mainPanel.activeSelf || Input.GetKey(im.escape))
            {
                /// <summary>
                /// TODO:
                /// Create new canvas for selection of Mission / Goal / Todo object to place
                /// </summary>            
                mainPanel.SetActive(false);
                uim.isPlayerPlaceObjectActive = false;
                uim.CloseUi();
            }
        }
*/
        //Set text amounts
        /*if (placeableMissions > 0 && missionText.isActiveAndEnabled)
            missionText.text = placeableMissions.ToString();

        if (placeableGoals > 0 && goalText.isActiveAndEnabled)
            goalText.text = placeableGoals.ToString();*/

        if (placeableTodos > 0 && todoText.isActiveAndEnabled)
            todoText.text = placeableTodos.ToString();

    }

    /// <summary>
    /// 
    /// </summary>
    /*public void PlaceMission()
    {
        Debug.Log("placing mission");

        PlaceObject("mission");
    }

    public void PlaceGoal()
    {
        Debug.Log("placing Goal");

        mainPanel.SetActive(false);       

        PlaceObject("goal");
    }*/

    public void PlaceTodo()
    {
        Debug.Log("placing todo");

        PlaceObject("todo");
    }

    /// <summary>
    /// Function to let the player place an object on a savepoint
    /// </summary>
    void PlaceObject(string type)
    {
        mainPanel.SetActive(false);
        /*uim.CloseUi();*/

        if (type == "mission")
        {
            Debug.Log("placing mission object");

            gpc.HandleNewObjectHotkey();
        }

        if (type == "goal")
        {
            Debug.Log("placing goal object");

            gpc.HandleNewObjectHotkey();
        }

        if (type == "todo")
        {
            Debug.Log("placing todo object");

            gpc.HandleNewObjectHotkey();
        }
    }

    public void SetCollider()
    {
        flagArea.SetActive(true);
    }
}
