using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Swinging : MonoBehaviour
{
    //scripts
    Arms arms;
    Climbing climbing;

    //Player
    GameObject playerObject;
    Transform player;

    //Hold
    public GameObject swingObject;
    Transform swing;
    Rigidbody rb;

    // Start is called before the first frame update
    void Awake()
    {
        //Initialize scripts
        arms = GetComponent<Arms>();
        climbing = GetComponent<Climbing>();

        //Setup player
        playerObject = GameObject.Find("Player");
        player = playerObject.GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        if (arms.isSwinging)
        {
            SetChild();
        }
    }

    void SetChild()
    {

    }
}
