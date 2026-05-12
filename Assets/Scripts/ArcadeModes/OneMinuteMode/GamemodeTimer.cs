using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class GamemodeTimer : MonoBehaviour
{
    TMP_Text timerText;

    public float timerTime = 60;
    TimeSpan time;
    string timer;

    public bool gamemodeActive;    

    // Start is called before the first frame update
    void Start()
    {
        timerText = GameObject.Find("TimerText").GetComponent<TMP_Text>();        
    }

    // Update is called once per frame
    void Update()
    {
        time = TimeSpan.FromSeconds(timerTime);

        if (gamemodeActive)
        {
            if (timerTime >= 0)
            {
                timerTime -= Time.deltaTime;
            }

            timerText.text = "Time left: " + time.ToString("mm':'ss':'fff");
            Debug.Log("timer: " + timerTime);
        }
        else
        {
            timerText.text = "";
        }
    }
}
