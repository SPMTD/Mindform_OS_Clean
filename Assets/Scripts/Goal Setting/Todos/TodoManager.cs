using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TodoManager : MonoBehaviour
{
    /// <summary>
    /// --------------------- OBSOLETE --------------------
    /// </summary>

    //Scripts
    GoalSettingMenu goalSettingMenu;
    DatabaseScript databaseScript;

    //Objects
    [SerializeField]
    GameObject createNewTodoButton;
    [SerializeField]
    GameObject todoPopUpWindow;
    [SerializeField]
    GameObject editTodoPopUpWindow;
    [SerializeField]
    GameObject togglePanel;

    //Dropdowns    
    TMP_Dropdown categoryDropdown;
    TMP_Dropdown objectiveDropdown;

    //Lists
    List<string> categoryList = new List<string>();
    List<string> sensoriMotorControlList = new List<string>();
    List<string> cognitionList = new List<string>();
    List<string> emotionsMotivationVolitionList = new List<string>();
    List<string> personalCompetenciesList = new List<string>();
    List<string> socialCompentenciesList = new List<string>();
    List<string> mediaLiteracyList = new List<string>();

    //Inputs
    TMP_InputField todoInputField;

    //Buttons
    GameObject addTodoButton;
    GameObject inspirationsButton;

    // Start is called before the first frame update
    void Awake()
    {
        //Initialize scripts
        goalSettingMenu = GameObject.Find("Goal Setting").GetComponentInChildren<GoalSettingMenu>();
        databaseScript = GameObject.Find("Goal Setting").GetComponentInChildren<DatabaseScript>();

        //Initialize objects
        createNewTodoButton = GameObject.Find("CreateNewTodoButton");
        todoPopUpWindow = GameObject.Find("TodoPopUpWindow");
        editTodoPopUpWindow = GameObject.Find("EditTodoPopUpWindow");
        togglePanel = GameObject.Find("todoTogglePanel");

        //Initialize dropdowns
        categoryDropdown = GameObject.Find("CategoryDropdown").GetComponent<TMP_Dropdown>();
        objectiveDropdown = GameObject.Find("ObjectiveDropdown").GetComponent<TMP_Dropdown>();

        //Fill the lists
        FillLists();

        //Setup category dropdown
        SetupCategoryDropdown();

        //Add the listener
        categoryDropdown.onValueChanged.AddListener(CategoryDropDownValueChanged);

        //Make sure the pop up windows are inactive
        editTodoPopUpWindow.SetActive(false);
        todoPopUpWindow.SetActive(false);
    }

    void SetupCategoryDropdown()
    {
        categoryDropdown.ClearOptions();
        categoryDropdown.AddOptions(categoryList);

        //Always starts at the first option so fill the objective dropdown aswell
        objectiveDropdown.ClearOptions();
        objectiveDropdown.AddOptions(sensoriMotorControlList);
    }

    void CategoryDropDownValueChanged(int newPos)
    {
        objectiveDropdown.ClearOptions();

        switch (newPos)
        {
            case 0:
                objectiveDropdown.AddOptions(sensoriMotorControlList);
                break;
            case 1:
                objectiveDropdown.AddOptions(cognitionList);
                break;
            case 2:
                objectiveDropdown.AddOptions(emotionsMotivationVolitionList);
                break;
            case 3:
                objectiveDropdown.AddOptions(personalCompetenciesList);
                break;
            case 4:
                objectiveDropdown.AddOptions(socialCompentenciesList);
                break;
            case 5:
                objectiveDropdown.AddOptions(mediaLiteracyList);
                break;

        }
    }

    /// <summary>
    /// Use these lists upon updating the Category dropdown to fill the objective dropdown
    /// </summary>
    void FillLists()
    {
        categoryList.AddRange(new List<string>
        {
            new string("Sensori-motor control"),
            new string("Cognition"),
            new string("Emotions, motivation & volition"),
            new string("Personal compentencies"),
            new string("Social compentencies"),
            new string("Media literacy")
        });

        sensoriMotorControlList.AddRange(new List<string>
        {
            new string("Mouse & Keyboard"),
            new string("Eye-hand/foot coordination"),
            new string("Spatial perception"),
            new string("Flexibility, strength and endurance"),
            new string("Balance"),
            new string("Reaction & anticipation"),
            new string("Rhythm"),
            new string("Motor and sports skills")
        });

        cognitionList.AddRange(new List<string>
        {
            new string("Perception and attenction"),
            new string("Understanding structures and meaning"),
            new string("Strategic thinking"),
            new string("Problem solving"),
            new string("Planning, management"),
            new string("Memory and Knowledge")
        });

        emotionsMotivationVolitionList.AddRange(new List<string>
        {
            new string("Emotional control"),
            new string("Stress control"),
            new string("Causal attribution")
        });

        personalCompetenciesList.AddRange(new List<string>
        {
            new string("Self-observation"),
            new string("Self-critics"),
            new string("Self-efficacy"),
            new string("Identity"),
            new string("Self-Concept"),
            new string("\"Big five\"")
        });

        socialCompentenciesList.AddRange(new List<string>
        {
            new string("Cooperation"),
            new string("Interaction and communication"),
            new string("Mutual support"),
            new string("Empathy"),
            new string("Moral and ethical judgements")
        });

        mediaLiteracyList.AddRange(new List<string>
        {
            new string("Media knowledge"),
            new string("Self-regulated use"),
            new string("Active communication"),
            new string("Setup and customization"),
            new string("Maintenance"),
            new string("Trouble shooting"),
            new string("Media design")
        });
    }
}
