using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class RegisterUserGoal : MonoBehaviour
{
    DatabaseScript databaseScript;
    GoalSettingMenu gsm;

    public GameObject missionDropdownObject;
    public TMP_Dropdown missionDropdown;

    public string newGoalText;
    public bool newGoalStatus;
    public int missionId = -1;
    public string missionText = null;
    public bool missionStatus;

    public static string goalDbResponse;

    public GameObject createGoalPopupWindow;
    public GameObject editGoalPopupWindow;

    bool gotMissions = false;
    bool closedPopUps = false;

    private void Awake()
    {
        databaseScript = GetComponent<DatabaseScript>();
        gsm = GetComponent<GoalSettingMenu>();

        missionDropdownObject = GameObject.Find("MissionDropdown");
        missionDropdown = missionDropdownObject.GetComponent<TMP_Dropdown>();          
    }

    private void Start()
    {        
        missionDropdown.options.Clear();
    }

    private void FixedUpdate()
    {
        if (UserSession.postedMissions != null && !gotMissions)
        {
            gotMissions = true;
            missionDropdown.RefreshShownValue();
            GetMissions();            
        }

        if (createGoalPopupWindow != null && editGoalPopupWindow != null && !closedPopUps)
        {
            closedPopUps = true;
            ClosePopUps();            
        }
    }

    public void ClosePopUps()
    {
        createGoalPopupWindow.SetActive(false);
        editGoalPopupWindow.SetActive(false);
    }

    void GetMissions()
    {
        foreach (MissionObject mission in UserSession.postedMissions)
        {
            Debug.Log("missions: " + mission);
            missionDropdown.options.Add(new TMP_Dropdown.OptionData() { text = mission.text });
        }
    }

    public void GetUserCreatedGoal(string text, bool status)
    {
        newGoalText = text;
        newGoalStatus = status;

        CreateGoal();
    }

    void CreateGoal()
    {
        GoalObjectWithRelations go = new GoalObjectWithRelations()
        {
            text = newGoalText,
            finished = newGoalStatus
        };

        string json = JsonUtility.ToJson(go);

        databaseScript.PostUserGoal(json);
    }

    public void DbGetGoal()
    {
        GoalObjectWithRelations go = new GoalObjectWithRelations();

        if (goalDbResponse != null || goalDbResponse != "")
        {
            JsonUtility.FromJsonOverwrite(goalDbResponse, go);

            UserSession.postedGoals.Add(go);

            Debug.Log(UserSession.postedGoals[0].text);

            if (missionId != -1)
            {
                databaseScript.PatchGoalMission(missionId, missionText, missionStatus);

                gsm.CreateNewGoalToggle(go);
            }            
        }
    }
}
