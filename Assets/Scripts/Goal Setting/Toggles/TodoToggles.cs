using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TodoToggles : MonoBehaviour
{
    /// <summary>
    /// --------------------- OBSOLETE --------------------
    /// </summary>

    //Scripts
    DatabaseScript ds;
    GoalSettingMenu gsm;

    //Toggle
    Toggle toggle;

    // Start is called before the first frame update
    void Awake()
    {
        ds = GameObject.Find("Functional").GetComponent<DatabaseScript>();
        gsm = GameObject.Find("Functional").GetComponent<GoalSettingMenu>();

        toggle = GetComponentInChildren<Image>().GetComponentInChildren<Toggle>();

        //Add event listener
        toggle.onValueChanged.AddListener(OnTodoValueChanged);
    }

    /// <summary>
    /// Sets up query to change the "finished" value in the database
    /// </summary>
    /// <param name="isOn"></param>
    public void OnTodoValueChanged(bool isOn)
    {
        Debug.Log(toggle.GetComponentInParent<Image>().GetComponentInParent<OnMouseOverColor>().name);

        foreach (TodoObjectWithRelations to in UserSession.postedTodos)
        {
            if (to.id.ToString() == toggle.GetComponentInParent<Image>().GetComponentInParent<OnMouseOverColor>().name)
            {
                string json;

                if (toggle.isOn)
                {
                    //Get the user goal for this todo and add it to local Object
                    localGo goal = new localGo()
                    {
                        id = to.goal.id,
                        text = to.goal.text,
                        finished = to.goal.finished
                    };

                    string jsonGo = JsonUtility.ToJson(goal);

                    TodoObjectWithoutRelations tempTo = new TodoObjectWithoutRelations()
                    {
                        id = to.id,
                        text = to.text,
                        finished = true,
                        goal = jsonGo
                    };

                    json = JsonUtility.ToJson(tempTo);

                    //Format the json so API will accept
                    for (int i = 0; i < json.Length; i++)
                    {
                        json = json.Replace("\\", "");
                        json = json.Replace("\"{", "{");
                        json = json.Replace("}\"", "}");
                    }

                    UserSession.amountOfPlaceableObjects += 1;
                    UserSession.amountOfPlaceableTodoObjects += 1;

                    ds.PatchTodo(to.id, json);
                }
                else if (!toggle.isOn)
                {
                    //Get the user goal for this todo and add it to local Object
                    localGo goal = new localGo()
                    {
                        id = to.goal.id,
                        text = to.goal.text,
                        finished = to.goal.finished
                    };


                    string jsonGo = JsonUtility.ToJson(goal);

                    TodoObjectWithoutRelations tempTo = new TodoObjectWithoutRelations()
                    {
                        id = to.id,
                        text = to.text,
                        finished = false,
                        goal = jsonGo
                    };

                    json = JsonUtility.ToJson(tempTo);

                    //Format the json so API will accept
                    for (int i = 0; i < json.Length; i++)
                    {
                        json = json.Replace("\\", "");
                        json = json.Replace("\"{", "{");
                        json = json.Replace("}\"", "}");
                    }

                    UserSession.amountOfPlaceableObjects -= 1;
                    UserSession.amountOfPlaceableTodoObjects -= 1;

                    ds.PatchTodo(to.id, json);
                }
            }
        }
    }
}


//Mission Object
[System.Serializable]
class localGo
{
    public int id;
    public string text;
    public bool finished;
}