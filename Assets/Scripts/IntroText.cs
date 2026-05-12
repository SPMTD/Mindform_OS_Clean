using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class IntroText : MonoBehaviour
{
    public LoadNextScene loadNext;

    public Button button;
    public Image logo;
    Color buttonTextColor;

    //Text
    public TMP_Text introText;

    //Time
    float timeLeft = 2f;

    // Start is called before the first frame update
    void Start()
    {
        introText = GameObject.Find("introduction").GetComponent<TMP_Text>();
        introText.color = new Color(introText.color.r, introText.color.g, introText.color.b, 0);
        logo.color = new Color(logo.color.r, logo.color.g, logo.color.b, 0);

        button.gameObject.SetActive(false);

        /*//Get the original button color
        buttonTextColor = button.GetComponent<TMP_Text>().faceColor;
        //Set alpha to zero
        button.GetComponent<CanvasRenderer>().SetColor(new Color(button.colors.normalColor.r, button.colors.normalColor.g, button.colors.normalColor.b, 0));
        button.GetComponent<TMP_Text>().color = new Color(button.colors.normalColor.r, button.colors.normalColor.g, button.colors.normalColor.b, 0);*/

        StartCoroutine(FadeTextToFullAlpha(4, introText));
    }

    // Update is called once per frame
    void Update()
    {
        timeLeft -= Time.deltaTime;
        if (timeLeft < 0)
        {
            StartCoroutine(FadeButtonAlpha(.1f, button));
        }
    }

    public IEnumerator FadeButtonAlpha(float t, Button b)
    {
        button.gameObject.SetActive(true);
        yield return null;
        /*while (button.GetComponent<CanvasRenderer>().GetAlpha() < 1.0f)
        {
            button.GetComponent<CanvasRenderer>().SetColor(new Color(b.GetComponent<Renderer>().material.color.r, b.GetComponent<Renderer>().material.color.g, b.GetComponent<Renderer>().material.color.b, b.GetComponent<Renderer>().material.color.a + (Time.deltaTime / t)));
            button.GetComponent<TMP_Text>().color = buttonTextColor;
            yield return null;
        }*/
    }

    public IEnumerator FadeTextToFullAlpha(float t, TMP_Text i)
    {
        i.color = new Color(i.color.r, i.color.g, i.color.b, 0);
        while (i.color.a < 1.0f)
        {
            i.color = new Color(i.color.r, i.color.g, i.color.b, i.color.a + (Time.deltaTime / t));
            logo.color = new Color(logo.color.r, logo.color.g, logo.color.b, logo.color.a + (Time.deltaTime / t));
            yield return null;
        }
    }

    public IEnumerator FadeTextToZeroAlpha(float t, TMP_Text i)
    {
        i.color = new Color(i.color.r, i.color.g, i.color.b, 1);
        while (i.color.a > 0.0f)
        {
            i.color = new Color(i.color.r, i.color.g, i.color.b, i.color.a - (Time.deltaTime / t));
            yield return null;
        }
    }
}
