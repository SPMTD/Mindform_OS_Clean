using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.EventSystems;

public class StartMenu : MonoBehaviour
{

    //Scripts
    public CameraManager cameraManager;
    LoadGameData loadGameData;

    //Text
    /*public Text mindFormTitle;
    public Text mindformTitleReverse;

    //Helmet
    public GameObject mindformHelmet;
    public GameObject mindformHelmetGlow;*/

    //Buttons
    GameObject startButtonObject;
    GameObject loadButtonObject;
    GameObject settingsButtonObject;
    GameObject arcadeButtonObject;
    GameObject exitButtonObject;

    //Menus
    public GameObject mainMenu;
    public GameObject settingsMenu;
    public GameObject startNewGameObject;
    public GameObject loadGameObject;
    public GameObject loadIcon1;
    public GameObject loadIcon2;
    public GameObject mainMenuButtons;

    //Default buttons
    public GameObject defaultButton;
    public GameObject GraphicsButton;
    public GameObject AudioButton;
    public GameObject ControlsButton;

    GameObject mainCamera;
    /*GameObject mapCamera;*/
    Button startButton;
    Button loadButton;
    Button arcadeButton;
    Button exitButton;

    float timer;

    public Canvas settingsMenuCanvas;

    public GameObject settingsPanel;

    ///Texts
    public TMP_Text settingsTitle;
    public TMP_Text startNewGameText;
    public TMP_Text loadGameText;
    //Controls
    public TMP_Text sensitivityText;
    //Graphics
    public TMP_Text brightnessText;
    public TMP_Text qualityText;
    public TMP_Text fieldOfViewText;
    public TMP_Text antiAliasingText;
    //Audio
    public TMP_Text masterVolumeText;
    public TMP_Text bgmVolumeText;
    public TMP_Text coachVolumeText;

    //Buttons
    public Button exitGameButton;
    public Button exitMenuButton;
    public Button settingsMenuButton;
    public Button yesButton;
    public Button noButton;

    //Neurons
    public GameObject[] neurons;

    public GameObject MenuObjects;

    ////Settings Objects And Sliders
    //Pages
    public GameObject graphicsSettingsObject;
    public GameObject bgmSettingsObject;
    public GameObject controlsSettingsObject;
    ///Sliders
    //Controls
    public GameObject SensitivityObject;
    public GameObject KeyBindingsObject;
    public GameObject KeyboardKeyBindingsObject;
    public GameObject ControllerKeyBindingsObject;
    public GameObject sensitivitySliderObject;

    public Slider sensitivitySlider;
    public Button changeKeybindingsButton;
    /*public Button saveKeybindingsButton;*/
    public Button backToControlsButton;
    //Graphics
    public Slider qualitySlider;
    public Slider brightnessSlider;
    public Slider fieldOfViewSlider;
    public Slider antiAliasingSlider;
    //Audio
    public Slider masterVolumeSlider;
    public Slider bgmVolumeSlider;
    public Slider coachVolumeSlider;

    public float sensitivitySliderValue;
    public float qualitySliderValue;
    public float brightnessSliderValue;
    public float fieldOfViewSliderValue;
    public float musicSliderValue;
    public float coachSliderValue;

    public bool settingsOpen = false;
    public bool graphicsOpen = false;
    public bool musicOpen = false;
    public bool controlsOpen = false;
    public bool keybindingsOpen = false;
    public bool controllerKeybindingsOpen = false;
    public bool Paused = false;

    //bools
    bool loadSaveData;
    bool newGame;
    bool animated;
    bool fadingOut = false;
    bool fadingIn = false;

    Vector3 neuronOnePos;
    Vector3 neuronTwoPos;
    Vector3 neuronThreePos;
    private int rotationSpeed = 350;

