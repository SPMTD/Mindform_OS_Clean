using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NeuronProgress : MonoBehaviour
{
    public List<GameObject> neuronClouds = new List<GameObject>();

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < 12; i++)
        {
            GameObject tempCloud = GameObject.Find("smallerCloud" + i);
            neuronClouds.Add(tempCloud);
        }

        foreach (GameObject cloud in neuronClouds)
        {
            cloud.SetActive(false);
        }

        TurnOnNeurons();
    }

    private void Update()
    {
        if (PlayerPrefs.HasKey("SavedProgress"))
        {
            TurnOnNeurons();
        }
    }

    void TurnOnNeurons()
    {
        if (ProgressManager.finishedTutorial)
        {
            neuronClouds[0].SetActive(true);
            neuronClouds[1].SetActive(true);
            neuronClouds[2].SetActive(true);
        }
        if (ProgressManager.finishedMindfulStage)
        {
            neuronClouds[3].SetActive(true);
            neuronClouds[4].SetActive(true);
            neuronClouds[5].SetActive(true);
        }
        if (ProgressManager.finishedValueStage)
        {
            neuronClouds[6].SetActive(true);
            neuronClouds[7].SetActive(true);
            neuronClouds[8].SetActive(true);
        }
        if (ProgressManager.finishedFinalStage)
        {
            neuronClouds[9].SetActive(true);
            neuronClouds[10].SetActive(true);
            neuronClouds[11].SetActive(true);
        }
    }
}
