using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelFinish : MonoBehaviour
{
    /* ------------------------ OBSOLETE -----------------------*/

    PlayerMove playerMove;
    CheckForFalls cff;

    [SerializeField]
    GameObject finishCanvas;
    [SerializeField]
    public List<GameObject> fireworkBundles;

    // Start is called before the first frame update
    void Start()
    {
        //Scripts
        playerMove = GameObject.Find("Player").GetComponent<PlayerMove>();
        cff = GameObject.Find("Player").GetComponent<CheckForFalls>();

        //Objects
        finishCanvas = GameObject.Find("FinishCanvas");
        for (int i = 1; i < 6; i++)
        {
            GameObject tempBundle = GameObject.Find("Bundle" + i);
            fireworkBundles.Add(tempBundle);
            tempBundle.SetActive(false);
        }

        if (finishCanvas != null) 
            finishCanvas.SetActive(false);

    }

    // Update is called once per frame
    void Update()
    {
   
            
    }
}
