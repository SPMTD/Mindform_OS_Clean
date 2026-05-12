using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LoadingQuotes : MonoBehaviour
{
    /// <summary>
    /// --------------------- OBSOLETE --------------------
    /// </summary>

    /* ---------------- QUOTES ----------------- */
    string[] quotes = new string[] { "When making plans, think big. When making progress, think small.", 
                                    "Progress and excellence is a matter of steps.Excelling at this one, then that one, and then the one after that.", 
                                    "Success is the result of a longterm commitment to improving excellence –the small steps leading to a mighty leap." };
    int quoteChoice;

    GameObject motivationTextObject;
    TMP_Text motivationText;

    // Start is called before the first frame update
    void Start()
    {
        motivationTextObject = GameObject.Find("MotivationalQuote");
        motivationText = motivationTextObject.GetComponentInChildren<TMP_Text>();

        quoteChoice = Random.Range(0, 2);

        motivationText.text = quotes[quoteChoice];
    }
}
