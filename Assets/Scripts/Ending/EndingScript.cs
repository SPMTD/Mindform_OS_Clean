using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EndingScript : MonoBehaviour
{
    //Scripts
    PlayerMove playerMove;
    LoadNextScene loadNextScene;

    //GameObjects
    public GameObject player;
    public GameObject finishCanvas;
    public GameObject[] fireworks;
    public Canvas endingFilterCanvas;
    public Image endingFilterImage;
    public TMP_Text endingText;

    //Bools
    bool shownFirework = false;
    bool fadeOut = false;
    public bool playerFinished = false;
    public bool playerGrabbedFinishHold = false;

    private void Start()
    {
        player = GameObject.Find("Player");
        playerMove = player.GetComponent<PlayerMove>();
        loadNextScene = player.GetComponent<LoadNextScene>();

        finishCanvas.SetActive(false);
        foreach (GameObject firework in fireworks)
        {
            firework.SetActive(false);
        }

        if (endingFilterCanvas != null)
            endingFilterCanvas.gameObject.SetActive(false);
        if (endingFilterImage != null)
            endingFilterImage.gameObject.SetActive(false);
        if (endingText != null)
            endingText.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (playerMove.finished)
            playerFinished = true;

        if (playerFinished && !shownFirework)
        {
            StartCoroutine(ShowFireworkShow());
            shownFirework = true;
        }

        if (playerGrabbedFinishHold && !fadeOut)
        {
            endingFilterCanvas.gameObject.SetActive(true);
            endingFilterImage.gameObject.SetActive(true);
            endingText.gameObject.SetActive(true);

            Color tempColor = endingFilterImage.color;
            tempColor.a = .0001f;
            endingFilterImage.color = tempColor;

            StartCoroutine(fadeOutToEndScene());
            fadeOut = true;

            UserSession.isFinishedWithStoryMode = true;
        }
        
    }

    IEnumerator ShowFireworkShow()
    {
        yield return new WaitForSeconds(.1f);

        finishCanvas.SetActive(true);
        foreach (GameObject firework in fireworks)
        {
            firework.SetActive(true);
        }
    }

    IEnumerator fadeOutToEndScene()
    {

        float FadeRate = .15f;
        float TextFadeRate = .5f;
        float targetAlpha = 1.5f;
        Color curColor = endingFilterImage.color;
        Color textColor = endingText.color;
        while (Mathf.Abs(curColor.a - targetAlpha) > 0.0001f)
        {
            curColor.a = Mathf.Lerp(curColor.a, targetAlpha, FadeRate * Time.deltaTime);
            textColor.a = Mathf.Lerp(textColor.a, targetAlpha, TextFadeRate * Time.deltaTime);
            endingFilterImage.color = curColor;
            endingText.color = textColor;

            if (curColor.a >= 0.999f)
            {
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;

                Destroy(player);
                loadNextScene.ReturnToMenu();
            }
            
            yield return null;
        }

        

    }
}
