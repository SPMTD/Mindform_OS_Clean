using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoClip : MonoBehaviour
{
    PlayerMove playerMove;
    MouseLook mouseLook;
    CheckArea checkArea;

    //Player
    Transform player;
    Camera playerCam;
    GameObject crosshair;
    Rigidbody rb;
    CapsuleCollider capsuleCollider;

    public bool noclip;
    public float gravity;
    public float playerSpeed = .01f;

    // Start is called before the first frame update
    void Start()
    {
        //Player
        player = GetComponent<Transform>();

        //Camera
        playerCam = player.GetComponentInChildren<Camera>();
        mouseLook = playerCam.GetComponent<MouseLook>();
        checkArea = player.GetComponent<CheckArea>();

        //Crosshair
        crosshair = GameObject.Find("Crosshair");

        //Components
        playerMove = GetComponent<PlayerMove>();
        rb = player.GetComponent<Rigidbody>();
        capsuleCollider = player.GetComponent<CapsuleCollider>();

        //save default gravity
        gravity = playerMove.gravity;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(InputManager.IM.noClip) && !noclip)
        {
            noclip = true;
            
        }
        else if (Input.GetKeyDown(InputManager.IM.noClip) && noclip)
        {
            noclip = false;
           
        }

        if (!noclip)
            return;
        else if (noclip)
        {
            Vector3 move = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));

            if (Input.GetButton("Jump"))
                move.y = .5f;
            if (Input.GetKey(KeyCode.LeftShift))
                move.y = -.5f;

            if (move != Vector3.zero)
            {
                player.transform.Translate(move * Time.deltaTime * playerSpeed);
            }

            if (!mouseLook.enabled)
                mouseLook.enabled = true;
        }
    }

    private void LateUpdate()
    {
        if (noclip)
        {
            player.gameObject.layer = 0;

            /*if (crosshair.activeSelf)
                crosshair.SetActive(false);*/

            rb.useGravity = false;
            rb.detectCollisions = false;
            rb.collisionDetectionMode = CollisionDetectionMode.Discrete;
            rb.mass = 0;
            rb.isKinematic = true;

            playerMove.slidingCoat.SetActive(false);
            playerMove.enabled = false;

            capsuleCollider.enabled = false;
        }
        else
        {
            player.gameObject.layer = 10;
            mouseLook.enabled = false;

            /*if (!crosshair.activeSelf)
                crosshair.SetActive(true);*/

            if (!checkArea.antiGravity)
                rb.useGravity = true;
            rb.detectCollisions = true;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
            rb.mass = 1;
            rb.isKinematic = false;

            playerMove.slidingCoat.SetActive(true);
            playerMove.enabled = true;

            capsuleCollider.enabled = true;
        }
    }
}
