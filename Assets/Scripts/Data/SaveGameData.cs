using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class SaveGameData
{
    public static void Save()
    {
        //Update playerprefs
        PlayerPrefs.SetFloat("lastPlayerPosX", UserSession.lastPlayerPosX);
        PlayerPrefs.SetFloat("lastPlayerPosY", UserSession.lastPlayerPosY);
        PlayerPrefs.SetFloat("lastPlayerPosZ", UserSession.lastPlayerPosZ);
        PlayerPrefs.SetFloat("highestHeight", UserSession.playerHeight);

        ///Settings
        //Graphics
        PlayerPrefs.SetFloat("quality", GraphicsValues.Quality);
        PlayerPrefs.SetFloat("brightness", GraphicsValues.Brightness);
        PlayerPrefs.SetFloat("fieldOfView", GraphicsValues.FieldofView);
        PlayerPrefs.SetInt("antiAliasing", GraphicsValues.AntiAliasing);

        //Audio
        PlayerPrefs.SetFloat("masterVolume", AudioSettings.masterVolume);
        PlayerPrefs.SetFloat("bgmVolume", AudioSettings.bgmVolume);
        PlayerPrefs.SetFloat("dialogVolume", AudioSettings.dialogVolume);
        PlayerPrefs.SetFloat("effectsVolume", AudioSettings.effectsVolume);

        //Controls
        PlayerPrefs.SetFloat("mouseSensitivity", InputManager.IM.mouseSensitivity);

        /*PlayerPrefs.SetInt("coachLinesSpawnIndex", UserSession.coachLinesSpawnIndex);
        PlayerPrefs.SetInt("coachLinesProgressionIndex", UserSession.coachLinesProgressionIndex);
        PlayerPrefs.SetInt("coachLinesFallIndex", UserSession.coachLinesFallIndex);*/

        //Update progress
        PlayerPrefs.SetString("currentProgress", ProgressManager.currentLevel);
        PlayerPrefs.SetString("finishedTutorial", ProgressManager.finishedTutorial.ToString());
        PlayerPrefs.SetString("finishedMindfulStage", ProgressManager.finishedMindfulStage.ToString());
        PlayerPrefs.SetString("finishedValueStage", ProgressManager.finishedValueStage.ToString());
        PlayerPrefs.SetString("finishedFinalStage", ProgressManager.finishedFinalStage.ToString());

        //Achievements
        PlayerPrefs.SetInt("timesPlayerClimbedTheMountain", UserSession.timesPlayerFinishedTheGame); //Check how many times the player has climbed the mountain
        PlayerPrefs.SetInt("playerHasClimbedTheMountain", UserSession.playerHasFinishedTheGame); //Check wether the player has climbed the mountain atleast once

        //Set loading game data to true
        PlayerPrefs.SetString("SavedProgress", "true");

        //Dialog progression
        PlayerPrefs.SetInt("progressLinesCount", UserSession.progressLinesCount); //Check how many times the player has climbed the mountain
        PlayerPrefs.SetInt("coachingLinesCount", UserSession.coachingLinesCount);
        PlayerPrefs.SetInt("encouragementLinesCount", UserSession.encouragementLinesCount);
        PlayerPrefs.SetInt("enemyLinesCount", UserSession.enemyLinesCount);
        
        //One Minute Mode highscores
        PlayerPrefs.SetFloat("freeClimbHeight", UserSession.playerFreeHeight);
        PlayerPrefs.SetFloat("blueClimbHeight", UserSession.playerBlueHeight);
        PlayerPrefs.SetFloat("redClimbHeight", UserSession.playerRedHeight);
        PlayerPrefs.SetFloat("yellowClimbHeight", UserSession.playerYellowHeight);
    }
}
