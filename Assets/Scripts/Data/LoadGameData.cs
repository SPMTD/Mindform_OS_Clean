using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadGameData : MonoBehaviour
{
    //PlayerPrefs
    
    //Floats
    float lastPlayerPosX = 0;
    float lastPlayerPosY = 0;
    float lastPlayerPosZ = 0;
    float amountOfPlaceableObjects = 0;
    float amountOfPlacedObjects = 0;
    float amountOfPlaceableMissionObjects = 0;
    float amountOfPlaceableGoalObjects = 0;
    float amountOfPlaceableTodoObjects = 0;
    float freeClimbHeight;
    float blueClimbHeight;
    float redClimbHeight;
    float yellowClimbHeight;

    //Graphics settings
    float quality;
    float brightness;
    float fieldOfView;
    int antiAliasing;

    //Audio settings
    float masterVolume;
    float bgmVolume;
    float dialogVolume;
    float effectsVolume;

    //Control settings
    float mouseSensitivity;

    //Ints
    int progressLinesCount = 0;
    int coachingLinesCount = 0;
    int encouragementLinesCount = 0;

    //Strings
    string currentLevel = "";
    string finishedTutorial = "";
    string finishedMindfulStage = "";
    string finishedValueStage = "";
    string finishedFinalStage = "";

    // Start is called before the first frame update
    void Start()
    {
        if (PlayerPrefs.HasKey("SavedProgress") && !UserSession.isFinishedWithStoryMode)
        {
            //Position
            lastPlayerPosX = PlayerPrefs.GetFloat("LastPlayerPosX");
            lastPlayerPosY = PlayerPrefs.GetFloat("LastPlayerPosY");
            lastPlayerPosZ = PlayerPrefs.GetFloat("LastPlayerPosZ");

            //Placeable objects
            amountOfPlaceableObjects = PlayerPrefs.GetFloat("AmountOfPlaceableObjects");
            amountOfPlacedObjects = PlayerPrefs.GetFloat("AmountOfPlacedObjects");
            amountOfPlaceableMissionObjects = PlayerPrefs.GetFloat("AmountOfPlaceableMissionObjects");
            amountOfPlaceableGoalObjects = PlayerPrefs.GetFloat("AmountOfPlaceableGoalObjects");
            amountOfPlaceableTodoObjects = PlayerPrefs.GetFloat("amountOfPlaceableTodoObjects");

            //Progress
            currentLevel = PlayerPrefs.GetString("PlayerProgress");
            finishedTutorial = PlayerPrefs.GetString("finishedTutorial");
            finishedMindfulStage = PlayerPrefs.GetString("finishedMindfulStage");
            finishedValueStage = PlayerPrefs.GetString("finishedValueStage");
            finishedFinalStage = PlayerPrefs.GetString("finishedFinalStage");

            progressLinesCount = PlayerPrefs.GetInt("progressLinesCount");
            coachingLinesCount = PlayerPrefs.GetInt("coachingLinesCount");
            encouragementLinesCount = PlayerPrefs.GetInt("encouragementLinesCount");

            ///Settings
            //Graphics
            quality = PlayerPrefs.GetFloat("quality");
            brightness = PlayerPrefs.GetFloat("brightness");
            fieldOfView = PlayerPrefs.GetFloat("fieldOfView");
            antiAliasing = PlayerPrefs.GetInt("antiAliasing");

            //Audio
            masterVolume = PlayerPrefs.GetFloat("masterVolume");
            bgmVolume = PlayerPrefs.GetFloat("bgmVolume");
            dialogVolume = PlayerPrefs.GetFloat("dialogVolume");
            effectsVolume = PlayerPrefs.GetFloat("effectsVolume");

            //Controls
            mouseSensitivity = PlayerPrefs.GetFloat("mouseSensitivity");

            //One minute mode Highscores
            freeClimbHeight = PlayerPrefs.GetFloat("freeClimbHeight");
            blueClimbHeight = PlayerPrefs.GetFloat("blueClimbHeight");
            redClimbHeight = PlayerPrefs.GetFloat("redClimbHeight");
            yellowClimbHeight = PlayerPrefs.GetFloat("yellowClimbHeight");

            SetUserSessionData();
        }
    }

    /// <summary>
    /// Set the playerpref data in Usersession
    /// </summary>
    void SetUserSessionData()
    {
        //Player position
        UserSession.lastPlayerPosX = lastPlayerPosX;
        UserSession.lastPlayerPosY = lastPlayerPosY;
        UserSession.lastPlayerPosZ = lastPlayerPosZ;

        //Achievements
        UserSession.amountOfPlaceableObjects = amountOfPlaceableObjects;
        UserSession.amountOfPlacedObjects = amountOfPlacedObjects;
        UserSession.amountOfPlaceableMissionObjects = amountOfPlaceableMissionObjects;
        UserSession.amountOfPlaceableGoalObjects = amountOfPlaceableGoalObjects;
        UserSession.amountOfPlaceableTodoObjects = amountOfPlaceableTodoObjects;

        //Progress
        ProgressManager.currentLevel = currentLevel;

        ///Settings
        //Graphics
        GraphicsValues.Quality = quality;
        GraphicsValues.Brightness = brightness;
        GraphicsValues.FieldofView = fieldOfView;
        GraphicsValues.AntiAliasing = antiAliasing;

        //Audio
        AudioSettings.masterVolume = masterVolume;
        AudioSettings.bgmVolume = bgmVolume;
        AudioSettings.dialogVolume = dialogVolume;
        AudioSettings.effectsVolume = effectsVolume;

        //Controls


        //Progress
        if (finishedTutorial == "true")
            ProgressManager.finishedTutorial = true;
        if (finishedMindfulStage == "true")
            ProgressManager.finishedMindfulStage = true;
        if (finishedValueStage == "true")
            ProgressManager.finishedValueStage = true;
        if (finishedFinalStage == "true")
            ProgressManager.finishedFinalStage = true;

        //One minute mode highscores
        UserSession.playerFreeHeight = freeClimbHeight;
        UserSession.playerBlueHeight = blueClimbHeight;
        UserSession.playerRedHeight = redClimbHeight;
        UserSession.playerYellowHeight = yellowClimbHeight;

        Debug.Log("Loading data");
    }
}
