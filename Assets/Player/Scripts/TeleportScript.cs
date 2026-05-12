using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

public class TeleportScript : MonoBehaviour
{
    //Scripts
    PlayerMove playerMove;
    Climbing climbing;
    Arms arms;
    Menu menu;
    SavePoints savePoints;
    UIManager uim;
    DialogManager dialogManager;
    GameModeManager gmm;

    //Teleport filter canvas
    public Canvas teleportFilterCanvas;
    public Image filterImage;


    //Objects
    GameObject player;
    GameObject teleportMarker;
    public GameObject startingPoint;
    public List<GameObject> savePointTeleportMarker;
    //Stadium stage
    public GameObject stadiumStageSpawnMarker;
    //Mindfull stage
    public GameObject mindfulStageSpawnMarker;
    public GameObject mindfulForestMarker;
    public GameObject mindfulCanyonMarker;
    public GameObject mindfulLakeMarker;
    //Neuroasis
    public GameObject inBetweenSpawnMarker;
    //Value stage
    public GameObject valueStageSpawnMarker;
    public GameObject chainTeleportMarker;
    //Tutorial
    public GameObject tutorialTeleportMarker;


    //Dev teleport
    public GameObject devTeleportMarker;

    //Vectors
    Vector3 teleportMarkerPosition;
    Vector3 savePointPositioning;

    //Floats
    float highestHeight = 0;

    bool startedOnStartingPos;

