using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ThoughtTellingManager : MonoBehaviour
{
    public PlayerMove pm;

    public Canvas canvas;
    public InputField inputField;
    public Text thoughtText;
    public Button btn;

    float numberOfThoughts = 0;

    bool tellingThoughts = false;

    string playerThought;

    private void Start()
    {
        canvas.gameObject.SetActive(false);
        inputField.gameObject.SetActive(false);
        
    }

    public void ThoughtTelling()
    {
        if (!tellingThoughts)
        {
            Time.timeScale = 0.0f;
            tellingThoughts = true;
            canvas.gameObject.SetActive(true);
            inputField.gameObject.SetActive(true);
            Cursor.visible = true;
            Screen.lockCursor = false;
        }
    }

    public void resetUI()
    {
        Time.timeScale = 1.0f;
        tellingThoughts = false;
        canvas.gameObject.SetActive(false);
        Cursor.visible = false;
        Screen.lockCursor = true;
    }
}
