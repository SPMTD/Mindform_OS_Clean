using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RegisterUserMission : MonoBehaviour
{
    DatabaseScript databaseScript;
    GoalSettingMenu gsm;

    public string newMissionText;
    public bool newMissionStatus;

    public static string missionDbResponse;

    // Start is called before the first frame update
    void Start()
    {
        databaseScript = GetComponent<DatabaseScript>();
        gsm = GetComponent<GoalSettingMenu>();
    }

    public void GetUserCreatedMission(string text, bool status)
    {
        newMissionText = text;
        newMissionStatus = status;

        CreateMission();
    }

    public void CreateMission()
    {
        MissionObject mo = new MissionObject()
        {
            text = newMissionText,
            finished = newMissionStatus
        };

        string json = JsonUtility.ToJson(mo);

        databaseScript.PostUserMission(json);
    }
    
    public void DbGetMission()
    {
        MissionObject mo = new MissionObject();

        if (missionDbResponse != null || missionDbResponse != "")
        {
            JsonUtility.FromJsonOverwrite(missionDbResponse, mo);

            UserSession.postedMissions.Add(mo);

            Debug.Log(UserSession.postedMissions[0].text);

            databaseScript.PatchMissionSmoothGoal();

            gsm.CreateNewMissionToggle(mo);
        }                
    }
}