    private void Start()
    {
        //Find gameobjects
        startButtonObject = GameObject.Find("StartButton");
        loadButtonObject = GameObject.Find("LoadButton");
        settingsButtonObject = GameObject.Find("SettingsButton");
        arcadeButtonObject = GameObject.Find("ArcadeButton");
        exitButtonObject = GameObject.Find("ExitButton");
        mainCamera = GameObject.Find("Main Camera");

        /*mapCamera = GameObject.Find("MapCamera");*/

        //Set the mapcam to inactive
        /*mapCamera.SetActive(false);*/

        //Initiate buttons
        startButton = startButtonObject.GetComponent<Button>();
        loadButton = loadButtonObject.GetComponent<Button>();
        arcadeButton = arcadeButtonObject.GetComponent<Button>();
        exitButton = exitButtonObject.GetComponent<Button>();

        loadIcon1.SetActive(false);
        startNewGameObject.SetActive(false);
        loadGameObject.SetActive(false);

        neuronOnePos = neurons[0].transform.localPosition;
        neuronTwoPos = neurons[1].transform.localPosition;
        neuronThreePos = neurons[2].transform.localPosition;

        animated = false;

        defaultButton = startButton.gameObject;

        if (!PlayerPrefs.HasKey("SavedProgress"))
            QualitySettings.SetQualityLevel(5, true);
    }

    private void Update()
    {
        if (mainMenu.activeSelf)
        {
            if (EventSystem.current.currentSelectedGameObject == null || EventSystem.current.currentSelectedGameObject == GraphicsButton)
            {
                EventSystem.current.SetSelectedGameObject(startButton.gameObject);
            }

            if (PlayerPrefs.HasKey("SavedProgress") && !loadButton.enabled)
            {
                loadButton.enabled = true;
            }
            else if (!PlayerPrefs.HasKey("SavedProgress"))
            {
                loadButton.enabled = false;
            }

            /*timer += Time.deltaTime;
            if (timer >= 3 && timer < 4.5)
            {
                mindFormTitle.gameObject.SetActive(false);
                mindformTitleReverse.gameObject.SetActive(true);
                *//*StartCoroutine(FadeTextToZeroAlpha(.1f, mindFormTitle));
                StartCoroutine(FadeTextToFullAlpha(.1f, mindformTitleReverse));*//*

                mindformHelmet.SetActive(false);
                mindformHelmetGlow.SetActive(true);
            }
            else
            {
                mindformTitleReverse.gameObject.SetActive(false);
                mindFormTitle.gameObject.SetActive(true);

                *//*StartCoroutine(FadeTextToZeroAlpha(.1f, mindformTitleReverse));*/
            /*StartCoroutine(FadeTextToFullAlpha(.1f, mindFormTitle));*//*

            mindformHelmetGlow.SetActive(false);                
            mindformHelmet.SetActive(true);
        }

        if (timer > 7)
            timer = 0;*/

            if (Input.GetKeyDown(InputManager.IM.escape) && startNewGameObject.activeSelf)
            {
                CloseNewGamePrompt();
            }
        }


        if (settingsOpen)
        {
            if (!settingsMenu.activeSelf)
            {
                settingsMenu.SetActive(true);

                if (EventSystem.current.currentSelectedGameObject == startButton.gameObject)
                {
                    EventSystem.current.SetSelectedGameObject(GraphicsButton);
                }
            }

            if (Input.GetKeyDown(InputManager.IM.escape))
                CloseSettings();

            if (Input.GetKeyDown(InputManager.IM.nextSetting))
            {
                if (graphicsOpen)
                    OpenMusicSettings();
                else if (musicOpen)
                    OpenControlsSettings();
                else if (controlsOpen)
                    OpenGraphicsSettings();
            }
            else if (Input.GetKeyDown(InputManager.IM.prevSetting))
            {
                if (graphicsOpen)
                    OpenControlsSettings();
                else if (musicOpen)
                    OpenGraphicsSettings();
                else if (controlsOpen)
                    OpenMusicSettings();
            }

            if (!graphicsOpen && !musicOpen && !controlsOpen)
                graphicsOpen = true;

            if (graphicsOpen)
            {
                //Set settings title
                settingsTitle.text = "GRAPHICS";

                //Turn off music and controls
                bgmSettingsObject.SetActive(false);
                controlsSettingsObject.SetActive(false);

                if (!graphicsSettingsObject.activeSelf)
                {
                    graphicsSettingsObject.SetActive(true);
                }

                if (!exitMenuButton.IsActive())
                    exitMenuButton.gameObject.SetActive(true);
            }
            else if (musicOpen)
            {
                //Set settings title
                settingsTitle.text = "AUDIO";

                //Turn off graphics and controls
                graphicsSettingsObject.SetActive(false);
                controlsSettingsObject.SetActive(false);

                if (!bgmSettingsObject.activeSelf)
                {
                    bgmSettingsObject.SetActive(true);
                }

                if (!exitMenuButton.IsActive())
                    exitMenuButton.gameObject.SetActive(true);
            }
            else if (controlsOpen)
            {
                //Set settings title
                settingsTitle.text = "CONTROLS";

                //Turn off graphics and music
                graphicsSettingsObject.SetActive(false);
                bgmSettingsObject.SetActive(false);

                if (!controlsSettingsObject.activeSelf)
                {
                    controlsSettingsObject.SetActive(true);
                }

                if (keybindingsOpen)
                {
                    settingsPanel.SetActive(false);
                    SensitivityObject.SetActive(false);
                    changeKeybindingsButton.gameObject.SetActive(false);

                    KeyBindingsObject.SetActive(true);

                    exitMenuButton.gameObject.SetActive(false);
                }
                else
                {
                    KeyBindingsObject.SetActive(false);

                    SensitivityObject.SetActive(true);
                    changeKeybindingsButton.gameObject.SetActive(true);

                    exitMenuButton.gameObject.SetActive(true);
                }
            }

            if (!keybindingsOpen && !settingsPanel.activeSelf)
                settingsPanel.SetActive(true);

            textUpdate();
        }
        else
        {
            /*animated = false;*/
            settingsMenu.SetActive(false);
        }
    }

