using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColliderTriggers : MonoBehaviour
{

    /// <summary>
    /// --------------------- OBSOLETE --------------------
    /// </summary>
    /// 

    /*HeightController heightController;
    PlayerMove playerMove;
    SavePoints savePoints;
    CoachDialogTriggers coachDialogTriggers;

    GameObject playerObject;
    GameObject coachDialogObject;

    //Layers
    public LayerMask dialogTriggers;

    // Start is called before the first frame update
    void Start()
    {
        //Instantiate gameobjects
        playerObject = GameObject.Find("Player");
        coachDialogObject = GameObject.Find("Coach");

        //Instantiate scripts
        heightController = playerObject.GetComponent<HeightController>();
        playerMove = playerObject.GetComponent<PlayerMove>();
        savePoints = playerObject.GetComponent<SavePoints>();
        coachDialogTriggers = coachDialogObject.GetComponentInChildren<CoachDialogTriggers>();
    }

    // Update is called once per frame
    void Update()
    {
        if (savePoints.isOnSavePoint)
        {            
            CheckForDialogTriggers();
        }
    }

    void CheckForDialogTriggers()
    {
        Debug.DrawRay(playerMove.rb.transform.position, playerMove.playerCam.transform.forward,  Color.green, 100, true);

        RaycastHit hit;
        if (Physics.Raycast(playerMove.rb.transform.position, playerMove.playerCam.transform.forward, out hit, 5f, dialogTriggers))
        {
            Debug.Log(hit.collider.tag);            

            if (hit.collider.tag == "CoachSpawnDialogTrigger")
            {
                coachDialogTriggers.triggerSpawnDialog = true;
            }            

            if (hit.collider.tag == "CoachProgDialogTrigger")
            {
                coachDialogTriggers.triggerProgDialog = true;
            }

            if (hit.collider.tag == "CoachNameTrigger")
            {
                coachDialogTriggers.triggerCoachNameUI = true;
            }

            hit.collider.gameObject.SetActive(false);            
        }
        else
        {
            coachDialogTriggers.triggerSpawnDialog = false;
            coachDialogTriggers.triggerProgDialog = false;
        }        
    }*/
}
