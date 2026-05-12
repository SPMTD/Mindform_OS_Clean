using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GetSmoothGoalForMenu : MonoBehaviour
{
    public DatabaseScript databaseScript;

    public TMP_Text smoothGoalText;

    // Start is called before the first frame update
    void Start()
    {
        databaseScript = GetComponentInParent<DatabaseScript>();
        smoothGoalText = GetComponentInChildren<TMP_Text>();

        if (databaseScript != null && smoothGoalText != null)
        {
            GetSmoothGoal();
        }
    }

    public void GetSmoothGoal()
    {
        databaseScript.GetSmoothGoal(UserSession.smoothGoalId);

        SmoothGoalObject sgo = new SmoothGoalObject();

        sgo = UserSession.sgo;

        if (UserSession.sgText != null)
        {
            smoothGoalText.text = UserSession.sgText;
        }        
        else
        {
            smoothGoalText.text = "Please Login to use this menu!";
        }
    }
}
