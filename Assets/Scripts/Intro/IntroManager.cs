using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

public class IntroManager : MonoBehaviour
{
    [SerializeField]
    Menu menu;
    [SerializeField]
    SettingsMenu settings;

    //Video player
    VideoPlayer videoPlayer;

    //Menu
    public GameObject menuObject;

    public Image loadIcon;

    bool paused;
    float rotationSpeed = 75;

    // Start is called before the first frame update
    void Start()
    {
        //Initialize the video player
        videoPlayer = GetComponent<VideoPlayer>();

        //Disable the load icon till next scene is loading
        loadIcon.gameObject.SetActive(false);

        //Load next scene if the video is done
        videoPlayer.loopPointReached += CheckOver;

        //Hide the cursor
        Cursor.visible = false;
    }

    private void Update()
    {
        //If the player presses the assigned menu button
        if (Input.GetButtonDown("Menu"))
        {
            //If the player is not paused yet.
            if (!paused)
            {
                paused = true;

                //Pause the video
                videoPlayer.Pause();

                //Show the cursor
                Cursor.visible = true;

                //Open the menu
                menuObject.SetActive(true);

                menu.Paused = paused;
                menu.OpenMenu();
            }            
            else
            {
                paused = false;

                //Resume the video
                videoPlayer.Play();

                //Hide the cursor
                Cursor.visible = false;

                menu.Paused = paused;
                menu.CloseMenu();

                //Close the menu
                menuObject.SetActive(false);                
            }
        }
    }

    //Resume button
    public void Resume()
    {
        paused = false;

        //Resume the video
        videoPlayer.Play();

        //Hide the cursor
        Cursor.visible = false;

        //Close the menu
        menuObject.SetActive(false);
    }

    private void CheckOver(UnityEngine.Video.VideoPlayer vp)
    {
        if (loadIcon != null)
            loadIcon.gameObject.SetActive(true);        

        StartCoroutine(LoadYourAsyncScene());

    }

    //Skip intro movie
    public void Skip()
    {
        paused = false;                

        //Hide the cursor
        Cursor.visible = false;

        menu.Paused = paused;
        menu.CloseMenu();

        //Close the menu
        menuObject.SetActive(false);

        if (loadIcon != null)
            loadIcon.gameObject.SetActive(true);

        StartCoroutine(LoadYourAsyncScene());
    }

    IEnumerator LoadYourAsyncScene()
    {
        videoPlayer.gameObject.SetActive(false);

        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(nextSceneIndex);

        // yield to other processes until the scene is loaded
        while (!asyncLoad.isDone)
        {
            loadIcon.transform.Rotate(0, 0, -rotationSpeed * Time.deltaTime);
            yield return null;
        }

        // Do something here like enabling the play button or closing the splash/loading screen
    }
}
