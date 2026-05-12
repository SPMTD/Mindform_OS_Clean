using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckForAchievements : MonoBehaviour
{
    bool playerHasClimbedTheMountainAchievement = false;
    bool playerHasClimbedTheMountainWithoutFallingAchievement = false;
    bool playerHasClimbedTheMountainFiveTimesAchievement = false;
    bool playerHasClimbedTheMountainTenTimesAchievement = false;
    bool playerFinishedInOneHourAchievement = false;
    bool playerFinishedInThirtyMinutesAchievement = false;

    // Update is called once per frame
    void Update()
    {
        if (UserSession.playerHasFinishedTheGame != 0 && !playerHasClimbedTheMountainAchievement)
        {
            playerHasClimbedTheMountainAchievement = true;

            //TODO: Connect to steamAPI
        }
    }
}
