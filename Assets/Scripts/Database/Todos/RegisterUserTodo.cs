using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class RegisterUserTodo : MonoBehaviour
{

    /// <summary>
    /// --------------------- OBSOLETE --------------------
    /// </summary>
    /// 
    DatabaseScript databaseScript;
    GoalSettingMenu gsm;

    public GameObject goalDropdownObject;
    public TMP_Dropdown goalDropdown;

    public string newTodoText;
    public bool newTodoStatus;
    public int goalId = -1;
    public string goalText = null;
    public bool goalStatus;

    public static string todoDbResponse;

    public GameObject createTodoPopupWindow;
    public GameObject editTodoPopupWindow;

    bool addedToDropdown = false;
    bool closedPopUps = false;

    private void Awake()
    {
        databaseScript = GetComponent<DatabaseScript>();
        gsm = GetComponent<GoalSettingMenu>();

        goalDropdownObject = GameObject.Find("GoalDropdown");
        goalDropdown = goalDropdownObject.GetComponent<TMP_Dropdown>();
    }

    // Start is called before the first frame update
    void Start()
    {       
        goalDropdown.options.Clear();
    }
    
    void FixedUpdate()
    {
        if (UserSession.postedGoals != null && UserSession.gotGoalSetting && !addedToDropdown)
        {
            addedToDropdown = true;
            goalDropdown.RefreshShownValue();
            GetGoals();
        }    

        if (createTodoPopupWindow != null && editTodoPopupWindow != null && !closedPopUps)
        {
            closedPopUps = true;
            ClosePopUps();
        }
    }

    public void ClosePopUps()
    {
        createTodoPopupWindow.SetActive(false);
        editTodoPopupWindow.SetActive(false);
    }

    void GetGoals()
    {
        foreach (GoalObjectWithRelations goal in UserSession.postedGoals)
        {
            Debug.Log("Goal: " + goal);
            goalDropdown.options.Add(new TMP_Dropdown.OptionData() { text = goal.text });
        }
    }

    public void GetUserCreatedTodo(string text, bool status)
    {
        newTodoText = text;
        newTodoStatus = status;

        CreateTodo();
    }

    void CreateTodo()
    {
        TodoObjectWithRelations to = new TodoObjectWithRelations()
        {
            id = Random.Range(0, 1000),
            text = newTodoText,
            finished = newTodoStatus
        };

        string json = JsonUtility.ToJson(to);

        gsm.CreateNewTodoToggle(to);

        /*databaseScript.PostUserTodo(json);*/
    }

    public void DbGetTodo()
    {
        TodoObjectWithRelations to = new TodoObjectWithRelations();

        if (todoDbResponse != null || todoDbResponse != "")
        {
            JsonUtility.FromJsonOverwrite(todoDbResponse, to);

            UserSession.postedTodos.Add(to);

            Debug.Log(UserSession.postedTodos[UserSession.postedTodos.Count - 1].text);

            if (goalId != -1)
            {
                databaseScript.PatchTodoGoal(goalId, goalText, goalStatus);

                gsm.CreateNewTodoToggle(to);
            }
        }
    }
}