    //Start the tutorial scene
    public void StartTutorialScene()
    {
        SceneManager.LoadScene("TutorialMenu");
    }

    //Start the actual tutorial level
    public void StartTutorialLevel()
    {
        SceneManager.LoadScene("TutorialLevel");
    }

    //Start arcade mode
    public void StartArcadeMode()
    {
        SceneManager.LoadSceneAsync(6);
    }

    public void StartNewGamePrompt()
    {        
        mainMenuButtons.SetActive(false);
        startNewGameObject.SetActive(true);

        StartCoroutine(AnimateNeurons());
    }

    public void CloseNewGamePrompt()
    {
        startNewGameObject.SetActive(false);
        mainMenuButtons.SetActive(true);
        StartCoroutine(AnimateNeurons());
    }

    public void NextScene()
    {
        newGame = true;

        PlayerPrefs.DeleteKey("SavedProgress");

        PlayerPrefs.SetFloat("lastPlayerPosX", 0);
        PlayerPrefs.SetFloat("lastPlayerPosY", 0);
        PlayerPrefs.SetFloat("lastPlayerPosZ", 0);

        PlayerPrefs.SetInt("coachLinesSpawnIndex", 0);        
        PlayerPrefs.SetInt("coachLinesProgressionIndex", 0);        
        PlayerPrefs.SetInt("coachLinesFallIndex", 0);

        PlayerPrefs.SetInt("progressionLinesCount", 0);
        PlayerPrefs.SetInt("coachingLinesCount", 0);
        PlayerPrefs.SetInt("encouragementLinesCount", 0);

        //Delete progress
        PlayerPrefs.SetString("currentProgress", "");
        PlayerPrefs.SetString("finishedTutorial", "false");
        PlayerPrefs.SetString("finishedMindfulStage", "false");
        PlayerPrefs.SetString("finishedValueStage", "false");
        PlayerPrefs.SetString("finishedFinalStage", "false");

        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

        Debug.Log("next scene = " + nextSceneIndex);

        //Switch camera to the "map" view
        /*mapCamera.SetActive(true);
        cameraManager.ShowMap();*/

        //Start ASYNC load
        StartCoroutine(LoadYourAsyncScene(nextSceneIndex));
        /*SceneManager.LoadScene(nextSceneIndex);*/

    }

    //Load the game where player last left off
    public void LoadGame()
    {
        loadSaveData = true;

        int nextSceneIndex;
        
        if (ProgressManager.finishedTutorial)
            nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 3;
        else if (ProgressManager.finishedFinalStage)
            nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 3;
        else if (ProgressManager.finishedValueStage)
            nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 5;
        else if (ProgressManager.finishedMindfulStage)
            nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 4;                
        else
        {
            nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 3;
        }

        //Switch camera to the "map" view
        /*mapCamera.SetActive(true);
        cameraManager.ShowMap();*/
        newGame = false;
        StartCoroutine(AnimateNeurons());
        mainMenuButtons.SetActive(false);
        loadGameObject.SetActive(true);

        Debug.Log(nextSceneIndex);

        //Start ASYNC load
        StartCoroutine(LoadYourAsyncScene(nextSceneIndex));
    }
/*
    public void LoadArcadeMode()
    {
        loadSaveData = true;

        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

        //Switch camera to the "map" view
        *//*mapCamera.SetActive(true);
        cameraManager.ShowMap();*//*

        //Start ASYNC load
        StartCoroutine(LoadYourAsyncScene(nextSceneIndex));
    }*/

