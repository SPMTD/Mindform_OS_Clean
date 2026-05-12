using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CheckArea : MonoBehaviour
{
    PlayerMove playerMove;
    TeleportScript teleportScript;
    public CoachDialogManager coachDialogManager;
    public EnemyDialogManager enemyDialogManager;
    public AudioSourceManager audioSourceManager;
    public connectSuntoVolumeFogURP connectSuntoVolumeFog;
    public SettingsMenu settingsMenu;

    public Canvas waterFilter;

    GameObject player;
    GameObject tutorialTeleportMarker;

    Transform playerBody;
    Rigidbody rigidbody;

    public LayerMask areaTriggers;
    public LayerMask tutorialTeleporter;

    public bool antiGravity = false;
    public bool hasFallen = false;
    public bool shootUp = false;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.Find("Player");
        teleportScript = player.GetComponent<TeleportScript>();

        /*coachDialogManager = GameObject.Find("Dialog").GetComponent<CoachDialogManager>();*/

        tutorialTeleportMarker = GameObject.Find("TutorialLink");

        playerMove = player.GetComponent<PlayerMove>();
        rigidbody = player.GetComponent<Rigidbody>();

        playerBody = player.transform;

        if (waterFilter != null)
            waterFilter.gameObject.SetActive(false);
    }
    private void Update()
    {
        if (antiGravity)
        {
            rigidbody.drag = .1f;
            rigidbody.angularDrag = .1f;
            rigidbody.mass = 1f;

            rigidbody.useGravity = false;

            //Extra gravity
            rigidbody.AddForce(Vector3.down * Time.deltaTime * 100);
        }
        else
        {
            rigidbody.drag = 1.25f;
            rigidbody.angularDrag = .625f;
            rigidbody.mass = 1f;

            rigidbody.useGravity = true;
        }

        if (shootUp)
        {
            //Shoot the player up
            rigidbody.AddForce(Vector3.up * Time.deltaTime * 300);
        }
    }

    void LateUpdate()
    {
        //Check for anti-gravity area trigger
        /*Debug.DrawRay(rigidbody.transform.position, playerMove.playerCam.transform.forward, Color.green, 100, true);*/

        RaycastHit hit;
        if (Physics.Raycast(playerMove.rb.transform.position, playerMove.playerCam.transform.forward, out hit, 2f, areaTriggers))
        {
            Debug.Log("Hit collider");

            switch (hit.collider.tag)
            {
                case "AntiGravityArea":
                    antiGravity = true;
                    break;
                case "NormalGravityArea":
                    antiGravity = false;
                    break;
                case "TutorialTeleporter":
                    SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 1);
                    break;
                case "TutorialMarker":
                    ProgressManager.finishedTutorial = true;
                    AchievementManager.UnlockAchievement("ACH_FINISH_TUTORIAL");
                    ProgressManager.currentLevel = "mindfulStage";
                    break;
                case "MindfulMarker":
                    shootUp = true;
                    ProgressManager.finishedMindfulStage = true;                    
                    AchievementManager.UnlockAchievement("ACH_FINISH_MINDFULSTAGE");
                    ProgressManager.currentLevel = "valueStage";
                    StartCoroutine(SendToNextLevel("mindful"));
                    break;
                case "ValueMarker":
                    shootUp = true;
                    ProgressManager.finishedValueStage = true;
                    AchievementManager.UnlockAchievement("ACH_FINISH_VALUESTAGE");
                    ProgressManager.currentLevel = "finalStage";
                    StartCoroutine(SendToNextLevel("value"));
                    break;
                case "FinalMarker":
                    shootUp = true;
                    ProgressManager.finishedFinalStage = true;
                    AchievementManager.UnlockAchievement("ACH_FINISH_FINALSTAGE");
                    AchievementManager.UnlockAchievement("ACH_FINISH_GAME");
                    ProgressManager.currentLevel = "mindfulStage";
                    StartCoroutine(SendToNextLevel("final"));
                    break;
                case "ProgressDialogTrigger":
                    hit.collider.gameObject.SetActive(false);
                    hasFallen = false;
                    coachDialogManager.TriggerNewDialog("progress");
                    break;
                case "EncouragementDialogTrigger":
                    hit.collider.gameObject.SetActive(false);
                    hasFallen = false;
                    coachDialogManager.TriggerNewDialog("encouragement");
                    break;
                case "FallTrigger":
                    hit.collider.gameObject.SetActive(false);
                    hasFallen = true;
                    enemyDialogManager.TriggerEnemyDialog();
                    StartCoroutine(ResetEnemyColliders(hit));
                    break;
                case "AudioSourceTrigger":
                    audioSourceManager.CheckAreaResults(hit);
                    hit.collider.gameObject.SetActive(false);
                    break;
                case "WaterTrigger":
                    if (!antiGravity)
                    {
                        antiGravity = true;
                        waterFilter.gameObject.SetActive(true);
                    }                    
                    else
                    {
                        antiGravity = false;
                        waterFilter.gameObject.SetActive(false);
                    }
                    break;
            }

            if (hit.collider.tag != "TutorialTeleporter")
                hit.collider.gameObject.SetActive(false);
        }

        //Check below player
        RaycastHit antiGravityBelowHit;
        if (Physics.Raycast(playerMove.rb.transform.position, -playerMove.rb.transform.up, out antiGravityBelowHit, 4f, areaTriggers))
        {
            Debug.Log(antiGravityBelowHit.collider.tag);

            if (antiGravityBelowHit.collider.tag == "AntiGravityArea")
            {
                antiGravity = true;
            }

            if (antiGravityBelowHit.collider.tag == "Teleporter")
            {
                teleportScript.TeleportPlayer(new Vector3(15, 0, 355));
            }

            if (antiGravityBelowHit.collider.tag == "TutorialTeleporter")
            {
                ProgressManager.finishedTutorial = true;
                AchievementManager.UnlockAchievement("ACH_FINISH_TUTORIAL");                
                StartCoroutine(SendToNextLevel("mindful"));
            }                

            if (antiGravityBelowHit.collider.tag == "MindfulMarker")
            {
                shootUp = true;
                ProgressManager.finishedMindfulStage = true;
                AchievementManager.UnlockAchievement("ACH_FINISH_MINDFULSTAGE");
                ProgressManager.currentLevel = "valueStage";
                StartCoroutine(SendToNextLevel("value"));
            }

            if (antiGravityBelowHit.collider.tag == "ProgressDialogTrigger")
            {
                antiGravityBelowHit.collider.gameObject.SetActive(false);
                coachDialogManager.TriggerNewDialog("progress");
            }

            if (antiGravityBelowHit.collider.tag == "FallTrigger")
            {
                coachDialogManager.gaveChance = false;
                antiGravityBelowHit.collider.gameObject.SetActive(false);
                hasFallen = true;
                enemyDialogManager.TriggerEnemyDialog();                
                StartCoroutine(ResetEnemyColliders(antiGravityBelowHit));                
            }

            if (antiGravityBelowHit.collider.tag == "AudioSourceTrigger")
            {
                audioSourceManager.CheckAreaResults(antiGravityBelowHit);
                antiGravityBelowHit.collider.gameObject.SetActive(false);
            }

            if (antiGravityBelowHit.collider.tag == "WaterTrigger")
            {
                if (!antiGravity)
                {
                    antiGravity = true;
                    waterFilter.gameObject.SetActive(true);
                }
                else
                {
                    antiGravity = false;
                    StartCoroutine(TurnOffWaterFilter());
                }
            }

            if (antiGravityBelowHit.collider.tag != "Teleporter")
                antiGravityBelowHit.collider.gameObject.SetActive(false);
        }
    }

    IEnumerator ResetEnemyColliders(RaycastHit hit)
    {
        yield return new WaitForSeconds(25f);

        hit.collider.gameObject.SetActive(true);
    }

    IEnumerator SendToNextLevel(string level)
    {
        yield return new WaitForSeconds(.5f);

        shootUp = false;

        if (settingsMenu.effectSources != null)
            settingsMenu.effectSources.Clear();

        switch (level)
        {
            case "mindful":                
                SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 1);
                break;
            case "value":                
                SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 1);
                break;
            case "final":
                /*teleportScript.TeleportPlayerToStage("neuroasis");*/
                break;
        }
    }

    IEnumerator TurnOffWaterFilter()
    {
        //Filter
        Image filterImage = waterFilter.GetComponentInChildren<Image>();

        float FadeRate = .8f;
        float targetAlpha = 0.0001f;
        Color curColor = waterFilter.GetComponentInChildren<Image>().color;
        while (Mathf.Abs(curColor.a - targetAlpha) > 0.0001f)
        {
            curColor.a = Mathf.Lerp(curColor.a, targetAlpha, FadeRate * Time.deltaTime);
            filterImage.color = curColor;
            yield return null;
        }

        if (curColor.a < 0.0001f)
        {
            waterFilter.gameObject.SetActive(false);            
        }

    }
}
