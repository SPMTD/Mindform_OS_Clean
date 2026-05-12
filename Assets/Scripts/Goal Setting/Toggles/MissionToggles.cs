using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MissionToggles : MonoBehaviour
{
    /// <summary>
    /// --------------------- OBSOLETE --------------------
    /// </summary>

    //Scripts
    public DatabaseScript ds;
    public GoalSettingMenu gsm;

    //Object
    public Toggle toggle;

    // Start is called before the first frame update
    void Awake()
    {
        ds = GameObject.Find("Functional").GetComponent<DatabaseScript>();
        gsm = GameObject.Find("Functional").GetComponent<GoalSettingMenu>();

        toggle = GetComponentInChildren<Image>().GetComponentInChildren<Toggle>();

        //Add event listener
        toggle.onValueChanged.AddListener(OnMissionValueChanged);
    }

    /// <summary>
    /// Sets up query to change the "finished" value in the database
    /// </summary>
    /// <param name="isOn"></param>
    public void OnMissionValueChanged(bool isOn)
    {
        Debug.Log(toggle.GetComponentInParent<Image>().GetComponentInParent<OnMouseOverColor>().name);

        foreach (MissionObject mo in UserSession.postedMissions)
        {
            if (mo.id.ToString() == toggle.GetComponentInParent<Image>().GetComponentInParent<OnMouseOverColor>().name)
            {
                string json;

                if (toggle.isOn)
                {
                    Debug.Log(isOn);
                    //Get the user Smooth Goal and add it to local Smooth Goal Object
                    SmoothGoalObjectWithoutRelation sgo = new SmoothGoalObjectWithoutRelation()
                    {
                        id = UserSession.smoothGoalId,
                        text = UserSession.sgText,
                        finished = UserSession.sgFinished
                    };

                    string jsonSgo = JsonUtility.ToJson(sgo);

                    MissionObject tempMo = new MissionObject()
                    {
                        id = mo.id,
                        text = mo.text,
                        finished = true,
                        smoothgoal = jsonSgo
                    };

                    json = JsonUtility.ToJson(tempMo);

                    //Format the json so API will accept
                    for (int i = 0; i < json.Length; i++)
                    {
                        json = json.Replace("\\", "");
                        json = json.Replace("\"{", "{");
                        json = json.Replace("}\"", "}");
                        json = json.Replace("\"}\"", "\"}");
                    }

                    UserSession.amountOfPlaceableObjects += 1;
                    UserSession.amountOfPlaceableMissionObjects += 1;                   

                    ds.PatchMission(mo.id, json);
                }
                else if (!toggle.isOn)
                {
                    //Get the user Smooth Goal and add it to local Smooth Goal Object
                    SmoothGoalObjectWithoutRelation sgo = new SmoothGoalObjectWithoutRelation()
                    {
                        id = UserSession.smoothGoalId,
                        text = UserSession.sgText,
                        finished = UserSession.sgFinished
                    };

                    string jsonSgo = JsonUtility.ToJson(sgo);

                    MissionObject tempMo = new MissionObject()
                    {
                        id = mo.id,
                        text = mo.text,
                        finished = false,
                        smoothgoal = jsonSgo
                    };

                    json = JsonUtility.ToJson(tempMo);

                    //Format the json so API will accept
                    for (int i = 0; i < json.Length; i++)
                    {
                        json = json.Replace("\\", "");
                        json = json.Replace("\"{", "{");
                        json = json.Replace("}\"", "}");
                        json = json.Replace("\"}\"", "\"}");
                    }

                    UserSession.amountOfPlaceableObjects -= 1;
                    UserSession.amountOfPlaceableMissionObjects -= 1;

                    ds.PatchMission(mo.id, json);
                }
            }
        }
    }
}
