using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class UserSession
{
    public static bool userSession = false;
    public static bool tutorial = false;

    //User
    public static int uId;
    public static int authId;
    public static string displayName;
    public static string password;
    public static string email;
    public static string role = "generic";
    public static string coach;
    public static string smoothGoalUser;
    public static int smoothGoalId = -1;

    //Goalsetting
    public static bool gotMissions = false;
    public static bool gotGoalSetting = false;
    public static bool gotTodos = false;

    //SmoothGoal
    public static SmoothGoalObject sgo = new SmoothGoalObject();
    public static int sgId;
    public static string sgText;
    public static string userSmoothGoal;
    public static bool sgFinished;

    //Mission
    public static List<MissionObject> postedMissions = new List<MissionObject>();
    public static string postedMissionText;
    public static bool postedMissionStatus;

    //Goal
    public static List<GoalObjectWithRelations> postedGoals = new List<GoalObjectWithRelations>();
    public static string postedGoalText;
    public static bool postedGoalStatus;

    //Todo
    public static List<TodoObjectWithRelations> postedTodos = new List<TodoObjectWithRelations>();
    public static string postedTodoText;
    public static bool postedTodoStatus;

    //PlayerPrefs
    public static float lastPlayerPosX = 0;
    public static float lastPlayerPosY = 0; 
    public static float lastPlayerPosZ = 0;

    public static float playerHeight = 0;
    public static float playerFreeHeight = 0;
    public static float playerBlueHeight = 0;
    public static float playerRedHeight = 0;
    public static float playerYellowHeight = 0;

    public static int coachLinesSpawnIndex = 0;
    public static int coachLinesProgressionIndex = 0;
    public static int coachLinesFallIndex = 0;

    public static int progressLinesCount = 0;
    public static int coachingLinesCount = 0;
    public static int encouragementLinesCount = 0;

    public static int enemyLinesCount = 0;
    public static bool triggeredEnemy = false;

    public static float amountOfPlaceableObjects = 0;
    public static float amountOfPlacedObjects = 0;

    public static float amountOfPlaceableMissionObjects = 0;
    public static float amountOfPlaceableGoalObjects = 0;
    public static float amountOfPlaceableTodoObjects = 0;

    //Achievements
    public static bool isFinishedWithStoryMode = false;
    public static int timesPlayerFinishedTheGame = 0;
    public static int playerHasFinishedTheGame = 0;
    public static int playerHasClimbedTheMountainWithoutFalling = 0;
    public static int playerHasClimbedTheMountainFiveTimes = 0;
    public static int playerHasClimbedTheMountainTenTimes = 0;
    public static int playerFinishedInOneHour = 0;
    public static int playerFinishedInThirtyMinutes = 0;
}
