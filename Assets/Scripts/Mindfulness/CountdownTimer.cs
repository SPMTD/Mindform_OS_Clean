using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CountdownTimer : MonoBehaviour
{
    public Text Timer;
    public float timeLeft = 600f;
    bool timerOn;

    //Scripts
    public Mindfulness mindfulness;

    public void Begin()
    {
        Time.timeScale = 1.0f;

        timeLeft = 314f;
        timerOn = true;
        Timer = GetComponent<Text>();
    }

    // Update is called once per frame
    void Update()
    {
        if (timerOn)
        {
            timeLeft -= Time.deltaTime;
            if (timeLeft < 0)
            {
                timeLeft = 0;

            }

            int minutes = Mathf.FloorToInt(timeLeft / 60F);
            int seconds = Mathf.FloorToInt(timeLeft - minutes * 60);

            Timer.text = "Time left: " + string.Format("{0:0}:{1:00}", minutes, seconds);

            if (timeLeft == 0)
            {
                timerOn = false;
                EndTimer();
            }
        }        
    }

    public void EndTimer()
    {
        Debug.Log("Ending timer");
    }
}
