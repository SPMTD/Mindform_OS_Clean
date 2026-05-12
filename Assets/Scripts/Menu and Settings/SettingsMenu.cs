using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField]
    Menu menu;

    //Graphics settings
    public Camera mainCamera;
    UniversalAdditionalCameraData universalAdditionalCameraData;
    public Light tutorialDirectionalLight, mindfulDirectionalLight, value1DirectionalLight, value2DirectionalLight;

    //Audio settings
    [SerializeField]
    public AudioSource footstepsAudio, leftHandAudio, rightHandAudio, dialogAudio, tutorialAudio, mindful1Audio, mindful2Audio, mindful3Audio, mindful4Audio, valueAudio, final1Audio, final2Audio;
    public List<AudioSource> bgmSources = new List<AudioSource>();
    public List<AudioSource> effectSources = new List<AudioSource>();

    public bool demo;

    // Start is called before the first frame update
    void Awake()
    {
        if (UserSession.coachingLinesCount < 3)
            QualitySettings.SetQualityLevel(5, true);

        if (demo)
        {
            //Add the individual audiosources to a list
            bgmSources.AddRange(new List<AudioSource> {
                tutorialAudio,
                mindful1Audio
            });

            effectSources.AddRange(new List<AudioSource>
            {
                footstepsAudio,
                leftHandAudio,
                rightHandAudio
            });
        }
        else
        {
            if (SceneManager.GetActiveScene().name == "TutorialMain")
            {
                //Add the individual audiosources to a list
                bgmSources.AddRange(new List<AudioSource> {
                    tutorialAudio                
                });
            }
            else if (SceneManager.GetActiveScene().name == "LevelOne")
            {
                //Add the individual audiosources to a list
                bgmSources.AddRange(new List<AudioSource> {
                    mindful1Audio,
                    mindful2Audio,
                    mindful3Audio,
                    mindful4Audio
                });
            }
            else if (SceneManager.GetActiveScene().name == "LevelTwo")
            {
                //Add the individual audiosources to a list
                bgmSources.AddRange(new List<AudioSource> {
                    valueAudio
                });
            }
            else if (SceneManager.GetActiveScene().name == "LevelThree")
            {
                //Add the individual audiosources to a list
                bgmSources.AddRange(new List<AudioSource> {                    
                    final1Audio,
                    final2Audio
                });
            }
            
            effectSources.AddRange(new List<AudioSource>
            {
                footstepsAudio,
                leftHandAudio,
                rightHandAudio
            });
        }
       

        universalAdditionalCameraData = mainCamera.GetUniversalAdditionalCameraData();
        
    }

    // Update is called once per frame
    void Update()
    {
        //Make sure the bgm audiosources are the right volume if active
        foreach (AudioSource source in bgmSources)
        {
            if (source != null)
            {
                if (source.isActiveAndEnabled && source.volume != AudioSettings.bgmVolume)
                {
                    source.volume = AudioSettings.bgmVolume;
                }
            }            
        }

        //Make sure the footsteps audio is the right volume if active
        foreach (AudioSource source in effectSources)
        {
            if (source != null)
            {
                if (source.isActiveAndEnabled && source.volume != AudioSettings.effectsVolume)
                {
                    source.volume = AudioSettings.effectsVolume;
                }
            }                
        }              

        //Make sure the coach audio is the right volume if active
        if (dialogAudio != null)
            if (dialogAudio.isActiveAndEnabled && dialogAudio.volume != AudioSettings.dialogVolume)
                dialogAudio.volume = AudioSettings.dialogVolume;


        ///GRAPHICS
        //Quality
        switch (GraphicsValues.Quality)
        {
            case 0:
                if (QualitySettings.GetQualityLevel() != 1)
                    QualitySettings.SetQualityLevel(1, true);
                break;
            case 2:
                if (QualitySettings.GetQualityLevel() != 2)
                    QualitySettings.SetQualityLevel(2, true);
                break;
            case 4:
                if (QualitySettings.GetQualityLevel() != 3)
                    QualitySettings.SetQualityLevel(3, true);
                break;
            case 8:
                if (QualitySettings.GetQualityLevel() != 5)
                    QualitySettings.SetQualityLevel(5, true);
                break;
        }
        //FOV
        if (mainCamera != null)
            if (mainCamera.isActiveAndEnabled && mainCamera.fieldOfView != GraphicsValues.FieldofView)
                mainCamera.fieldOfView = GraphicsValues.FieldofView;

        //Anti-Aliasing
        switch (GraphicsValues.AntiAliasing)
        {
            case 0:
                universalAdditionalCameraData.antialiasing = AntialiasingMode.None;
                break;
            case 2:
                universalAdditionalCameraData.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
                universalAdditionalCameraData.antialiasingQuality = AntialiasingQuality.Low;
                break;
            case 4:
                universalAdditionalCameraData.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
                universalAdditionalCameraData.antialiasingQuality = AntialiasingQuality.Medium;
                break;
            case 8:
                universalAdditionalCameraData.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
                universalAdditionalCameraData.antialiasingQuality = AntialiasingQuality.High;
                break;
        }
        
    }

    public void SetValues()
    {

    }
}
