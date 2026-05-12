using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CoachDialogManager : MonoBehaviour
{
    //Scripts
    public DialogManager dialogManager;
    public CoachDialogLines coachDialogLines;    
    public CheckArea checkArea;
    public Climbing climbing;
    public Menu menu;

    //Objects
    GameObject dialogManagerObject;
    GameObject coachDialogObject;

    //Text
    TMP_Text coachDialogText;

    //Audio sources
    AudioSource dialogAudioSource;

    //Variables
    public int progressLinesCount;
    public int coachingLinesCount;
    public int encouragementLinesCount;
    public int enemyLinesCount;

    public bool gaveChance = false;

    // Start is called before the first frame update
    void Start()
    {
        //Initialize scripts
        dialogManagerObject = GameObject.Find("Dialog");
        climbing = GameObject.Find("Arms").GetComponent<Climbing>();
        /*dialogManager = dialogManagerObject.GetComponent<DialogManager>();
        coachDialogLines = dialogManagerObject.GetComponent<CoachDialogLines>();*/

        //Initiate text objects
        coachDialogObject = GameObject.Find("CoachDialogText");
        coachDialogText = coachDialogObject.GetComponent<TMP_Text>();

        //Initiate audio source
        dialogAudioSource = GameObject.Find("Body").GetComponent<AudioSource>();

        //Check for playerprefs
        if (PlayerPrefs.HasKey("SavedProgress"))
            CheckPlayerPrefs(true);
        else
            CheckPlayerPrefs(false);
    }

    private void Update()
    {
        if (climbing.isClimbing && UserSession.triggeredEnemy && !gaveChance && !dialogAudioSource.isPlaying)
            GiveRandomChance();


        if (menu.Paused && dialogManager.playingAudio)
            dialogAudioSource.Pause();
        else if (!menu.Paused && !dialogAudioSource.isPlaying)
            dialogAudioSource.UnPause();
    }

    void CheckPlayerPrefs(bool hasPrefs)
    {
        if (hasPrefs)
        {
            progressLinesCount = PlayerPrefs.GetInt("progressLinesCount");
            coachingLinesCount = PlayerPrefs.GetInt("coachingLinesCount");
            encouragementLinesCount = PlayerPrefs.GetInt("encouragementLinesCount");
            enemyLinesCount = PlayerPrefs.GetInt("enemyLinesCount");

            //Presumably for devs only: reset lines whenever the user goes over the amount of lines available
            if (progressLinesCount >= coachDialogLines.progressAudioLines.Count)
                progressLinesCount = 0;
            if (coachingLinesCount >= coachDialogLines.coachingAudioLines.Count)
                coachingLinesCount = 0;
            if (encouragementLinesCount >= coachDialogLines.encouragementAudioLines.Count)
                encouragementLinesCount = 0;

            if (UserSession.progressLinesCount < progressLinesCount)
                UserSession.progressLinesCount = progressLinesCount;
            else
                progressLinesCount = UserSession.progressLinesCount;

            if (UserSession.coachingLinesCount < coachingLinesCount)
                UserSession.coachingLinesCount = coachingLinesCount;
            else
                coachingLinesCount = UserSession.coachingLinesCount;

            if (UserSession.encouragementLinesCount < encouragementLinesCount)
                UserSession.encouragementLinesCount = encouragementLinesCount;
            else
                encouragementLinesCount = UserSession.encouragementLinesCount;

            if (UserSession.enemyLinesCount < enemyLinesCount)
                UserSession.enemyLinesCount = enemyLinesCount;
            else
                enemyLinesCount = UserSession.enemyLinesCount;

        }
        else
        {
            if (UserSession.progressLinesCount == 0)
            {
                progressLinesCount = 0;
                coachingLinesCount = 0;
                encouragementLinesCount = 0;
                enemyLinesCount = 0;
            }            
            else
            {
                progressLinesCount = UserSession.progressLinesCount;
                coachingLinesCount = UserSession.coachingLinesCount;
                encouragementLinesCount = UserSession.encouragementLinesCount;
                enemyLinesCount = UserSession.enemyLinesCount;
            }
        }        
    }

    void GiveRandomChance()
    {
        Debug.Log("Giving chance....");
        int random = Random.Range(0, 10);

        if (random > 7)
        {
            TriggerNewDialog("coaching");
        }

        gaveChance = true;
    }

    public void TriggerNewDialog(string type)
    {        
        if (type == "progress")
        {
            if (progressLinesCount >= coachDialogLines.progressAudioLines.Count)
                progressLinesCount = 0;

            dialogManager.ReproduceText(coachDialogLines.progressLines[progressLinesCount], coachDialogText);
            dialogManager.PlayAudio(dialogAudioSource, coachDialogLines.progressAudioLines[progressLinesCount]);

            progressLinesCount += 1;
            UserSession.progressLinesCount += 1;
        }
        else if (type == "coaching")
        {
            if (coachingLinesCount >= coachDialogLines.coachingAudioLines.Count)
                coachingLinesCount = 0;
            /*List<string> coachList = new List<string>();
            coachList.Add(coachDialogLines.coachingLines[coachingLinesCount]);     */

            dialogManager.ReproduceText(coachDialogLines.coachingLines[coachingLinesCount], coachDialogText);
            dialogManager.PlayAudio(dialogAudioSource, coachDialogLines.coachingAudioLines[coachingLinesCount]);

            coachingLinesCount += 1;
            UserSession.coachingLinesCount += 1;
        }
        else if (type == "encouragement")
        {
            if (encouragementLinesCount >= coachDialogLines.encouragementAudioLines.Count)
                encouragementLinesCount = 0;
            /*List<string> encouragementList = new List<string>();
            encouragementList.Add(coachDialogLines.encouragementLines[encouragementLinesCount]);
*/
            dialogManager.ReproduceText(coachDialogLines.encouragementLines[encouragementLinesCount], coachDialogText);
            dialogManager.PlayAudio(dialogAudioSource, coachDialogLines.encouragementAudioLines[encouragementLinesCount]);

            encouragementLinesCount += 1;
            UserSession.encouragementLinesCount += 1;
        }
    }
}
