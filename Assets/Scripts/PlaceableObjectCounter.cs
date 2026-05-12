using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlaceableObjectCounter : MonoBehaviour
{

    /// <summary>
    /// --------------------- OBSOLETE --------------------
    /// </summary>

    //Canvas
    public Canvas canvas;
    public Text counterText;

    //Assignables                
    ///Scripts
    public GameObject player;
    public PlayerMove pm;
    public Arms arms;
    public Climbing climbing;


    void Update()
    {      
        //Won't function until player spawns in properly
        if (UserSession.amountOfPlaceableObjects != 0)
        {
            SetCounterText(UserSession.amountOfPlaceableObjects);
        }

    }

    //Set the height text in canvas
    private void SetCounterText(float o)
    {
        //One player.y unit == 1m
        counterText.text = "Placeable Objects: " + o.ToString("F0");
    }
}
