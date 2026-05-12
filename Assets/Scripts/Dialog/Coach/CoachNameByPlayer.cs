using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CoachNameByPlayer : MonoBehaviour
{

    /// <summary>
    /// --------------------- OBSOLETE --------------------
    /// </summary>
    /// 
    //Scripts
    DatabaseScript databaseScript;
    UIManager uIManager;
    CoachDialog coachDialog;
    CoachDialogTriggers coachDialogTriggers;

    //Assignables
    public GameObject playerObject;
    public GameObject coachNamePanel;
    public GameObject databasePanel;

    public TMP_InputField inputField;
    public TMP_Text inputText;

    Button button;

    //General variables
    public string coachName;

    public bool isActive;

    // Start is called before the first frame update
    void Start()
    {
        //Initiate scripts
        coachDialog = GetComponent<CoachDialog>();
        coachDialogTriggers = GetComponent<CoachDialogTriggers>();

        //Find gameobjects for components and scripts
        playerObject = GameObject.Find("Player");
        coachNamePanel = GameObject.Find("CoachNamePanel");
        /*databasePanel = GameObject.Find("Functional");*/

        //Setup UI manager
        uIManager = playerObject.GetComponent<UIManager>();

        //Setup database connection
        databaseScript = databasePanel.GetComponent<DatabaseScript>();

        //Instantiate assignables
        inputField = coachNamePanel.GetComponentInChildren<TMP_InputField>();
        inputText = coachNamePanel.GetComponentInChildren<TMP_Text>();        
    }

    private void Update()
    {
        if (isActive)
        {
            uIManager.OpenUI();
        }      
    }

    public void SubmitCoachName()
    {
        Debug.Log("submitting coach name");

        coachName = inputField.text;
        UserSession.coach = coachName;

        Debug.Log(UserSession.coach);

        coachDialog.namedCoach = false;    

        uIManager.CloseUi();

        coachDialog.AddCoachSpawnLines();

        coachDialogTriggers.triggerSpawnDialog = true;

        PatchUserCoachNameInDatabase();
    }

    void PatchUserCoachNameInDatabase()
    {
        uIManager.OpenFunctional();
        databaseScript.PatchUserSmoothGoal();
        Invoke("CloseUIManagerFunctional", .05f);
    }

    void CloseUIManagerFunctional()
    {
        uIManager.CloseFunctional();
    }
}
