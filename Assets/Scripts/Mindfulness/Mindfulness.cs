using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

public class Mindfulness : MonoBehaviour
{
    [DllImport("__Internal")]
    private static extern void ReturnToQuestionnaire();

    private Vector3 scaleChange;
    float growFactor = 40f;

    bool meditating = false;

    public GameObject Sphere;
    public GameObject Timer;
    public Transform SphereTransform;
    public Button startButton;
    public Button resetButton;

    //Audio
    public AudioClip audioClip;

    //Scripts
    public CountdownTimer cdt;
    public ThoughtManager tm;

    // Start is called before the first frame update
    void Start()
    {      
        cdt = FindObjectOfType<CountdownTimer>();
        tm = FindObjectOfType<ThoughtManager>();

        Sphere = GameObject.FindWithTag("MeditationSphere");
        SphereTransform = Sphere.GetComponent<Transform>();

        Timer = GameObject.FindWithTag("Timer");
        cdt = Timer.GetComponent<CountdownTimer>();

        if (Sphere != null)
            Sphere.SetActive(false);
        
        cdt.enabled = false;
        tm.enabled = false;

        resetButton.gameObject.SetActive(false);

        scaleChange = new Vector3(-0.1f, -0.1f, -0.1f);
    }

    // Update is called once per frame
    void Update()
    {
        if (meditating)
        {
            Time.timeScale = 1.0f;

            SphereTransform.localScale += scaleChange * Time.deltaTime * growFactor;

            if (SphereTransform.localScale.y < 0.5f || SphereTransform.localScale.y > 2.0f)
            {
                scaleChange = -scaleChange;                
            }

            if (cdt.timeLeft == 0)
            {
                SpawnMeditationBall(true);
            }
        }
    }

    public void SpawnMeditationBall(bool endOfExercise)
    {
        if (!endOfExercise)
        {
            meditating = true;

            // Create a sphere in front of the camera.
            Sphere.SetActive(true);
            SphereTransform.position = new Vector3(0, 0, 9.92f);

            scaleChange = new Vector3(-0.01f, -0.01f, -0.01f);
        }
        else
        {
            meditating = false;

            Sphere.SetActive(false);
            cdt.Timer.gameObject.SetActive(false);
            tm.text.gameObject.SetActive(false);

            resetButton.gameObject.SetActive(true);

            ReturnToQuestionnaire();
        }

    }

    public void StartMeditation()
    {
        startButton.enabled = false;
        startButton.gameObject.SetActive(false);

        SpawnMeditationBall(false);

        cdt.enabled = true;
        tm.enabled = true;
        cdt.Begin();
        tm.Begin();

        StartCoroutine(StartAudioClip());
    }

    IEnumerator StartAudioClip()
    {
        AudioSource audio = GetComponent<AudioSource>();

        if (meditating)
        {
            audio.Play();
            yield return new WaitForSeconds(audio.clip.length);
            audio.clip = audioClip;
            audio.Play();
        }        
    }
}
