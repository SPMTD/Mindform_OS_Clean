using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class DialogManager : MonoBehaviour
{
    AudioSourceManager audioManager;

    int index;
    string text;
    AudioSource audioSource;
    AudioClip audioClip;

    public string stringToDisplay;
    public TMP_Text textBox;
    public PauseInfo pauseInfo;

    public bool playingAudio;
    public bool writing;

    private void Start()
    {
        audioManager = GameObject.Find("Player").GetComponent<AudioSourceManager>();

        DontDestroyOnLoad(gameObject);

    }

    //Write the given string letter by letter to the given text object
    public void ReproduceText(string receivedString, TMP_Text textObject)
    {
        Debug.Log(receivedString);

        stringToDisplay = receivedString;
        textBox = textObject;


        //For now using full string instantly.
        textBox.text =  receivedString;

        //Functionality to write one by one
        /*//if not readied all letters
        if (index < receivedString.Length)
        {
            writing = true;

            //get one letter
            char letter = receivedString[index];

            //Actualize on screen
            textBox.text = Write(letter);

            //set to go to the next
            index += 1;
            StartCoroutine(PauseBetweenChars(letter));
        }
        else
        {
            writing = false;
        }*/
    }

    public void ReproduceMultipleSentences(List<string> receivedList, TMP_Text textObject)
    {
        Debug.Log(receivedList);

        textBox = textObject;

        foreach (string sentence in receivedList)
        {
            if (index < sentence.Length)
            {
                writing = true;

                //Get one letter
                char letter = sentence[index];

                //Actualize on screen
                textBox.text = Write(letter);

                //Set to go to the next letter
                index += 1;
                StartCoroutine(PauseBetweenChars(letter));
            }
            else
            {
                writing = false;
            }
        }
    }

    public void PlayAudio(AudioSource receivedSource, AudioClip receivedAudioClip)
    {
        audioClip = receivedAudioClip;
        audioSource = receivedSource;
        audioSource.clip = audioClip;

        StartCoroutine(PlayAudioClip());
    }

    //Set the next letter to write
    private string Write(char letter)
    {
        text += letter;
        return text;
    }

    //Wipe the text
    void WipeText()
    {
        Debug.Log("wiping text");
        //Reset strings
        textBox.text = "";
        stringToDisplay = "";
        text = "";

        //reset ints
        index = 0;        
    }

    //Pause at special characters which cause a reading pause
    private IEnumerator PauseBetweenChars(char letter)
    {
        switch (letter)
        {
            case '.':
                yield return new WaitForSeconds(pauseInfo.dotPause);
                ReproduceText(stringToDisplay, textBox);
                yield break;
            case '!':
                yield return new WaitForSeconds(pauseInfo.dotPause);
                ReproduceText(stringToDisplay, textBox);
                yield break;
            case ',':
                yield return new WaitForSeconds(pauseInfo.commaPause);
                ReproduceText(stringToDisplay, textBox);
                yield break;
            case ' ':
                yield return new WaitForSeconds(pauseInfo.spacePause);
                ReproduceText(stringToDisplay, textBox);
                yield break;
            default:
                yield return new WaitForSeconds(pauseInfo.normalPause);
                ReproduceText(stringToDisplay, textBox);
                yield break;
        }
    }

    private IEnumerator PlayAudioClip()
    {
        audioSource.Play();
        Debug.Log("playing audio...");
        playingAudio = true;
        yield return new WaitForSeconds(audioSource.clip.length);
        audioSource.Stop();
        playingAudio = false;
        textBox.text = textBox.text + "</mark>";
        WipeText();
    }
}

//Set up pause info
[Serializable]
public class PauseInfo
{
    public float dotPause;
    public float commaPause;
    public float spacePause;
    public float normalPause;
}

