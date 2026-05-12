using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class GoalSettingMenu : MonoBehaviour
{
    /// <summary>
    /// --------------------- OBSOLETE --------------------
    /// </summary>

    //Scripts
    GoalSettingMenu gm;
    DatabaseScript databaseScript;
    RegisterUserMission rum;
    RegisterUserGoal rug;
    RegisterUserTodo rut;
    InputManager im;

    //Objects
    public GameObject missionTogglePanel;
    public GameObject goalTogglePanel;
    public GameObject todoTogglePanel;

    GameObject missionCanvasObject;
    GameObject goalCanvasObject;
    public GameObject todoCanvasObject;

    MissionObject editMissionObject;
    GoalObjectWithRelations editGoalObject;
    TodoObjectWithRelations editTodoObject;

    //Lists
    List<Toggle> toggleList = new List<Toggle>();
    public List<GameObject> missionToggleList = new List<GameObject>();
    public List<GameObject> goalToggleList = new List<GameObject>();
    public List<GameObject> todoToggleList = new List<GameObject>();

    //Canvas
    public Canvas GoalSettingCanvas;

    //Masks
    public Mask missionCanvasMask;
    public Mask goalCanvasMask;
    public Mask todoCanvastMask;

    //Pop up windows
    public Transform missionPopUpWindow;
    public Transform editMissionPopUpWindow;
    public Transform goalPopUpWindow;
    public Transform editGoalPopUpWindow;
    public Transform todoPopUpWindow;
    public Transform editTodoPopUpWindow;

    //Panels
    /*Transform missionPanel;
    Transform goalPanel;
    Transform todoPanel;*/

    //Toggles
    public Toggle missionToggle;
    public Toggle goalToggle;
    public Toggle todoToggle;

    public RectTransform missionRect;
    public RectTransform goalRect;
    public RectTransform todoRect;

    //Buttons
    public Button createNewMissionButton;
    public Button createNewGoalButton;
    public Button createNewTodoButton;

    //Input Fields
    public TMP_InputField newMission;
    public TMP_InputField editMission;
    public TMP_InputField newGoal;
    public TMP_InputField editGoal;
    public TMP_InputField newTodo;
    public TMP_InputField editTodo;

    //Text
    public Text missionText;
    public bool missionStatus;
    public string newMissionText;
    public bool newMissionStatus;
    public Text editMissionText;
    public string editMissionTextString;
    public bool editMissionStatus;

    public Text goalText;
    public bool goalStatus;
    public string newGoalText;
    public bool newGoalStatus;
    public Text editGoalText;
    public string editGoalTextString;
    public bool editGoalStatus;

    public Text todoText;
    public bool todoStatus;
    public string newTodoText;
    public bool newTodoStatus;
    public Text editTodoText;
    public string editTodoTextString;
    public bool editTodoStatus;

    //Dropdowns
    public GameObject missionDropdownObject;    
    public TMP_Dropdown missionDropdown;
    public GameObject editMissionDropdownObject;
    public TMP_Dropdown editMissionDropdown;

    public GameObject goalDropdownObject;
    public TMP_Dropdown goalDropDown;
    public GameObject editGoalDropdownObject;
    public TMP_Dropdown editGoalDropDown;

    //float
    float toggleFloat = 0;
    float missionToggleFloat = 0;
    float goalToggleFloat = 0;
    float todoToggleFloat = 0;
    float dropDownFloat = 0;    

    //string
    string selectedGoal;
    string selectedTodo;

    //int
    int moYPosition = 150;
    int goYPosition = 150;
    int toYPosition = 150;
    int posUpdateInt = 135;

    //bool
    bool loadedData = false;
    public bool active = false;
    public bool typing = false;

    private void Start()
    {
        //Setup scripts
        gm = GetComponent<GoalSettingMenu>();
        databaseScript = GetComponent<DatabaseScript>();
        rum = GetComponent<RegisterUserMission>();
        rug = GetComponent<RegisterUserGoal>();
        rut = GetComponent<RegisterUserTodo>();
        im = GameObject.Find("Player").GetComponentInChildren<InputManager>();

        //Setup GameObjects to duplicate and hide them
        missionTogglePanel = GameObject.Find("missionTogglePanel");
        missionTogglePanel.SetActive(false);

        goalTogglePanel = GameObject.Find("goalTogglePanel");
        goalTogglePanel.SetActive(false);

        todoTogglePanel = GameObject.Find("todoTogglePanel");
        todoTogglePanel.SetActive(false);

        //Setup Dropdowns
        missionDropdownObject = GameObject.Find("MissionDropdown");
        missionDropdown = missionDropdownObject.GetComponentInChildren<TMP_Dropdown>();

        editMissionDropdownObject = GameObject.Find("EditMissionDropdown");
        editMissionDropdown = editMissionDropdownObject.GetComponentInChildren<TMP_Dropdown>();

        goalDropdownObject = GameObject.Find("GoalDropdown");
        goalDropDown = goalDropdownObject.GetComponentInChildren<TMP_Dropdown>();

        editGoalDropdownObject = GameObject.Find("EditGoalDropdown");
        editGoalDropDown = editGoalDropdownObject.GetComponentInChildren<TMP_Dropdown>();

        //Setup scroll views
        missionCanvasObject = GameObject.Find("MissionContent");
        goalCanvasObject = GameObject.Find("GoalContent");
        todoCanvasObject = GameObject.Find("TodoContent");

        //Create lists of menu items
        IdentifyCanvasses();        
        IdentifyButtons();
        IdentifyToggleText();
    }

    private void FixedUpdate()
    {
        if (UserSession.gotMissions && !loadedData)
        {
            loadedData = true;

            //Check wether scrollviews need to be bigger
            CheckScrollView();

            //Check which toggles need to be added to the scrollview
            IdentifyToggles();
        }

        if (gm.isActiveAndEnabled)
            active = true;
        else
            active = false;
    }

    /// <summary>
    /// Check wether the number of missions, goals and todos exceed 4.
    /// If so, make the scrollview larger.
    /// </summary>
    private void CheckScrollView()
    {
        int missionCount = UserSession.postedMissions.Count;
        int goalCount = UserSession.postedGoals.Count;
        int todoCount = UserSession.postedTodos.Count;        

        if (missionCount > 4)
        {
            int tempCount = missionCount - 4;
            int heightDifference = 100;

            RectTransform missionContentTransform = missionCanvasObject.GetComponent<RectTransform>();
            missionContentTransform.sizeDelta = new Vector2(0, 100 + (tempCount * heightDifference));
        }

        if (goalCount > 4)
        {
            int tempCount = missionCount - 4;
            int heightDifference = 100;

            RectTransform goalContentTransform = goalCanvasObject.GetComponent<RectTransform>();
            goalContentTransform.sizeDelta = new Vector2(0, 100 + (tempCount * heightDifference));

        }

        if (todoCount > 4)
        {
            int tempCount = missionCount - 4;
            int heightDifference = 100;

            RectTransform todoContentTransform = todoCanvasObject.GetComponent<RectTransform>();
            todoContentTransform.sizeDelta = new Vector2(0, 100 + (tempCount * heightDifference));

        }
    }

    /// <summary>
    /// Create the different toggles and add them to a specific list
    /// </summary>
    private void IdentifyToggles()
    {
        Debug.Log("Toggles");

        foreach (MissionObject mo in UserSession.postedMissions)
        {
            if (!mo.finished)
            {
                //Duplicate panel and position it
                GameObject missionPanel = GameObject.Instantiate(missionTogglePanel);
                missionPanel.name = mo.id.ToString();
                missionPanel.tag = "mission";
                missionPanel.transform.position = new Vector3(
                    missionTogglePanel.transform.position.x,
                    missionTogglePanel.transform.position.y - moYPosition,
                    0);

                missionPanel.transform.SetParent(missionCanvasObject.transform);

                //Set mission text
                TMP_Text missionPanelText = missionPanel.GetComponentInChildren<TMP_Text>();
                missionPanelText.text = mo.text;

                //Set toggle to false
                missionToggle = missionPanel.GetComponentInChildren<Image>().GetComponentInChildren<Toggle>();
                missionToggle.isOn = false;

                //Add mission to list
                missionToggleList.Add(missionPanel);

                //Add event listener
                //missionToggle.onValueChanged.AddListener(OnMissionValueChanged);

                //Add script to change color on hover and activate the missionPanel
                /*missionPanel.gameObject.AddComponent<OnMouseOverColor>();*/
                missionPanel.gameObject.AddComponent<MissionToggles>();
                missionPanel.SetActive(true);

                //Transform the localscale of the mission to adjust for climbing scene
                missionPanel.transform.localScale = new Vector3(1.5f, .4f, 2.23f);

                //Update Y position for next panel
                moYPosition += posUpdateInt;
            }
           else
            {
                //Duplicate panel and position it
                GameObject missionPanel = GameObject.Instantiate(missionTogglePanel);
                missionPanel.name = mo.id.ToString();
                missionPanel.tag = "mission";
                missionPanel.transform.position = new Vector3(
                    missionTogglePanel.transform.position.x,
                    missionTogglePanel.transform.position.y - moYPosition,
                    0);

                missionPanel.transform.SetParent(missionCanvasObject.transform);

                //Set mission text
                TMP_Text missionPanelText = missionPanel.GetComponentInChildren<TMP_Text>();
                missionPanelText.text = mo.text;

                //Set toggle to false
                missionToggle = missionPanel.GetComponentInChildren<Image>().GetComponentInChildren<Toggle>();
                missionToggle.isOn = true;

                //Add mission to list
                missionToggleList.Add(missionPanel);

                //Add event listener
                //missionToggle.onValueChanged.AddListener(OnMissionValueChanged);

                //Add script to change color on hover and activate the missionPanel
                /*missionPanel.gameObject.AddComponent<OnMouseOverColor>();*/
                missionPanel.gameObject.AddComponent<MissionToggles>();
                missionPanel.SetActive(true);

                //Transform the localscale of the mission to adjust for climbing scene
                missionPanel.transform.localScale = new Vector3(1.5f, .4f, 2.23f);

                //Update Y position for next panel
                moYPosition += posUpdateInt;
            } 
        }                          
    }

    //Generate goals per selected mission
    public void GenerateGoalsForSelectedMission(RectTransform rt)
    {
        missionRect = rt;

        //Remove previous goals
        foreach (GameObject go in GameObject.FindGameObjectsWithTag("goal"))
        {
            Destroy(go);
        }

        //Remove previous todos
        foreach (GameObject to in GameObject.FindGameObjectsWithTag("todo"))
        {
            Destroy(to);
        }

        //Reset position
        goYPosition = 150;
        
        //Create goals
        foreach (GoalObjectWithRelations go in UserSession.postedGoals)
        {
            if (go.mission.id.ToString() == rt.name)
            {
                if (!go.finished)
                {
                    //Duplicate panel and position it
                    GameObject goalPanel = GameObject.Instantiate(goalTogglePanel);
                    goalPanel.tag = "goal";
                    goalPanel.name = go.id.ToString();
                    goalPanel.transform.position = new Vector3(
                        goalTogglePanel.transform.position.x,
                        goalTogglePanel.transform.position.y - goYPosition,
                        0);

                    goalPanel.transform.SetParent(goalCanvasObject.transform);

                    //Set goal text
                    TMP_Text goalPanelText = goalPanel.GetComponentInChildren<TMP_Text>();
                    goalPanelText.text = go.text;

                    //Set goal toggle
                    goalToggle = goalPanel.GetComponentInChildren<Image>().GetComponentInChildren<Toggle>();
                    goalToggle.isOn = false;

                    //Add goal to list
                    goalToggleList.Add(goalPanel);

                    //Add event listener
                    //goalToggle.onValueChanged.AddListener(OnGoalValueChanged);

                    //Add script to change color on hover and activate the goalPanel
                    goalPanel.gameObject.AddComponent<OnMouseOverColor>();
                    goalPanel.gameObject.AddComponent<GoalToggles>();
                    goalPanel.SetActive(true);

                    //Transform the localscale of the goal to adjust for climbing scene
                    goalPanel.transform.localScale = new Vector3(1.5f, .4f, 2.23f);

                    //Update Y position for next panel
                    goYPosition += posUpdateInt;
                }
                else
                {
                    //Duplicate panel and position it
                    GameObject goalPanel = GameObject.Instantiate(goalTogglePanel);
                    goalPanel.tag = "goal";
                    goalPanel.name = go.id.ToString();
                    goalPanel.transform.position = new Vector3(
                        goalTogglePanel.transform.position.x,
                        goalTogglePanel.transform.position.y - goYPosition,
                        0);

                    goalPanel.transform.SetParent(goalCanvasObject.transform);

                    //Set goal text
                    TMP_Text goalPanelText = goalPanel.GetComponentInChildren<TMP_Text>();
                    goalPanelText.text = go.text;

                    //Set goal toggle
                    goalToggle = goalPanel.GetComponentInChildren<Image>().GetComponentInChildren<Toggle>();
                    goalToggle.isOn = true;

                    //Add goal to list
                    goalToggleList.Add(goalPanel);

                    //Add event listener
                    //goalToggle.onValueChanged.AddListener(OnGoalValueChanged);

                    //Add script to change color on hover and activate the goalPanel
                    goalPanel.gameObject.AddComponent<OnMouseOverColor>();
                    goalPanel.gameObject.AddComponent<GoalToggles>();
                    goalPanel.SetActive(true);

                    //Transform the localscale of the goal to adjust for climbing scene
                    goalPanel.transform.localScale = new Vector3(1.5f, .4f, 2.23f);

                    //Update Y position for next panel
                    goYPosition += posUpdateInt;
                }
            }                
        }
    }

    //Generate Todos per selected goal
    public void GenerateTodosForSelectedGoal(RectTransform rt)
    {
        goalRect = rt;

        //Remove previous todos
        foreach (GameObject go in GameObject.FindGameObjectsWithTag("todo"))
        {
            Destroy(go);
        }

        //Reset positioning
        toYPosition = 150;

        //Create todos
        foreach (TodoObjectWithRelations to in UserSession.postedTodos)
        {
            if (to.goal.id.ToString() == rt.name)
            {
                if (!to.finished)
                {
                    //Duplicate panel and position it
                    GameObject todoPanel = GameObject.Instantiate(todoTogglePanel);
                    todoPanel.tag = "todo";
                    todoPanel.name = to.id.ToString();
                    todoPanel.transform.position = new Vector3(
                        todoTogglePanel.transform.position.x,
                        todoTogglePanel.transform.position.y - toYPosition,
                        0);

                    todoPanel.transform.SetParent(todoCanvasObject.transform);

                    //Set todo text
                    TMP_Text todoPanelText = todoPanel.GetComponentInChildren<TMP_Text>();
                    todoPanelText.text = to.text;

                    //Set todo toggle
                    todoToggle = todoPanel.GetComponentInChildren<Image>().GetComponentInChildren<Toggle>();
                    todoToggle.isOn = false;

                    //Add todo to list
                    todoToggleList.Add(todoPanel);

                    //Add event listener
                    //todoToggle.onValueChanged.AddListener(OnTodoValueChanged);

                    //Add script to change color on hover and activate the todoPanel
                    todoPanel.gameObject.AddComponent<OnMouseOverColor>();
                    todoPanel.gameObject.AddComponent<TodoToggles>();
                    todoPanel.SetActive(true);

                    //Transform the localscale of the todo to adjust for climbing scene
                    todoPanel.transform.localScale = new Vector3(1.5f, .4f, 2.23f);

                    //Update Y position for next panel
                    toYPosition += posUpdateInt;
                }
                else
                {
                    //Duplicate panel and position it
                    GameObject todoPanel = GameObject.Instantiate(todoTogglePanel);
                    todoPanel.tag = "todo";
                    todoPanel.name = to.id.ToString();
                    todoPanel.transform.position = new Vector3(
                        todoTogglePanel.transform.position.x,
                        todoTogglePanel.transform.position.y - toYPosition,
                        0);

                    todoPanel.transform.SetParent(todoCanvasObject.transform);

                    //Set todo text
                    TMP_Text todoPanelText = todoPanel.GetComponentInChildren<TMP_Text>();
                    todoPanelText.text = to.text;

                    //Set todo toggle
                    todoToggle = todoPanel.GetComponentInChildren<Image>().GetComponentInChildren<Toggle>();
                    todoToggle.isOn = true;

                    //Add todo to list
                    todoToggleList.Add(todoPanel);

                    //Add event listener
                    //todoToggle.onValueChanged.AddListener(OnTodoValueChanged);

                    //Add script to change color on hover and activate the todoPanel
                    todoPanel.gameObject.AddComponent<OnMouseOverColor>();
                    todoPanel.gameObject.AddComponent<TodoToggles>();
                    todoPanel.SetActive(true);

                    //Transform the localscale of the todo to adjust for climbing scene
                    todoPanel.transform.localScale = new Vector3(1.5f, .4f, 2.23f);

                    //Update Y position for next panel
                    toYPosition += posUpdateInt;
                }
            }                
        }
    }

    public void CreateNewMissionToggle(MissionObject mo)
    {
        //Duplicate panel and position it
        GameObject missionPanel = GameObject.Instantiate(missionTogglePanel);
        missionPanel.name = mo.id.ToString();
        missionPanel.tag = "mission";
        missionPanel.transform.position = new Vector3(
            missionTogglePanel.transform.position.x,
            missionTogglePanel.transform.position.y - moYPosition,
            0);

        missionPanel.transform.SetParent(missionCanvasObject.transform);

        //Set new mission text
        TMP_Text missionPanelText = missionPanel.GetComponentInChildren<TMP_Text>();
        missionPanelText.text = mo.text;

        //Set toggle to false
        missionToggle = missionPanel.GetComponentInChildren<Image>().GetComponentInChildren<Toggle>();
        missionToggle.isOn = mo.finished;

        //Add new mission to list
        missionToggleList.Add(missionPanel);

        //Add script to change color on hover and activate the missionPanel
        missionPanel.gameObject.AddComponent<OnMouseOverColor>();
        missionPanel.gameObject.AddComponent<MissionToggles>();
        missionPanel.SetActive(true);

        //Transform the localscale of the mission to adjust for climbing scene
        missionPanel.transform.localScale = new Vector3(1.5f, .4f, 2.23f);

        //Update Y position for next panel
        moYPosition += posUpdateInt;

        CheckScrollView();
    }

    public void CreateNewGoalToggle(GoalObjectWithRelations go)
    {
        //Duplicate panel and position it
        GameObject goalPanel = GameObject.Instantiate(goalTogglePanel);
        goalPanel.name = go.id.ToString();
        goalPanel.tag = "goal";
        goalPanel.transform.position = new Vector3(
            goalTogglePanel.transform.position.x,
            goalTogglePanel.transform.position.y - goYPosition,
            0);

        goalPanel.transform.SetParent(goalCanvasObject.transform);

        //Set new goal text
        TMP_Text goalPanelText = goalPanel.GetComponentInChildren<TMP_Text>();
        goalPanelText.text = go.text;

        //Set toggle to false
        goalToggle = goalPanel.GetComponentInChildren<Image>().GetComponentInChildren<Toggle>();
        goalToggle.isOn = go.finished;

        //Add new goal to list
        goalToggleList.Add(goalPanel);

        //Add script to change color on hover and activate the goalPanel
        goalPanel.gameObject.AddComponent<OnMouseOverColor>();
        goalPanel.gameObject.AddComponent<GoalToggles>();
        goalPanel.SetActive(true);

        //Transform the localscale of the mission to adjust for climbing scene
        goalPanel.transform.localScale = new Vector3(1.5f, .4f, 2.23f);

        //Update Y position for next panel
        goYPosition += posUpdateInt;

        CheckScrollView();
    }

    public void CreateNewTodoToggle(TodoObjectWithRelations to)
    {
        //Duplicate panel and position it
        GameObject todoPanel = GameObject.Instantiate(todoTogglePanel);
        todoPanel.name = to.id.ToString();
        todoPanel.tag = "todo";
        todoPanel.transform.position = new Vector3(
            todoTogglePanel.transform.position.x,
            todoTogglePanel.transform.position.y - toYPosition,
            0);

        todoPanel.transform.SetParent(todoCanvasObject.transform);

        //Set new todo text
        TMP_Text todoPanelText = todoPanel.GetComponentInChildren<TMP_Text>();
        todoPanelText.text = to.text;

        //Set toggle to false
        todoToggle = todoPanel.GetComponentInChildren<Image>().GetComponentInChildren<Toggle>();
        todoToggle.isOn = to.finished;

        //Add new todo to list
        todoToggleList.Add(todoPanel);

        //Add script to change color on hover and activate the todoPanel
        todoPanel.gameObject.AddComponent<OnMouseOverColor>();
        todoPanel.gameObject.AddComponent<TodoToggles>();
        todoPanel.SetActive(true);

        //Transform the localscale of the mission to adjust for climbing scene
        todoPanel.transform.localScale = new Vector3(1.5f, .4f, 2.23f);

        //Update Y position for next panel
        toYPosition += posUpdateInt;

        CheckScrollView();
    }

    private void IdentifyButtons()
    {
        foreach (Button b in GetComponentsInChildren<Button>())
        {
            if (b.gameObject.name == "CreateNewMissionButton")
            {
                createNewMissionButton = b;

                createNewMissionButton.onClick.AddListener(NewMissionPopUp);
            }
            if (b.gameObject.name == "CreateNewGoalButton")
            {
                createNewGoalButton = b;
                createNewGoalButton.onClick.AddListener(NewGoalPopUp);
            }
            if (b.gameObject.name == "CreateNewTodoButton")
            {
                createNewTodoButton = b;
            }
        }
    }

    //Identify and store toggle text
    private void IdentifyToggleText()
    {
    }

    private void IdentifyCanvasses()
    {
        foreach (Transform c in GetComponentsInChildren<Transform>())
        {
            //ADD POP UPS
            if (c.gameObject.name == "MissionPopUpWindow")
            {
                missionPopUpWindow = c;

                missionPopUpWindow.gameObject.SetActive(false);
            }
            if (c.gameObject.name == "GoalPopUpWindow")
            {
                goalPopUpWindow = c;
                rug.createGoalPopupWindow = c.gameObject;                
            }
            if (c.gameObject.name == "TodoPopUpWindow")
            {
                todoPopUpWindow = c;
                rut.createTodoPopupWindow = c.gameObject;
            }

            //EDIT POP UPS
            if (c.gameObject.name == "EditMissionPopUpWindow")
            {
                editMissionPopUpWindow = c;

                editMissionPopUpWindow.gameObject.SetActive(false);
            }
            if (c.gameObject.name == "EditGoalPopUpWindow")
            {
                editGoalPopUpWindow = c;
                
                rug.editGoalPopupWindow = c.gameObject;
                editGoalPopUpWindow.gameObject.SetActive(false);
            }
            if (c.gameObject.name == "EditTodoPopUpWindow")
            {
                editTodoPopUpWindow = c;
                
                rut.editTodoPopupWindow = c.gameObject;
                editTodoPopUpWindow.gameObject.SetActive(false);
            }
        }
    }

    /// <summary>
    /// Three functions to open their respective pop up window
    /// In these pop ups the player will be able to add a new Mission/Goal/Todo
    /// </summary>
    public void NewMissionPopUp()
    {
        Debug.Log("popping up");

        missionPopUpWindow.gameObject.SetActive(true);
        newMission = missionPopUpWindow.GetComponentInChildren<TMP_InputField>();
    }

    public void NewGoalPopUp()
    {
        Debug.Log("popping up");        

        rug.createGoalPopupWindow.SetActive(true);

        missionDropdown = rug.createGoalPopupWindow.GetComponentInChildren<TMP_Dropdown>();
        newGoal = rug.createGoalPopupWindow.GetComponentInChildren<TMP_InputField>();
    }

    public void NewTodoPopUp()
    {
        Debug.Log("popping up");

        rut.createTodoPopupWindow.SetActive(true);

        goalDropDown = rut.createTodoPopupWindow.GetComponentInChildren<TMP_Dropdown>();
        newTodo = rut.createTodoPopupWindow.GetComponentInChildren<TMP_InputField>();
    }


    /// <summary>
    /// Three functions to save their respective pop up window inputfield to their respective database table
    /// </summary>
    public void saveMission()
    {
        newMissionText = newMission.text;
        newMissionStatus = false;
        Debug.Log(newMissionText);

        rum.GetUserCreatedMission(newMissionText, newMissionStatus);

        closeMissionPopUp();
    }

    public void saveGoal()
    {
        newGoalText = newGoal.text;
        newGoalStatus = false;

        int missionId = UserSession.postedMissions[missionDropdown.value].id;
        string missionText = UserSession.postedMissions[missionDropdown.value].text;
        bool missionStatus = UserSession.postedMissions[missionDropdown.value].finished;
        rug.missionId = missionId;
        rug.missionText = missionText;
        rug.missionStatus = missionStatus;

        rug.GetUserCreatedGoal(newGoalText, newGoalStatus);

        closeGoalPopUp();
    }

    public void saveTodo()
    {
        newTodoText = newTodo.text;
        newTodoStatus = false;

        /*int goalId = UserSession.postedGoals[goalDropDown.value].id;
        string goalText = UserSession.postedGoals[goalDropDown.value].text;
        bool goalStatus = UserSession.postedGoals[goalDropDown.value].finished;

        rut.goalId = goalId;
        rut.goalText = goalText;
        rut.goalStatus = goalStatus;*/

        rut.GetUserCreatedTodo(newTodoText, newTodoStatus);

        

        closeTodoPopUp();
    }


    /// <summary>
    /// Three functions to close their respective pop up window after save.
    /// </summary>
    public void closeMissionPopUp()
    {
        missionPopUpWindow.gameObject.SetActive(false);
    }

    public void closeGoalPopUp()
    {
        rug.createGoalPopupWindow.gameObject.SetActive(false);
    }

    public void closeTodoPopUp()
    {
        /*rut.createTodoPopupWindow.gameObject.SetActive(false);*/
        rut.ClosePopUps();
    }

    /// <summary>
    /// Three functions to open their respective toggle's pop up window.
    /// </summary>
    public void EditMissionPopUp()
    {
        editMissionPopUpWindow.gameObject.SetActive(true);
        editMission = editMissionPopUpWindow.GetComponentInChildren<TMP_InputField>();

        OnMouseOverColor temp = EventSystem.current.currentSelectedGameObject.GetComponentInParent<OnMouseOverColor>();
        string panelId = temp.GetComponent<Transform>().name;

        foreach (MissionObject mo in UserSession.postedMissions)
        {
            if (mo.id.ToString() == panelId)
            {
                editMission.text = mo.text;

                editMissionObject = mo;
            }
        }
    }

    public void EditGoalPopUp()
    {
        //Setup components
        editGoalPopUpWindow.gameObject.SetActive(true);
        editGoal = editGoalPopUpWindow.GetComponentInChildren<TMP_InputField>();

        editMissionDropdown.ClearOptions();        

        //Fill the dropdown
        foreach (MissionObject mo in UserSession.postedMissions)
        {
            editMissionDropdown.options.Add(new TMP_Dropdown.OptionData() { text = mo.text });            
        }        

        OnMouseOverColor temp = EventSystem.current.currentSelectedGameObject.GetComponentInParent<OnMouseOverColor>();
        string panelId = temp.GetComponent<Transform>().name;

        foreach (GoalObjectWithRelations go in UserSession.postedGoals)
        {
            if (go.id.ToString() == panelId)
            {
                //Set the selected goal to this item
                selectedGoal = panelId;

                //Set inputfield text to mission text
                editGoal.text = go.text;
                editGoalObject = go;

                MissionObject dropDownMission = new MissionObject();

                dropDownMission = go.mission;                
                
                /*JsonUtility.FromJsonOverwrite(goMission, dropDownMission);*/

                int missionId = dropDownMission.id;

                editMissionDropdown.value = missionId;

                editMissionDropdown.RefreshShownValue();
            }
        }
    }

    public void EditTodoPopUp()
    {
        //Setup components
        editTodoPopUpWindow.gameObject.SetActive(true);
        editTodo = editTodoPopUpWindow.GetComponentInChildren<TMP_InputField>();

        editGoalDropDown.ClearOptions();

        //Fill the dropdown
        foreach (GoalObjectWithRelations go in UserSession.postedGoals)
        {
            Debug.Log(go);
            editGoalDropDown.options.Add(new TMP_Dropdown.OptionData() { text = go.text });
        }

        OnMouseOverColor temp = EventSystem.current.currentSelectedGameObject.GetComponentInParent<OnMouseOverColor>();
        string panelId = temp.GetComponent<Transform>().name;

        foreach (TodoObjectWithRelations to in UserSession.postedTodos)
        {
            if (to.id.ToString() == panelId)
            {
                //Set the selected todo to this item
                selectedTodo = panelId;

                //Set inputfield text to todo text
                editTodo.text = to.text;
                editTodoObject = to;

                //Setup dropdown
                GoalObjectWithoutRelations dropDownGoal = new GoalObjectWithoutRelations();
                dropDownGoal = to.goal;

                int goalId = dropDownGoal.id;
                editGoalDropDown.value = goalId;
                editGoalDropDown.RefreshShownValue();
            }
        }
    }

    /// <summary>
    /// Three functions to save their respective editted objects
    /// </summary>
    public void SaveMissionEdit()
    {
        Debug.Log("Saving mission...");

        editMissionTextString = editMission.text;

        Debug.Log("Mission Text: " + editMissionTextString);

        SmoothGoalObjectWithoutRelation sgo = new SmoothGoalObjectWithoutRelation()
        {
            id = UserSession.smoothGoalId,
            text = UserSession.sgText
        };

        string jsonSGO = JsonUtility.ToJson(sgo);

        //Format the json so API will accept
        for (int i = 0; i < jsonSGO.ToString().Length; i++)
        {
            jsonSGO = jsonSGO.Replace("\\", "");
            jsonSGO = jsonSGO.Replace("\"{", "{");
            jsonSGO = jsonSGO.Replace("\"{\"", "{");
            jsonSGO = jsonSGO.Replace("\"}\"", "\"}");
        }


        MissionObject mo = new MissionObject()
        {
            id = editMissionObject.id,
            text = editMissionTextString,
            finished = editMissionObject.finished,
            smoothgoal = jsonSGO
        };

        string json = JsonUtility.ToJson(mo);

        //Format the json so API will accept
        for (int i = 0; i < json.ToString().Length; i++)
        {
            json = json.Replace("\\", "");
            json = json.Replace("\"{", "{");
            json = json.Replace("\"{\"", "{");
            json = json.Replace("}\",", "},");
            json = json.Replace("\"}\"", "\"}");
        }

        //Send to databasescript
        databaseScript.PatchMission(mo.id, json);

        //Update UserSession list
        foreach (MissionObject mission in UserSession.postedMissions)
        {
            if (mission.id == editMissionObject.id)
            {
                mission.text = editMissionTextString;

                GameObject missionPanel = GameObject.Find(mission.id.ToString());

                TMP_Text missionPanelText = missionPanel.GetComponentInChildren<TMP_Text>();
                missionPanelText.text = mission.text;
            }
        }

        CloseEditMissionPopUp();
    }

    public void SaveGoalEdit()
    {
        editGoalTextString = editGoal.text;

        SmoothGoalObjectWithoutRelation sgo = new SmoothGoalObjectWithoutRelation()
        {
            id = UserSession.smoothGoalId,
            text = UserSession.sgText
        };

        string jsonSGO = JsonUtility.ToJson(sgo);

        //Format the json so API will accept
        for (int i = 0; i < jsonSGO.ToString().Length; i++)
        {
            jsonSGO = jsonSGO.Replace("\\", "");
            jsonSGO = jsonSGO.Replace("\"{", "{");
            jsonSGO = jsonSGO.Replace("\"{\"", "{");
            jsonSGO = jsonSGO.Replace("\"}\"", "\"}");
        }

        //SmoothGoalObject sgo = new SmoothGoalObject();
        MissionObject mo = new MissionObject();

        foreach (GoalObjectWithRelations goal in UserSession.postedGoals)
        {
            if (goal.id.ToString() == selectedGoal)
            {
                //Mission
                mo.id = goal.mission.id;
                mo.text = goal.mission.text;
                mo.finished = goal.mission.finished;
                mo.smoothgoal = jsonSGO;
            }
        }
        string jsonMO = JsonUtility.ToJson(mo);

        Debug.Log("mo: " + jsonMO);

        GoalObjectWithRelations go = new GoalObjectWithRelations()
        {
            id = editGoalObject.id,
            text = editGoalTextString,
            finished = editGoalObject.finished,
            mission = mo
        };
        
        string jsonGO = JsonUtility.ToJson(go);

        //Format the json so API will accept
        for (int i = 0; i < jsonGO.ToString().Length; i++)
        {
            jsonGO = jsonGO.Replace("\\", "");
            jsonGO = jsonGO.Replace("\"{", "{");
            jsonGO = jsonGO.Replace("\"{\"", "{");
            jsonGO = jsonGO.Replace("}\",", "},");
            jsonGO = jsonGO.Replace("\"}\"", "\"}");
        }

        //Send to databasescript
        databaseScript.PatchGoal(go.id, jsonGO);

        //Update UserSession list
        foreach (GoalObjectWithRelations goal in UserSession.postedGoals)
        {
            if (goal.id.ToString() == selectedGoal)
            {
                goal.text = editGoalTextString;

                GameObject goalPanel = GameObject.Find(goal.id.ToString());

                TMP_Text goalPanelText = goalPanel.GetComponentInChildren<TMP_Text>();
                goalPanelText.text = goal.text;
            }
        }

        CloseEditGoalPopUp();
    }

    public void SaveTodoEdit()
    {
        //Smooth-goal
        SmoothGoalObjectWithoutRelation sgo = new SmoothGoalObjectWithoutRelation()
        {
            id = UserSession.smoothGoalId,
            text = UserSession.sgText
        };

        string jsonSGO = JsonUtility.ToJson(sgo);

        //Format the json so API will accept
        for (int i = 0; i < jsonSGO.ToString().Length; i++)
        {
            jsonSGO = jsonSGO.Replace("\\", "");
            jsonSGO = jsonSGO.Replace("\"{", "{");
            jsonSGO = jsonSGO.Replace("\"{\"", "{");
            jsonSGO = jsonSGO.Replace("\"}\"", "\"}");
        }

        editTodoTextString = editTodo.text;

        MissionObject mo = new MissionObject();
        GoalObjectWithoutRelations go = new GoalObjectWithoutRelations();        

        foreach (TodoObjectWithRelations todo in UserSession.postedTodos)
        {
            if (todo.id.ToString() == selectedTodo)
            {
                //Mission object
                foreach (GoalObjectWithRelations goal in UserSession.postedGoals)
                {
                    if (goal.id == todo.goal.id)
                    {
                        mo.id = goal.mission.id;
                        mo.text = goal.mission.text;
                        mo.finished = goal.mission.finished;
                        mo.smoothgoal = jsonSGO;
                    }
                 }

                string jsonMO = JsonUtility.ToJson(mo);

                //Format the json so API will accept
                for (int i = 0; i < jsonMO.ToString().Length; i++)
                {
                    jsonMO = jsonMO.Replace("\\", "");
                    jsonMO = jsonMO.Replace("\"{", "{");
                    jsonMO = jsonMO.Replace("\"{\"", "{");
                    jsonMO = jsonMO.Replace("\"}\"", "\"}");
                }

                //Goal object
                go.id = todo.goal.id;
                go.text = todo.goal.text;
                go.finished = todo.goal.finished;
                go.mission = jsonMO;
            }
        }

        TodoObjectWithRelations to = new TodoObjectWithRelations()
        {
            id = editTodoObject.id,
            text = editTodoTextString,
            goal = go
        };

        string jsonTO = JsonUtility.ToJson(to);

        //Format the json so API will accept
        for (int i = 0; i < jsonTO.ToString().Length; i++)
        {
            jsonTO = jsonTO.Replace("\\", "");
            jsonTO = jsonTO.Replace("\"{", "{");
            jsonTO = jsonTO.Replace("\"{\"", "{");
            jsonTO = jsonTO.Replace("\"}\"", "\"}");
            jsonTO = jsonTO.Replace("}\",", "},");
        }

        //Send to databasescript
        databaseScript.PatchTodo(to.id, jsonTO);

        //Set up temp gameobject
        GameObject tempTodo;

        //Update UserSession list and Menu UI
        foreach (TodoObjectWithRelations todo in UserSession.postedTodos)
        {
            if (todo.id.ToString() == selectedTodo)
            {
                todo.text = editTodoTextString;

                foreach (GameObject todoPanel in todoToggleList)
                {
                    if (todoPanel.name == todo.id.ToString())
                    {
                        tempTodo = todoPanel;

                        TMP_Text todoPanelText = tempTodo.GetComponentInChildren<TMP_Text>();
                        todoPanelText.text = todo.text;
                    }
                }                
            }
        }

        CloseEditTodoPopUp();
    }

    /// <summary>
    /// Three functions to close their respective toggle's pop up window
    /// </summary>
    public void CloseEditMissionPopUp()
    {
        editMissionPopUpWindow.gameObject.SetActive(false);
        editMissionObject = null;
    }

    public void CloseEditGoalPopUp()
    {
        editGoalPopUpWindow.gameObject.SetActive(false);
    }

    public void CloseEditTodoPopUp()
    {
        editTodoPopUpWindow.gameObject.SetActive(false);
    }


    ///<summary>
    ///Text input updates
    ///</summary>
    public void updateEditMissionText()
    {
        string temp = editMission.text;        
        editMission.text = temp;
    }

    public void updateEditGoalText()
    {
        editGoal.text = editGoal.text;
    }

    public void updateEditTodoText()
    {
        editTodo.text = editTodo.text;
    }

    /// <summary>
    /// Delete selected mission
    /// </summary>
    public void DeleteMission()
    {
        OnMouseOverColor temp = EventSystem.current.currentSelectedGameObject.GetComponentInParent<OnMouseOverColor>();
        Transform panel = temp.GetComponent<Transform>();
        string panelId = temp.GetComponent<Transform>().name;        

        foreach (MissionObject mo in UserSession.postedMissions)
        {
            if (mo.id.ToString() == panelId)
            {
                databaseScript.DeleteMission(mo.id);

                panel.gameObject.SetActive(false);
            }
        }
    }

    /// <summary>
    /// Delete selected goal
    /// </summary>
    public void DeleteGoal()
    {
        OnMouseOverColor temp = EventSystem.current.currentSelectedGameObject.GetComponentInParent<OnMouseOverColor>();
        Transform panel = temp.GetComponent<Transform>();
        string panelId = temp.GetComponent<Transform>().name;

        foreach (GoalObjectWithRelations go in UserSession.postedGoals)
        {
            if (go.id.ToString() == panelId)
            {
                databaseScript.DeleteGoal(go.id);

                panel.gameObject.SetActive(false);
            }
        }
    }

    /// <summary>
    /// Delete selected todo
    /// </summary>
    public void DeleteTodo()
    {
        OnMouseOverColor temp = EventSystem.current.currentSelectedGameObject.GetComponentInParent<OnMouseOverColor>();
        Transform panel = temp.GetComponent<Transform>();
        string panelId = temp.GetComponent<Transform>().name;

        foreach (TodoObjectWithRelations to in UserSession.postedTodos)
        {
            if (to.id.ToString() == panelId)
            {
                databaseScript.DeleteGoal(to.id);

                panel.gameObject.SetActive(false);
            }
        }
    }    
}