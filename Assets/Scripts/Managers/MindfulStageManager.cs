using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MindfulStageManager : MonoBehaviour
{
    //Scripts
    PlayerMove playerMove;
    CheckArea checkArea;
    [SerializeField]
    connectSuntoVolumeFogURP connectSuntoVolumeFog;

    //Waterfilter
    [SerializeField]
    Canvas waterFilter;

    //Stages
    [SerializeField]
    GameObject DifficultSectionOne;
    [SerializeField]
    GameObject MindfulSectionOne;
    [SerializeField]
    GameObject DifficultSectionTwo;
    [SerializeField]
    GameObject MindfulSectionTwo;

    //AudioSources
    [SerializeField]
    AudioSource[] audioSources;

    public bool underwater;

    // Start is called before the first frame update
    void Start()
    {
        //Instatiate playermove
        if (GameObject.Find("Player") != null)
        {
            playerMove = GameObject.Find("Player").GetComponent<PlayerMove>();
            checkArea = GameObject.Find("Player").GetComponent<CheckArea>();
            connectSuntoVolumeFog = GameObject.Find("Main Camera").GetComponent<connectSuntoVolumeFogURP>();
        }

        //Check initial playerPos
        if (playerMove != null)
        {
            if (playerMove.player.position.z > 220)
            {
                //Possibly visible from where player is standing
                MindfulSectionTwo.SetActive(true);

                if (playerMove.player.position.y < 75)
                {
                    waterFilter.gameObject.SetActive(true);
                    audioSources[0].Stop();
                    audioSources[1].Stop();
                    audioSources[2].Stop();
                }                    

            }
            else
            {
                //Not visible
                /*MindfulSectionTwo.SetActive(false);*/
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        //Check initial playerPos
        if (playerMove != null)
        {
            /*//Make sure low gravity is on if player spawns in first mindful stage
            if (playerMove.player.position.x < 125 && playerMove.player.position.z < 110 && !checkArea.antiGravity)
            {
                checkArea.antiGravity = true;
            }
            */

            if (playerMove.player.position.z > 115 && connectSuntoVolumeFog.startDistance < 200)
            {
                Debug.Log("adding to start distance");
                connectSuntoVolumeFog.startDistance = 200;
            }
            else if (playerMove.player.position.z < 115 && connectSuntoVolumeFog.startDistance > 75)
            {
                Debug.Log("Removing from start distance");
                connectSuntoVolumeFog.startDistance = 75;
            }

            //Make sure low gravity and waterfilter are on if the player spawns underwater
            if (playerMove.player.position.z > 220 && playerMove.player.position.z < 700 && playerMove.player.position.y < 75 && !waterFilter.gameObject.activeSelf)
            {
                waterFilter.gameObject.SetActive(true);
                checkArea.antiGravity = true;
                audioSources[0].Stop();
                audioSources[1].Stop();
                audioSources[2].Stop();
            }          
            else if (waterFilter != null && playerMove.player.position.z < 220 && waterFilter.gameObject.activeSelf)
            {
                waterFilter.gameObject.SetActive(false);
            }

            //Make sure final underwater stage loads when player is there
            if (playerMove.player.position.z > 220 && !MindfulSectionTwo.activeSelf)
            {
                //Possibly visible from where player is standing
                MindfulSectionTwo.SetActive(true);                
            }
            //Make sure final underwater stage doesn't load if player isn't there
            else if (playerMove.player.position.z < 220 && MindfulSectionTwo.activeSelf)
            {
                //Not visible
                /*MindfulSectionTwo.SetActive(false);*/
            }


        }
    }
}
