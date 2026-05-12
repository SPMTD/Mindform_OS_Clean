using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonSoundEvent : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip audioClip;

    bool isPlayingAudio;

    // Start is called before the first frame update
    void Start()
    {
        audioSource.clip = audioClip;
    }

    /// <summary>
    /// Function to target audio source and play the received audio clip
    /// </summary>
    public void PlayAudio()
    {
        StartCoroutine(PlayAudioClip());
    }

    private IEnumerator PlayAudioClip()
    {
        audioSource.Play();        
        isPlayingAudio = true;
        yield return new WaitForSeconds(audioSource.clip.length);
        audioSource.Stop();
        isPlayingAudio = false;
    }
}
