using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioSourceManager : MonoBehaviour
{
    public AudioSource mindfulStageOneAudio;
    public AudioSource mindfulStageTwoAudio;
    public AudioSource mindfulStageThreeAudio;
    public AudioSource mindfulStageFourAudio;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void CheckAreaResults(RaycastHit hit)
    {
        StartCoroutine(TurnOffOtherAudioSources(hit.collider.name));
    }

    public IEnumerator TurnOffOtherAudioSources(string tag)
    {
        yield return new WaitForSeconds(.2f);

        switch (tag)
        {
            case "StageOneCollider":
                mindfulStageTwoAudio.gameObject.SetActive(false);
                mindfulStageThreeAudio.gameObject.SetActive(false);
                mindfulStageFourAudio.gameObject.SetActive(false);
                break;
            case "StageTwoCollider":
                mindfulStageOneAudio.gameObject.SetActive(false);
                mindfulStageTwoAudio.gameObject.SetActive(true);
                mindfulStageThreeAudio.gameObject.SetActive(false);
                mindfulStageFourAudio.gameObject.SetActive(false);
                break;
            case "StageThreeCollider":
                mindfulStageOneAudio.gameObject.SetActive(false);
                mindfulStageTwoAudio.gameObject.SetActive(false);
                mindfulStageThreeAudio.gameObject.SetActive(true);
                mindfulStageFourAudio.gameObject.SetActive(false);
                break;
            case "StageFourCollider":
                mindfulStageOneAudio.gameObject.SetActive(false);
                mindfulStageTwoAudio.gameObject.SetActive(false);
                mindfulStageThreeAudio.gameObject.SetActive(false);
                mindfulStageFourAudio.gameObject.SetActive(true);
                break;
        }
    }
}
