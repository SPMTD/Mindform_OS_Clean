using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class GameModeManager : MonoBehaviour
{
    [SerializeField]
    GameObject player;

    public PlayerMove playerMove;
    public TeleportScript teleportScript;
    public HeightController height;
    //Climbing
    public Climbing climbing;

    //One minute timer gamemode
    GamemodeTimer gamemodeTimer;

    //Sounds
    [SerializeField]
    AudioSource Neuroasis1;
    [SerializeField]
    AudioSource NeuroWhistle;

    [SerializeField]
    AudioClip standardMusic;
    [SerializeField]
    AudioClip nervousMusic;
    [SerializeField]
    AudioClip endingSound;

    bool standardMusicOn = false;

    [SerializeField]
    GameObject blueRoute;
    [SerializeField]
    GameObject redRoute;
    [SerializeField]
    GameObject yellowRoute;

    [SerializeField]
    GameObject routeOne;
    [SerializeField]
    GameObject routeTwo;
    [SerializeField]
    GameObject routeThree;
    [SerializeField]
    GameObject routeFour;
    [SerializeField]
    GameObject routeFive;
   
    public GameObject finishHoldOne;
    public GameObject finishHoldTwo;
    public GameObject finishHoldThree;
    public GameObject finishHoldFour;
    public GameObject finishHoldFive;

    public bool routeOneBool;
    public bool routeTwoBool;
    public bool routeThreeBool;

    public Vector3 oneMinuteStartPos;
    public Vector3 oneMinuteEndPos;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.Find("Player");
        playerMove = player.GetComponent<PlayerMove>();
        climbing = GameObject.Find("Arms").GetComponent<Climbing>();
        teleportScript = player.GetComponent<TeleportScript>();
        height = GameObject.Find("HeightMeter").GetComponent<HeightController>();
        gamemodeTimer = GetComponent<GamemodeTimer>();

        Neuroasis1 = GameObject.Find("NeuroasisV2").GetComponent<AudioSource>();

        oneMinuteStartPos = new Vector3(-81.9f, 1.5f, 347.5f);
        oneMinuteEndPos = new Vector3(18, .8f, 353.2f);
    }

    // Update is called once per frame
    void Update()
    {
        if (!gamemodeTimer.gamemodeActive)
        {
            routeOneBool = true;

            if (redRoute.activeSelf)
                redRoute.SetActive(false);
            if (yellowRoute.activeSelf)
                yellowRoute.SetActive(false);
            if (!blueRoute.activeSelf)
                blueRoute.SetActive(true);
        }
        if (climbing.grabbingLedge == true)
        {
            teleportScript.TeleportPlayer(oneMinuteStartPos);
            gamemodeTimer.gamemodeActive = true;

            //Set routes
            routeOneBool = true;
            routeTwoBool = false;
            routeThreeBool = false;

            blueRoute.SetActive(true);
            redRoute.SetActive(false);
            yellowRoute.SetActive(false);

            gamemodeTimer.timerTime = 300;
        }
        else if (climbing.leftUnderclingHold || climbing.rightUnderclingHold)
        {
            if (height.height < 10 && player.transform.position.x > 1f)
            {
                teleportScript.TeleportPlayer(oneMinuteStartPos);
                gamemodeTimer.gamemodeActive = true;

                //Set routes
                routeOneBool = false;
                routeTwoBool = true;
                routeThreeBool = false;

                blueRoute.SetActive(false);
                redRoute.SetActive(true);
                yellowRoute.SetActive(false);

                //Reset timer
                gamemodeTimer.timerTime = 300;
            }
        }
        else if (climbing.leftCrimpHold || climbing.rightCrimpHold)
        {
            if (height.height < 10 && player.transform.position.x > 1f)
            {
                teleportScript.TeleportPlayer(oneMinuteStartPos);
                gamemodeTimer.gamemodeActive = true;

                //Set routes
                routeOneBool = false;
                routeTwoBool = false;
                routeThreeBool = true;

                blueRoute.SetActive(false);
                redRoute.SetActive(false);
                yellowRoute.SetActive(true);

                //Reset timer
                gamemodeTimer.timerTime = 300;
            }
        }

        //DONT FIX THIS
        if (gamemodeTimer.timerTime <= .35f)
            BlowWhistle();

        if (gamemodeTimer.timerTime <= 0.05f)
        {            
            teleportScript.TeleportPlayer(oneMinuteEndPos);            
            gamemodeTimer.gamemodeActive = false;
            gamemodeTimer.timerTime = 60;

            blowingWhistle = false;
        }
    }

    private void LateUpdate()
    {
        if (Neuroasis1 == null)
            Neuroasis1 = GameObject.Find("NeuroasisV2").GetComponent<AudioSource>();
        else
            CheckMusic();
    }

    public void StartOneMinuteMode()
    {
        teleportScript.TeleportPlayer(oneMinuteStartPos);
        gamemodeTimer.gamemodeActive = true;

        gamemodeTimer.timerTime = 60;
    }

    void CheckMusic()
    {
        if (gamemodeTimer.gamemodeActive && standardMusicOn)
        {
            Neuroasis1.clip = nervousMusic;
            Neuroasis1.Play();
            Debug.Log("Check2");

            standardMusicOn = false;
        }
        else if (!gamemodeTimer.gamemodeActive && !standardMusicOn)
        {            
            Neuroasis1.clip = standardMusic;
            Neuroasis1.Play();
            Debug.Log("Check3");

            standardMusicOn = true;
        }
        else 
            return;
    }

    bool blowingWhistle;
    void BlowWhistle()
    {
        if (!blowingWhistle)
        {
            //Play a whistle sound
            NeuroWhistle.clip = endingSound;
            NeuroWhistle.Play();

            blowingWhistle = true;
        }
    }

    void CheckFinish()
    {
         
    }
}
