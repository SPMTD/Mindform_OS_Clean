using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SetCoachName : MonoBehaviour
{

    /// <summary>
    /// --------------------- OBSOLETE --------------------
    /// </summary>
    /// 


    DialogManager dialogManager;

    GameObject textBlock;
    TMP_Text text;

    private void Start()
    {
        dialogManager = GameObject.Find("Dialog").GetComponentInChildren<DialogManager>();

        textBlock = GameObject.Find("CoachDialogName");
        text = textBlock.GetComponent<TMP_Text>();
    }

    void Update()
    {
        if (dialogManager.writing && UserSession.coach != null || dialogManager.playingAudio && UserSession.coach != null)
        {
            text.text = UserSession.coach +  ": ";
        }
        else
        {
            text.text = "";
        }
    }
}
