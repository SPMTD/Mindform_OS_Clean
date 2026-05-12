using UnityEngine;
using Steamworks;

public static class AchievementManager
{
    public static void UnlockAchievement(string achievementID)
    {
        if (!SteamManager.Instance) return;

        SteamUserStats.SetAchievement(achievementID);
        SteamUserStats.StoreStats();
    }
}