    IEnumerator LoadYourAsyncScene(int index)
    {        
        if (newGame)
        {
            loadIcon1.SetActive(true);
            yesButton.gameObject.SetActive(false);
            noButton.gameObject.SetActive(false);
            startNewGameText.text = "LOADING GAME . . .";
        }                
        else
        {
            loadIcon2.SetActive(true);
        }

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(index);

        // yield to other processes until the scene is loaded
        while (!asyncLoad.isDone)
        {
            if (newGame)
                loadIcon1.transform.Rotate(0, 0, -rotationSpeed * Time.deltaTime);
            else
                loadIcon2.transform.Rotate(0, 0, -rotationSpeed * Time.deltaTime);
            yield return null;
        }

        // Do something here like enabling the play button or closing the splash/loading screen
    }

    //Close main menu -> open settings menu
    public void OpenSettings()
    {
        settingsOpen = true;
        mainMenu.SetActive(false);
        settingsMenu.gameObject.SetActive(true);
        StartCoroutine(AnimateNeurons());
    }

    //Close settings menu -> open main menu
    public void CloseSettings()
    {
        settingsOpen = false;
        mainMenu.SetActive(true);
        settingsMenu.gameObject.SetActive(false);
        StartCoroutine(AnimateNeurons());
    }

    public void OpenGraphicsSettings()
    {
        Debug.Log("graphics");
        graphicsOpen = true;
        musicOpen = false;
        controlsOpen = false;
    }
    public void OpenMusicSettings()
    {
        Debug.Log("bgm");
        graphicsOpen = false;
        musicOpen = true;
        controlsOpen = false;
    }
    public void OpenControlsSettings()
    {
        Debug.Log("controls");
        graphicsOpen = false;
        musicOpen = false;
        controlsOpen = true;
    }

    public void OpenKeybindings()
    {
        Debug.Log("Keybindings");
        graphicsOpen = false;
        musicOpen = false;
        controlsOpen = true;
        keybindingsOpen = true;

        ControllerKeyBindingsObject.SetActive(false);
    }

    public void CloseKeybindings()
    {
        Debug.Log("Keybindings");
        graphicsOpen = false;
        musicOpen = false;
        controlsOpen = true;
        keybindingsOpen = false;
    }

    public void OpenMouseAndKeyboardBindings()
    {
        controllerKeybindingsOpen = false;
        KeyboardKeyBindingsObject.SetActive(true);
        ControllerKeyBindingsObject.SetActive(false);
    }

    public void OpenControllerBindings()
    {
        Debug.Log("controllers");

        controllerKeybindingsOpen = true;
        KeyboardKeyBindingsObject.SetActive(false);
        ControllerKeyBindingsObject.SetActive(true);
    }
    public void CloseControllerBindings()
    {
        controllerKeybindingsOpen = false;
    }

