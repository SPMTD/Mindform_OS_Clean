using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GoalToggles : MonoBehaviour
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
        toggle.onValueChanged.AddListener(OnGoalValueChanged);
    }

    /// <summary>
    /// Sets up query to change the "finished" value in the database
    /// </summary>
    /// <param name="isOn"></param>
    public void OnGoalValueChanged(bool isOn)
    {
        Debug.Log(toggle.GetComponentInParent<Image>().GetComponentInParent<OnMouseOverColor>().name);

        foreach (GoalObjectWithRelations go in UserSession.postedGoals)
        {
            if (go.id.ToString() == toggle.GetComponentInParent<Image>().GetComponentInParent<OnMouseOverColor>().name)
            {
                string json;

                if (toggle.isOn)
                {
                    //Get the user mission for this goal and add it to local Object
                    localMo mission = new localMo()
                    {
                        id = go.mission.id,
                        text = go.mission.text,
                        finished = go.mission.finished
                    };

                    string jsonMo = JsonUtility.ToJson(mission);

                    GoalObjectWithoutRelations tempGo = new GoalObjectWithoutRelations()
                    {
                        id = go.id,
                        text = go.text,
                        finished = true,
                        mission = jsonMo
                    };

                    json = JsonUtility.ToJson(tempGo);

                    //Format the json so API will accept
                    for (int i = 0; i < json.Length; i++)
                    {
                        json = json.Replace("\\", "");
                        json = json.Replace("\"{", "{");
                        json = json.Replace("}\"", "}");
                    }

                    UserSession.amountOfPlaceableObjects += 1;
                    UserSession.amountOfPlaceableGoalObjects += 1;

                    ds.PatchGoal(go.id, json);
                }
                else if (!toggle.isOn)
                {
                    //Get the user mission for this goal and add it to local Object
                    localMo mission = new localMo()
                    {
                        id = go.mission.id,
                        text = go.mission.text,
                        finished = go.mission.finished
                    };

                    string jsonMo = JsonUtility.ToJson(mission);

                    GoalObjectWithoutRelations tempGo = new GoalObjectWithoutRelations()
                    {
                        id = go.id,
                        text = go.text,
                        finished = false,
                        mission = jsonMo
                    };

                    json = JsonUtility.ToJson(tempGo);

                    //Format the json so API will accept
                    for (int i = 0; i < json.Length; i++)
                    {
                        json = json.Replace("\\", "");
                        json = json.Replace("\"{", "{");
                        json = json.Replace("}\"", "}");
                    }

                    UserSession.amountOfPlaceableObjects -= 1;
                    UserSession.amountOfPlaceableGoalObjects -= 1;

                    ds.PatchGoal(go.id, json);
                }
            }
        }
    }
}


//Mission Object
[System.Serializable]
class localMo
{
    public int id;
    public string text;
    public bool finished;
}