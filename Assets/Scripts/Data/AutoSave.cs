using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoSave : MonoBehaviour
{
    [SerializeField]
    float timerTime;

    // Start is called before the first frame update
    void Start()
    {
        timerTime = 60;
    }

    // Update is called once per frame
    void Update()
    {
        if (timerTime >= 0)
        {
            timerTime -= Time.deltaTime;
        }
        else
        {
            SaveGameData.Save();
            timerTime = 60;
            Debug.Log("saving..");
        }
    }
}
