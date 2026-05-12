using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    DialogManager dialogManager;

    public bool isPlayingAudio = false;
    private AudioClip audioClip;
    private AudioSource audioSource;

    // Start is called before the first frame update
    void Start()
    {
        dialogManager = GameObject.Find("Dialog").GetComponentInChildren<DialogManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /// <summary>
    /// Function to target audio source and play the received audio clip
    /// </summary>
    /// <param name="receivedSource"></param>
    /// <param name="receivedAudioClip"></param>
    public void PlayAudio(AudioSource receivedSource, AudioClip receivedAudioClip)
    {
        audioClip = receivedAudioClip;
        audioSource = receivedSource;
        audioSource.clip = audioClip;

        StartCoroutine(PlayAudioClip());
    }

    private IEnumerator PlayAudioClip()
    {
        audioSource.Play();
        Debug.Log("playing audio...");
        isPlayingAudio = true;
        yield return new WaitForSeconds(audioSource.clip.length);
        audioSource.Stop();
        isPlayingAudio = false;
    }
}
