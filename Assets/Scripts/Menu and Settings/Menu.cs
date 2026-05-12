using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class Menu : MonoBehaviour
{
    //Scripts
    public InputManager im;
    public UIManager uim;
    /*public DialogManager dialogManager;*/

    //Canvas
    public Canvas menu;
    public Canvas settingsMenu;

    public GameObject settingsPanel;
    public EventSystem eventSystem;

    ///Texts
    public TMP_Text settingsTitle;
    //Controls
    public TMP_Text sensitivityText;
    //Graphics
    public TMP_Text qualityText;
    public TMP_Text brightnessText;
    public TMP_Text fieldOfViewText;
    public TMP_Text antiAliasingText;
    //Audio
    public TMP_Text masterVolumeText;
    public TMP_Text bgmVolumeText;
    public TMP_Text coachVolumeText;
    public TMP_Text effectsVolumeText;

    //Buttons
    public Button exitGameButton;
    public Button exitMenuButton;
    public Button settingsMenuButton;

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
    public Slider effectsVolumeSlider;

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

    //Called once before the first frame
    private void Start()
    {
        //Initiate script
        /*uim = GameObject.Find("Player").GetComponentInChildren<UIManager>();*/

        //Find objects
        /*sensitivitySliderObject = GameObject.Find("SensitivitySlider");
        sensitivitySlider = sensitivitySliderObject.GetComponent<Slider>();*/

        /*Debug.Log(sensitivitySlider.name);*/

        menu.gameObject.SetActive(false);        
        settingsMenu.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Menu"))
        {
            if (!Paused && !settingsOpen)
            {
                Paused = true;
                OpenMenu();
            }                
            else if (Paused && !settingsOpen)
            {
                Paused = false;
                CloseMenu();                
            }                
            else if (settingsOpen)
            {
                settingsOpen = false;
                CloseSettings();                
            }                
        }

        if (Time.timeScale > 0.0f)
            Paused = false;

        if (settingsOpen)
        {
            if (Input.GetButtonDown("NextSetting"))
            {
                if (graphicsOpen)
                    OpenMusicSettings();
                else if (musicOpen)
                    OpenControlsSettings();
                else if (controlsOpen)
                    OpenGraphicsSettings();
            }
            else if (Input.GetButtonDown("PrevSetting"))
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
    }

    public void OpenMenu()
    {
        settingsOpen = false;
        
        if (uim != null)
            uim.OpenUI();

        Time.timeScale = 0.0f;
        menu.gameObject.SetActive(true);

        //Set selected gameobject
        if (exitMenuButton != null && EventSystem.current.currentSelectedGameObject == null)
            EventSystem.current.SetSelectedGameObject(exitMenuButton.gameObject);
    }

    //Close the menu when pressing "no"
    public void CloseMenu()
    {
        Paused = false;
        Time.timeScale = 1.0f;

        if (uim != null)
            uim.CloseUi();         

        menu.gameObject.SetActive(false);
    }

    //Close main menu -> open settings menu
    public void OpenSettings()
    {
        settingsOpen = true;
        menu.gameObject.SetActive(false);
        settingsMenu.gameObject.SetActive(true);

        //Set selected gameobject
        if (graphicsSettingsObject != null && EventSystem.current.currentSelectedGameObject == null)
            EventSystem.current.SetSelectedGameObject(graphicsSettingsObject);
    }

    //Close settings menu -> open main menu
    public void CloseSettings()
    {
        settingsOpen = false;
        settingsMenu.gameObject.SetActive(false);
        menu.gameObject.SetActive(true);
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
                qualityText.text = "Low";
                GraphicsValues.SetQuality(0);
                break;
            case 1:
                qualityText.text = "Med";
                GraphicsValues.SetQuality(2);
                break;
            case 2:
                qualityText.text = "High";
                GraphicsValues.SetQuality(4);
                break;
            case 3:
                qualityText.text = "Ultra";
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
        switch(antiAliasingSlider.value)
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
        //Effects
        effectsVolumeText.text = Mathf.RoundToInt(effectsVolumeSlider.value * 10).ToString();
        AudioSettings.SetEffectsVolume(effectsVolumeSlider.value * masterVolumeSlider.value);

        ///CONTROLS
        //Mouse sensitivity
        sensitivityText.text = Mathf.RoundToInt(sensitivitySlider.value * 10).ToString();
        InputManager.IM.mouseSensitivity = Mathf.RoundToInt(sensitivitySlider.value * 100);
        
    }
}
