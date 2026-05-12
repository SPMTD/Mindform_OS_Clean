using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckForFalls : MonoBehaviour
{
    //Scripts
    PlayerMove pm;
    Arms arms;
    Climbing climbing;
    CoachDialogTriggers cdt;

    //Rigidbody
    Rigidbody rb;

    //GameObject
    GameObject armObject;
    GameObject dialogObject;

    //Bools
    bool falling = false;
    bool triggeredDialog = false;

    public int fallCounter;
    int[] triggerCounts = new int[] { 1, 5, 10, 15, 20,
                                      25, 30, 35, 40, 45,
                                      50, 55, 60, 65, 70,
                                      75, 80, 85, 90, 95,
                                      100, 105, 110, 115, 120,
                                      125, 130, 135, 140};

    // Start is called before the first frame update
    void Start()
    {
        pm = GetComponent<PlayerMove>();

        armObject = GameObject.Find("Arms");
        arms = armObject.GetComponent<Arms>();
        climbing = armObject.GetComponent<Climbing>();

        dialogObject = GameObject.Find("Coach");
        cdt = dialogObject.GetComponent<CoachDialogTriggers>();

        rb = pm.rb;
    }

    // Update is called once per frame
    void Update()
    {
        /*Debug.Log(rb.velocity.y);*/

        if (rb.velocity.y < -15f && !falling)
        {
            RaycastHit hit;
            if (Physics.Raycast(rb.transform.position, -rb.transform.up, out hit, 3f, pm.whatIsGround) && !falling)
            {
                if (hit.collider.tag != "LevelFinish")
                {
                    falling = true;
                    fallCounter += 1;

                    Debug.Log("gevallen nr: " + fallCounter);

                    CheckForTriggers();
                }                
            }
        }

        if (pm.grounded && falling)
        {
            falling = false;
            cdt.triggerFallDialog = false;
            
        }        
    }

    void CheckForTriggers()
    {
        foreach (int i in triggerCounts)
        {
            if (fallCounter == i && !triggeredDialog)
            {
                triggeredDialog = true;
                cdt.triggerFallDialog = true;
            } 
            else
            {
                triggeredDialog = false;
            }
        }
    }
}
