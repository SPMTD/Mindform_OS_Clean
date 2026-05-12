using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
public class Exit : MonoBehaviour
{
    public static bool exiting = false;

    //Quit Game
    public void exitgame()
    {
        exiting = true;

        Debug.Log("exitgame");

        SaveGameData.Save();

        Thread.Sleep(500);

        Application.Quit();
    }

    private void OnApplicationQuit()
    {
        exiting = true;

        Debug.Log("OnApplicationQuit");

        SaveGameData.Save();

        Thread.Sleep(500);

        Application.Quit();
    }
}