    //Update text to slider value
    //Update Inputmanagers' mouse sensitivty to slider value
    public void textUpdate()
    {
        ///GRAPHICS
        //Quality
        switch (qualitySlider.value)
        {
            case 0:
                qualityText.text = "None";
                GraphicsValues.SetQuality(0);
                break;
            case 1:
                qualityText.text = "Low";
                GraphicsValues.SetQuality(2);
                break;
            case 2:
                qualityText.text = "Med";
                GraphicsValues.SetQuality(4);
                break;
            case 3:
                qualityText.text = "High";
                GraphicsValues.SetQuality(8);
                break;
        }

        //Brightness
        brightnessText.text = Mathf.RoundToInt(brightnessSlider.value * 10).ToString();
        GraphicsValues.SetBrightness(brightnessSlider.value * 100);

        //fov
        fieldOfViewText.text = fieldOfViewSlider.value.ToString();
        GraphicsValues.SetFieldOfView(fieldOfViewSlider.value);

        //Anti-Aliasing
        switch (antiAliasingSlider.value)
        {
            case 0:
                antiAliasingText.text = "None";
                GraphicsValues.SetAntiAliasing(0);
                break;
            case 1:
                antiAliasingText.text = "Low";
                GraphicsValues.SetAntiAliasing(2);
                break;
            case 2:
                antiAliasingText.text = "Med";
                GraphicsValues.SetAntiAliasing(4);
                break;
            case 3:
                antiAliasingText.text = "High";
                GraphicsValues.SetAntiAliasing(8);
                break;
        }

        ///AUDIO
        //Master
        masterVolumeText.text = Mathf.RoundToInt(masterVolumeSlider.value * 10).ToString();
        AudioSettings.SetMasterVolume(masterVolumeSlider.value);
        //bgm
        bgmVolumeText.text = Mathf.RoundToInt(bgmVolumeSlider.value * 10).ToString();
        AudioSettings.SetBGMVolume(bgmVolumeSlider.value * masterVolumeSlider.value);
        //coach
        coachVolumeText.text = Mathf.RoundToInt(coachVolumeSlider.value * 10).ToString();
        AudioSettings.SetCoachVolume(coachVolumeSlider.value * masterVolumeSlider.value);

        ///CONTROLS
        //Mouse sensitivity
        sensitivityText.text = Mathf.RoundToInt(sensitivitySlider.value * 10).ToString();
        InputManager.IM.mouseSensitivity = Mathf.RoundToInt(sensitivitySlider.value * 100);

    }

    IEnumerator AnimateNeurons()
    {
        float timeElapsed = 0;
        float lerpDuration = .5f;
        float neuronOneStartPosX = 0;
        float neuronOneEndPosX = 25;
        float neuronTwoStartPosX = 975;
        float neuronTwoEndPosX = 1065;
        float neuronThreeStartPosX = -998;
        float neuronThreeEndPosX = -1095;

        if (!animated)
        {
            while (timeElapsed < lerpDuration)
            {
                neuronOnePos.x = Mathf.Lerp(neuronOneStartPosX, neuronOneEndPosX, timeElapsed / lerpDuration);
                neuronTwoPos.x = Mathf.Lerp(neuronTwoStartPosX, neuronTwoEndPosX, timeElapsed / lerpDuration);
                neuronThreePos.x = Mathf.Lerp(neuronThreeStartPosX, neuronThreeEndPosX, timeElapsed / lerpDuration);
                timeElapsed += Time.deltaTime;

                neurons[0].transform.localPosition = neuronOnePos;
                neurons[1].transform.localPosition = neuronTwoPos;
                neurons[2].transform.localPosition = neuronThreePos;
                yield return null;
            }

            animated = true;
        }
        else
        {
            while (timeElapsed < lerpDuration)
            {
                neuronOnePos.x = Mathf.Lerp(neuronOneEndPosX, neuronOneStartPosX, timeElapsed / lerpDuration);
                neuronTwoPos.x = Mathf.Lerp(neuronTwoEndPosX, neuronTwoStartPosX, timeElapsed / lerpDuration);
                neuronThreePos.x = Mathf.Lerp(neuronThreeEndPosX, neuronThreeStartPosX, timeElapsed / lerpDuration);
                timeElapsed += Time.deltaTime;
                
                neurons[0].transform.localPosition = neuronOnePos;
                neurons[1].transform.localPosition = neuronTwoPos;
                neurons[2].transform.localPosition = neuronThreePos;
                yield return null;
            }

            animated = false;
        }
    }


    public IEnumerator FadeTextToFullAlpha(float t, Text i)
    {
        i.color = new Color(i.color.r, i.color.g, i.color.b, 0);
        while (i.color.a < 1.0f)
        {
            i.color = new Color(i.color.r, i.color.g, i.color.b, i.color.a + (Time.deltaTime / t));            
            yield return null;
        }

        fadingIn = false;
    }

    public IEnumerator FadeTextToZeroAlpha(float t, Text i)
    {
        i.color = new Color(i.color.r, i.color.g, i.color.b, 1);
        while (i.color.a > 0.0f)
        {
            i.color = new Color(i.color.r, i.color.g, i.color.b, i.color.a - (Time.deltaTime / t));
            yield return null;
        }

        fadingOut = true;
    }
}