    // Start is called before the first frame update
    void Start()
    {
        //Create instances of scripts
        playerMove = GetComponent<PlayerMove>();
        climbing = GetComponentInChildren<Climbing>();
        arms = GetComponentInChildren<Arms>();
        menu = GetComponent<Menu>();
        savePoints = GetComponent<SavePoints>();
        uim = GetComponent<UIManager>();

        if (SceneManager.GetActiveScene().name == "ArcadeMode")
            gmm = GameObject.Find("Gamemodes").GetComponent<GameModeManager>();

        /*gpc = GetComponent<GroundPlacementController>();*/
        dialogManager = GameObject.Find("Dialog").GetComponent<DialogManager>();

        //Create instances of objects
        player = GameObject.Find("Player");

        //Video player
        teleportFilterCanvas = GameObject.Find("TeleportFilter").GetComponent<Canvas>();
        filterImage = teleportFilterCanvas.GetComponentInChildren<Image>();

        teleportMarker = GameObject.Find("TeleportMarker");
        //Stadium stage markers
        stadiumStageSpawnMarker = GameObject.Find("SpawnTeleportMarker");
        //Mindful stage markers
        mindfulStageSpawnMarker = GameObject.Find("MindfulLevelTeleport");
        mindfulForestMarker = GameObject.Find("MindfulForestMarker");
        mindfulCanyonMarker = GameObject.Find("MindfulCanyonMarker");
        mindfulLakeMarker = GameObject.Find("MindfulLakeMarker");
        //Neuroasis marker
        /*inBetweenSpawnMarker = GameObject.Find("InbetweenTeleport");*/
        //Value stage markers
        valueStageSpawnMarker = GameObject.Find("ValueTeleport");
        chainTeleportMarker = GameObject.Find("ChainTeleportMarker");
        //starting point
        startingPoint = GameObject.Find("StartingPoint");
        //Tutorial marker
        tutorialTeleportMarker = GameObject.Find("TutorialTeleport");


        //Dev teleport
        devTeleportMarker = GameObject.Find("DevTeleport");

        teleportFilterCanvas.gameObject.SetActive(false);
        filterImage.gameObject.SetActive(false);

        for (int i = 1; i < 4; i++)
        {
            GameObject tempObject = GameObject.Find("SavePointTeleportMarker" + i);
            savePointTeleportMarker.Add(tempObject);
        }

        //Set teleport position to teleportmarker.transform.position
        /*teleportMarkerPosition = teleportMarker.transform.position;*/

        if (PlayerPrefs.HasKey("SavedProgress"))
        {
            savePointPositioning = new Vector3(PlayerPrefs.GetFloat("lastPlayerPosX"), PlayerPrefs.GetFloat("lastPlayerPosY"), PlayerPrefs.GetFloat("lastPlayerPosZ"));
            if (savePointPositioning != new Vector3(0, 0, 0))
                TeleportPlayer(savePointPositioning);
            else
            {
                if (SceneManager.GetActiveScene().name == "TutorialMain")
                {
                    playerMove.player.transform.rotation = tutorialTeleportMarker.transform.rotation;
                    TeleportPlayer(tutorialTeleportMarker.transform.position);
                }
                if (SceneManager.GetActiveScene().name == "LevelOne")
                {
                    playerMove.player.transform.rotation = mindfulStageSpawnMarker.transform.rotation;
                    TeleportPlayer(mindfulStageSpawnMarker.transform.position);
                }
                if (SceneManager.GetActiveScene().name == "LevelTwo")
                {
                    playerMove.player.transform.rotation = valueStageSpawnMarker.transform.rotation;
                    TeleportPlayer(valueStageSpawnMarker.transform.position);
                }
                if (SceneManager.GetActiveScene().name == "LevelThree")
                {
                    playerMove.player.transform.rotation = startingPoint.transform.rotation;
                    TeleportPlayer(startingPoint.transform.position);
                }
                if (SceneManager.GetActiveScene().name == "ArcadeMode")
                {
                    TeleportPlayer(gmm.oneMinuteEndPos);
                }
            }
        }
        else
        {
            if (SceneManager.GetActiveScene().name == "TutorialMain")
            {
                playerMove.player.transform.rotation = tutorialTeleportMarker.transform.rotation;
                TeleportPlayer(tutorialTeleportMarker.transform.position);
            }
            if (SceneManager.GetActiveScene().name == "LevelOne")
            {
                playerMove.player.transform.rotation = mindfulStageSpawnMarker.transform.rotation;
                TeleportPlayer(mindfulStageSpawnMarker.transform.position);
            }
            if (SceneManager.GetActiveScene().name == "LevelTwo")
            {
                playerMove.player.transform.rotation = valueStageSpawnMarker.transform.rotation;
                TeleportPlayer(valueStageSpawnMarker.transform.position);
            }
            if (SceneManager.GetActiveScene().name == "LevelThree")
            {
                playerMove.player.transform.rotation = startingPoint.transform.rotation;
                TeleportPlayer(startingPoint.transform.position);
            }
            if (SceneManager.GetActiveScene().name == "ArcadeMode")
            {
                TeleportPlayer(gmm.oneMinuteEndPos);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        //Check wether UI is active
        if (!uim.UIIsActive)
        {
            //Reset to latest save point ---- THIS WILL BE THE ONLY ONE STAYING IN THE GAME
            if (Input.GetButtonDown("reset"))
            {
                if (SceneManager.GetActiveScene().name != "ArcadeMode")
                    TeleportPlayer(new Vector3(UserSession.lastPlayerPosX, UserSession.lastPlayerPosY, UserSession.lastPlayerPosZ));
                else if (SceneManager.GetActiveScene().name == "ArcadeMode")
                    TeleportPlayer(new Vector3(UserSession.lastPlayerPosX, UserSession.lastPlayerPosY, UserSession.lastPlayerPosZ));
                else if (gmm.routeOneBool || gmm.routeTwoBool || gmm.routeThreeBool)
                {
                    gmm.StartOneMinuteMode();   
                }
            }                
            
            //check for when the player presses on the "1" key --> JUST FOR DEV PURPOSES
            //TUTORIAL
            /*if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                TeleportPlayer(tutorialTeleportMarker.transform.position);
            }
            
            //MINDFULL STAGE
            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                TeleportPlayer(mindfulStageSpawnMarker.transform.position);
            }
            //MINDFULL STAGE FOREST
            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                TeleportPlayer(mindfulForestMarker.transform.position);
            }
            //MINDFULL STAGE CANYON
            if (Input.GetKeyDown(KeyCode.Alpha4))
            {
                TeleportPlayer(mindfulCanyonMarker.transform.position);
            }
            //MINDFULL STAGE LAKE
            if (Input.GetKeyDown(KeyCode.Alpha5))
            {
                TeleportPlayer(mindfulLakeMarker.transform.position);
            }
            //VALUE STAGE
            if (Input.GetKeyDown(KeyCode.Alpha6))
            {
                TeleportPlayer(valueStageSpawnMarker.transform.position);
            }
            //VALUE STAGE CHAINS
            if (Input.GetKeyDown(KeyCode.Alpha7))
            {
                TeleportPlayer(chainTeleportMarker.transform.position);
            }
            //STADIUM STAGE
            if (Input.GetKeyDown(KeyCode.Alpha8))
            {
                TeleportPlayer(startingPoint.transform.position);
            }

            // DEV TELEPORT
            if (Input.GetKeyDown(KeyCode.PageUp))
            {
                TeleportPlayer(devTeleportMarker.transform.position);
            }*/
        }

        if (playerMove.teleport && !UserSession.tutorial && SceneManager.GetActiveScene().name != "ArcadeMode")
        {
            playerMove.teleport = false;

            if (highestHeight < 32.3f)
                TeleportPlayer(savePointTeleportMarker[0].transform.position);
            if (highestHeight > 32.3f && highestHeight < 65f)
                TeleportPlayer(savePointTeleportMarker[1].transform.position);
            if (highestHeight > 65f && highestHeight < 105f)
                TeleportPlayer(savePointTeleportMarker[2].transform.position);
            if (highestHeight > 105f)
                TeleportPlayer(teleportMarkerPosition);
        }

        /*if (teleportFilterCanvas = null)
        {
            Destroy(teleportFilterCanvas);
            Destroy(filterImage);
            teleportFilterCanvas = GameObject.Find("TeleportFilter").GetComponent<Canvas>();
            filterImage = teleportFilterCanvas.GetComponentInChildren<Image>();
        }*/


        /*if (!PlayerPrefs.HasKey("SavedProgress") && !startedOnStartingPos)
        {
            TeleportPlayer(tutorialTeleportMarker.transform.position);

            startedOnStartingPos = true;
        }*/
    }

    public void TeleportPlayerToStage(string level)
    {
        switch (level)
        {
            case "mindfulStage":
                TeleportPlayer(mindfulStageSpawnMarker.transform.position);
                break;
            case "valueStage":
                TeleportPlayer(valueStageSpawnMarker.transform.position);
                break;
            case "finalStage":
                TeleportPlayer(startingPoint.transform.position);
                break;
            case "neuroasis":
                TeleportPlayer(inBetweenSpawnMarker.transform.position);
                break;
        }
    }

    /// <summary>
    /// Function to teleport player to given location
    /// </summary>
    public void TeleportPlayer(Vector3 pos)
    {
        //Turn on filter        
        Color tempColor = new Color(filterImage.color.r, filterImage.color.g, filterImage.color.b, 1f);
        filterImage.color = tempColor;

        teleportFilterCanvas.gameObject.SetActive(true);
        filterImage.gameObject.SetActive(true);

        //Turn off scripts so nothing can prevent the teleport
        player.SetActive(false);
        playerMove.rb.velocity = new Vector3(0,0,0);
        playerMove.rb.Sleep();
        arms.DeleteHand(true);
        arms.DeleteHand(false);
        playerMove.enabled = false;
        climbing.enabled = false;
        arms.enabled = false;
        menu.enabled = false;
        savePoints.enabled = false;
        uim.enabled = false;
        /*dialogManager.enabled = false;*/

        //Teleport the player
        player.transform.position = pos;
        

        //Turn on scripts so nothing can prevent the player playing again.
        player.SetActive(true);
        playerMove.enabled = true;
        climbing.enabled = true;
        arms.enabled = true;
        menu.enabled = true;
        savePoints.enabled = true;
        uim.enabled = true;
        /*dialogManager.enabled = true;*/

        Debug.Log(pos);

        StartCoroutine(TurnOffTeleportFilter());
    }

    IEnumerator TurnOffTeleportFilter()
    {       
        /*if (teleportFilterCanvas = null)
        {
            Destroy(teleportFilterCanvas);
            teleportFilterCanvas = GameObject.Find("TeleportFilter").GetComponent<Canvas>();
            filterImage = teleportFilterCanvas.GetComponentInChildren<Image>();
        }*/

        float FadeRate = .8f;
        float targetAlpha = 0.0001f;
        Color curColor = filterImage.color;
        while (Mathf.Abs(curColor.a - targetAlpha) > 0.0001f)
        {
            curColor.a = Mathf.Lerp(curColor.a, targetAlpha, FadeRate * Time.deltaTime);
            filterImage.color = curColor;
            yield return null;
        }        

        if (curColor.a < 0.0001f)
        {
            teleportFilterCanvas.gameObject.SetActive(false);
            filterImage.gameObject.SetActive(false);
        }

    }

}
