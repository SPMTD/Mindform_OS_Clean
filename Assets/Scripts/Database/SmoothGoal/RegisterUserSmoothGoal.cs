using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class RegisterUserSmoothGoal : MonoBehaviour
{
    DatabaseScript databaseScript;

    GameObject smoothGoalObject;
    GameObject smoothGoalError;

    public TMP_InputField smoothGoalField;

    string smoothGoalText;

    public static string dbResponse;
    public static bool postedSmoothGoal = false;

    // Start is called before the first frame update
    void Start()
    {
        smoothGoalObject = GameObject.Find("SmoothGoalField");
        smoothGoalField = smoothGoalObject.GetComponent<TMP_InputField>();

        databaseScript = GetComponent<DatabaseScript>();

        smoothGoalError = GameObject.Find("ErrorMessage");
        smoothGoalError.SetActive(false);
    }

    /// <summary>
    /// On submitting the Smooth Goal derive values from InputField text
    /// </summary>
    public void GetSmoothGoal()
    {
        smoothGoalText = smoothGoalField.text;

        CreateSmoothGoal();
    }

    /// <summary>
    /// Create a Smooth Goal object
    /// Post Smooth Goal to database
    /// </summary>
    public void CreateSmoothGoal()
    {
        SmoothGoalObject sgo = new SmoothGoalObject();

        sgo.text = smoothGoalText;
        sgo.finished = false;

        string json = JsonUtility.ToJson(sgo);        

        databaseScript.PostUserSmoothGoal(json);
    }

    /// <summary>
    /// Overwrite SmoothGoalObject with uploaded SmoothGoal
    /// </summary>
    public void DbGetSmoothGoal()
    {
        SmoothGoalObject sgo = new SmoothGoalObject();

        JsonUtility.FromJsonOverwrite(dbResponse, sgo);

        UserSession.smoothGoalId = sgo.id;
        UserSession.sgText = sgo.text;
        UserSession.sgFinished = sgo.finished;

        //Patch user smoothgoalId and smooth goal userId in database
        databaseScript.PatchUserSmoothGoal();
        databaseScript.PatchSmoothGoalUser();

        SceneManager.LoadScene("FiveLevelFrustration");
    }
}
