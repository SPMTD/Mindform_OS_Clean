using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SliderController : MonoBehaviour
{
    //Sliders
    public Slider slider;
    public Slider slider2;
    public Slider slider3;

    //Values
    float fakeLoadingTime = .01f;
    public float localLoadingTime = 0f;
    public float localProgress = 0f;

    // Update is called once per frame
    void Update()
    {
        //If the localProgress > 0 initiate loading animation
        if (localProgress != 0 && localLoadingTime != 0)
        {
            //Save progress as percentage
            //float progressValue = Mathf.Clamp01(loadingOperation.progress / 0.9f);        
            //percentLoadedText.text = Mathf.Round(progressValue * 100) + "%";        

            //Set value to slider
            //progressBar.value = Mathf.Clamp01(loadingOperation.progress / 0.9f);
            slider.value += localLoadingTime / 10;
            
            //If the progressbar reaches 90% (only activation left) 
            if (slider.value > .96f)
            {
                slider2.value += localLoadingTime / 10;

                if (slider2.value > .96f)
                    slider3.value += localLoadingTime;
            }
        }        
    }

    public void StartSliders(float progressValue, float loadingTime)
    {
        localProgress = progressValue;
        localLoadingTime = loadingTime;

        //Debug.Log("localload: " + localLoadingTime);
        //Debug.Log("localprogress: " + localProgress);
    }
}
