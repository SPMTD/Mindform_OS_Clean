using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SavePoints : MonoBehaviour
{
    //Scripts
    PlayerMove pm;

    //Gameobjects
    public GameObject savePoint;

    //Vectors
    public static Vector3 lastPlayerPos;

    //Bools
    public bool isOnSavePoint = false;

    // Start is called before the first frame update
    void Start()
    {
        //Initiate scripts
        pm = GetComponent<PlayerMove>();
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (isOnSavePoint)
        {
            lastPlayerPos = pm.player.position;

            //Update usersession last position
            UserSession.lastPlayerPosX = lastPlayerPos.x;
            UserSession.lastPlayerPosY = lastPlayerPos.y + 2f;
            UserSession.lastPlayerPosZ = lastPlayerPos.z;
        }
    }
}
