using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialTeleportScript : MonoBehaviour
{
    /// <summary>
    /// --------------------- OBSOLETE --------------------
    /// </summary>

    [SerializeField]
    PlayerMove playerMove;
    [SerializeField]
    TeleportScript teleportScript;

    //Player values
    bool tutorial;
    float zAxis;
    Vector3 playerPos;    

    //Teleporters and markers
    [SerializeField]
    List<GameObject> teleporters;
    [SerializeField]
    List<GameObject> markers;

    // Start is called before the first frame update
    void Start()
    {        
        //Fill lists
        for (int i = 1; i < 6; i++)
        {
            GameObject tempTeleporterObject = GameObject.Find("TutorialTeleporter" + i);
            GameObject tempMarkerObject = GameObject.Find("TutorialMarker" + i);

            teleporters.Add(tempTeleporterObject);
            markers.Add(tempMarkerObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        //Update player values to track
        playerPos = playerMove.player.transform.position;
        zAxis = playerPos.z;

        if (playerMove.teleport && UserSession.tutorial)
        {
            playerMove.teleport = false;

            if (zAxis > -132f)
                teleportScript.TeleportPlayer(markers[0].transform.position);
            if (zAxis < -132f && zAxis > -173f)
                teleportScript.TeleportPlayer(markers[1].transform.position);
            if (zAxis < -173f && zAxis > -208f)
                    teleportScript.TeleportPlayer(markers[2].transform.position);
            if (zAxis < -208f && zAxis > -248f)
                    teleportScript.TeleportPlayer(markers[3].transform.position);
            if (zAxis < -248f)
                    teleportScript.TeleportPlayer(markers[4].transform.position);
        }
    }

    private void FixedUpdate()
    {
        if (playerPos.x > 10000)
        {
            UserSession.tutorial = true;
        }
        else
        {
            UserSession.tutorial = false;
        }
    }
}
