using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;
using TMPro;

public class LoadingGameSceneScript : MonoBehaviour
{
    //Scripts
    SliderController sliderController;
    public LoadNextScene lns;

    public string sceneToLoad;

    AsyncOperation loadingOperation;

    public TMP_Text percentLoadedText;
    public TMP_Text stepsTakenText;
    public Image background;    
    public GameObject sliderGroup;
    public GameObject newSliderGroup;

    public RectTransform prefabRectTransform;

    //Lists
    public List<GameObject> sliderList = new List<GameObject>();

    float progressValue = 1f;
    float timesLoggedIn = 12f;
    float timer = 0f;
    float totalLoadingTime = 3f;
    int t = 0; 

    bool startedSliders = false;


    //Video
    [SerializeField]
    Canvas loadingCanvas;
    [SerializeField]
    VideoPlayer videoPlayer;
    [SerializeField]
    VideoClip videoClip;

    // Start is called before the first frame update
    void Start()
    {
        //Instantiate objects        
        background = GetComponentInChildren<Image>();
        percentLoadedText = GameObject.Find("Percentage").GetComponent<TMP_Text>();
        stepsTakenText = GameObject.Find("StepsTakenText").GetComponent<TMP_Text>();
        /*sliderGroup = GameObject.Find("SliderPrefab");*/
        prefabRectTransform = sliderGroup.GetComponent<RectTransform>();

        //Set scene to load
        sceneToLoad = "Menu";

        //Setup loading operation
        /*loadingOperation = SceneManager.LoadSceneAsync(sceneToLoad);
        loadingOperation.allowSceneActivation = false;*/

        //Setup scene loading script
        lns = GetComponentInParent<LoadNextScene>();
        
        videoPlayer.clip = videoClip;
        videoPlayer.Prepare();
        
        

        //Change local scale according to times logged in
        /*sliderGroup.transform.localScale = new Vector3(sliderGroup.transform.localScale.x - (timesLoggedIn / 25),
                                                sliderGroup.transform.localScale.y - (timesLoggedIn / 25),
                                                sliderGroup.transform.localScale.z);*/

        /*if (timesLoggedIn >= 1)
        {
            GameObject temp = GameObject.Find("Slider3");
            temp.SetActive(false);

            for (float i = 0; i < timesLoggedIn; i++)
            {
                sliderGroup.transform.position = new Vector3(sliderGroup.transform.position.x - (timesLoggedIn * 2.5f),
                                                    sliderGroup.transform.position.y - (timesLoggedIn),
                                                    sliderGroup.transform.position.z);                
            }
        }*/

        //if (timesLoggedIn > 4f)
        //{

        //}

        //Add the slider group to the list and duplicate it and add duplications to the list aswell
        /*sliderList.Add(sliderGroup);
        for (float i = 0; i < timesLoggedIn; i++)
        {
            newSliderGroup =  GameObject.Instantiate(sliderGroup);
            newSliderGroup.transform.SetParent(background.transform);
            sliderList.Add(newSliderGroup);

            PlaceSliderGroups();
        }*/        
    }

    bool isPlayingVideo = false;

    private void LateUpdate()
    {        
        if (!isPlayingVideo)
        {
            videoPlayer.Play();
            isPlayingVideo = true;
        }


        Invoke(nameof(UpdateValue), .25f);

        if (timer  < totalLoadingTime / 4)
        {
            timer += Time.deltaTime;

        }
        else
        {
            SetupSliders(t);

            timer = 0;
            t++;
        }

        //Set steps taken text
        stepsTakenText.text = "Steps taken: " + timesLoggedIn.ToString();
    }


    void PlaceSliderGroups()
    {
        float count = sliderList.Count;
        GameObject prev = null;
        RectTransform prevRect = null;

        //WorldCorners
        Vector3[] v = new Vector3[4];
        Vector3[] bounds = new Vector3[1];

        foreach (GameObject sg in sliderList)
        {
            if (prev == null)
            {
                prefabRectTransform.GetWorldCorners(v);

                bounds = v;
            }
            else
            {
                prevRect.GetWorldCorners(v);

                bounds = v;

                Vector3[] tempV = new Vector3[4];
                Vector3[] tempBounds = new Vector3[1];
                prevRect.GetLocalCorners(tempV);
                tempBounds = tempV;

                //Set position to max x,y of previous sliderGroup
                sg.transform.position = bounds[2] + new Vector3(tempBounds[2].x - (tempBounds[2].x / 100 * (timesLoggedIn * 4.5f)),
                                                        tempBounds[2].y - (tempBounds[2].y / 100 * (timesLoggedIn * 4.5f)), 0);
            }

            //Save object for next
            prev = sg;

            //Find the rectTransform
            prevRect = prev.GetComponent<RectTransform>();
        }
    }

    void SetupSliders(int count)
    {
        //foreach (GameObject slider in sliderList)
        //{
        //    sliderController = slider.GetComponent<SliderController>();
        //    sliderController.enabled = true;

        //    new WaitForSeconds(3 / timesLoggedIn);

        //    sliderController.StartSliders(progressValue / timesLoggedIn, 0);            
        //}
        if (count < sliderList.Count)
        {
            sliderController = sliderList[count].GetComponent<SliderController>();
            sliderController.enabled = true;

            sliderController.StartSliders(progressValue / (timesLoggedIn), totalLoadingTime / (timesLoggedIn));
        }        
    }

    private void UpdateValue()
    {
        if (progressValue < 100f)
            progressValue += .175f;
        else
            StartCoroutine(FadeLoadingScreen(.5f));

        percentLoadedText.text = Mathf.Round(progressValue) + "%";
    }

    //Fade out
    IEnumerator FadeLoadingScreen(float duration)
    {
        float startValue = background.color.a;
        float time = 0;

        var tempColor = background.color;

        while (time < duration)
        {            
            tempColor.a = Mathf.Lerp(startValue, 1, time / duration);
            background.color = tempColor;
            time += Time.deltaTime;
            yield return null;
        }

        tempColor.a = 1f;
        background.color = tempColor;

        /*        loadingOperation.allowSceneActivation = true;*/

        yield return new WaitForSeconds(1);
        lns.NextScene();
    }
}
