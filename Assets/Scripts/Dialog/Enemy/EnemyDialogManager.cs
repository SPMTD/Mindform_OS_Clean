using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class EnemyDialogManager : MonoBehaviour
{
    //Scripts
    public DialogManager dialogManager;
    public EnemyDialogLines enemyDialogLines;
    public CheckArea checkArea;
    public Menu menu;

    //Audio
    public AudioSource audioSource;

    //Text
    public GameObject enemyDialogTextGameObject;
    public TMP_Text enemyDialogText;

    //variables
    public int enemyLinesCount;

    // Start is called before the first frame update
    void Awake()
    {
        //Text
        enemyDialogTextGameObject = GameObject.Find("CoachDialogText");
        enemyDialogText = enemyDialogTextGameObject.GetComponent<TMP_Text>();

        audioSource = GameObject.Find("Body").GetComponent<AudioSource>();

        //Check for playerprefs
        if (PlayerPrefs.HasKey("SavedProgress"))
            CheckPlayerPrefs(true);
        else
            CheckPlayerPrefs(false);
    }

    private void Update()
    {
        if (menu.Paused && dialogManager.playingAudio)
            audioSource.Pause();
        else if (!menu.Paused && !audioSource.isPlaying)
            audioSource.UnPause();
    }

    void CheckPlayerPrefs(bool hasPrefs)
    {
        if (hasPrefs)
        {
            enemyLinesCount = PlayerPrefs.GetInt("enemyLinesCount");

            //Presumably for devs only: reset lines whenever the user goes over the amount of lines available
            if (enemyLinesCount > enemyDialogLines.enemyAudioLines.Count)
                enemyLinesCount = 0;

            if (UserSession.enemyLinesCount < enemyLinesCount)
                UserSession.enemyLinesCount = enemyLinesCount;
            else
                enemyLinesCount = UserSession.enemyLinesCount;
        }
        else
        {
            enemyLinesCount = 0;
        }
    }

    public void TriggerEnemyDialog()
    {
        if (checkArea.hasFallen)
        {
            if (enemyLinesCount > enemyDialogLines.enemyAudioLines.Count)
                return;

            dialogManager.ReproduceText(enemyDialogLines.enemyLines[enemyLinesCount], enemyDialogText);
            dialogManager.PlayAudio(audioSource, enemyDialogLines.enemyAudioLines[enemyLinesCount]);

            enemyLinesCount += 1;
            UserSession.enemyLinesCount += 1;
            UserSession.triggeredEnemy = true;
            checkArea.hasFallen = false;
        }
    }
}
