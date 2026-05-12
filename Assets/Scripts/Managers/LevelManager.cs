using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    //Scripts
    public connectSuntoVolumeFogURP connectSuntoVolumeFog;

    //Player
    GameObject player;
    Camera mainCam;

    //Levels
    GameObject mindfulnessLevel;
    GameObject valueLevel;
    GameObject tutorialLevel;
    GameObject finalLevel;

    //Directional lights
    [SerializeField]
    Light tutorialLight;
    [SerializeField]
    Light mindfulLight;
    [SerializeField]
    Light valueLight;
    [SerializeField]
    Light finalLight;

    //Skyboxes
    [SerializeField]
    Material mindfullSkyBox;
    [SerializeField]
    Material valueSkyBox;
    [SerializeField]
    Material brainSkyBox;
    [SerializeField]
    Material finalSkyBox;

    // Start is called before the first frame update
    void Start()
    {
        //Instantiate objects
        player = GameObject.Find("Player");
        mainCam = GameObject.Find("Main Camera").GetComponent<Camera>();

        //Instantiate levels
        mindfulnessLevel = GameObject.Find("Mindfulness Stage");
        valueLevel = GameObject.Find("Value Stage");
        tutorialLevel = GameObject.Find("Tutorial Stage");
        finalLevel = GameObject.Find("Final Stage");
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (player.transform.position.x <= -9000)
        {
            mindfulnessLevel.SetActive(false);
            valueLevel.SetActive(false);
            tutorialLevel.SetActive(false);

            if (!finalLevel.activeSelf)
            {
                finalLevel.SetActive(true);
                RenderSettings.skybox = finalSkyBox;
                
            }

            connectSuntoVolumeFog.sun = finalLight.transform;
            connectSuntoVolumeFog._startDistance = 400;

            if (mainCam.farClipPlane < 1500)
                mainCam.farClipPlane = 1500;

        }
        else if (player.transform.position.x > -8000 && player.transform.position.x < -4000)
        {
            mindfulnessLevel.SetActive(false);
            valueLevel.SetActive(false);
            finalLevel.SetActive(false);


            if (!tutorialLevel.activeSelf)
            {
                tutorialLevel.SetActive(true);
                RenderSettings.skybox = brainSkyBox;
                
            }
            connectSuntoVolumeFog.sun = tutorialLight.transform;
            connectSuntoVolumeFog._startDistance = 150;

            if (mainCam.farClipPlane > 500)
                mainCam.farClipPlane = 500;

        }
        else if (player.transform.position.x > -4000 && player.transform.position.x < 500)
        {
            valueLevel.SetActive(false);
            finalLevel.SetActive(false);
            tutorialLevel.SetActive(false);

            if (!mindfulnessLevel.activeSelf)
            {
                mindfulnessLevel.SetActive(true);
                RenderSettings.skybox = mindfullSkyBox;
                
            }

            connectSuntoVolumeFog.sun = mindfulLight.transform;
            connectSuntoVolumeFog._startDistance = 175;

            if (mainCam.farClipPlane < 1500)
                mainCam.farClipPlane = 1500;

        }
        else if (player.transform.position.x > 2500)
        {
            mindfulnessLevel.SetActive(false);
            finalLevel.SetActive(false);
            tutorialLevel.SetActive(false);

            if (!valueLevel.activeSelf)
            {
                valueLevel.SetActive(true);
                RenderSettings.skybox = valueSkyBox;
                
            }
            connectSuntoVolumeFog.sun = valueLight.transform;
            connectSuntoVolumeFog._startDistance = 350;

            if (mainCam.farClipPlane < 1500)
                mainCam.farClipPlane = 1500;

        }
    }
}
