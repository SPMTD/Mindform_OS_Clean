using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    //Assingables
    public Transform playerCam;
    public Transform player;
    public LayerMask playerBody;
    public Transform orientation;
    public Climbing climbing;
    public Arms arms;
    public InputManager im;
    public SavePoints sp;
    public TeleportScript teleportScript;
    public CheckArea checkArea;

    //Other
    public Rigidbody rb;
    public GameObject slidingCoat;
    public List<GameObject> checkPoints;
    public List<GameObject> finish;

    //Rotation and look
    private float xRotation;
    private float yRotation;
    private float sensitivity = 50f;
    private float sensMultiplier = 2f;
    private bool clampRotation = false;

    private float desiredX;
    private float lowDesiredX;
    private float highDesiredX;

    //Movement
    public float moveSpeed = 4500;
    public float maxSpeed = 40;
    public float playerSpeed;
    public bool grounded;
    public LayerMask whatIsGround;
    public LayerMask whatIsCoat;

    public float counterMovement = 0.175f;
    private float threshold = 0.01f;
    public float maxSlopeAngle = 75f;

    public float mouseX;
    public float mouseY;

    public float jumpHeight = 1f;
    public float gravity = -9.81f;    

    //Crouch & Slide
    private Vector3 crouchScale = new Vector3(1, 0.5f, 1);
    private Vector3 playerScale;
    public float slideForce = 400;
    public float slideCounterMovement = 0.2f;

    //Jumping and Pull-up
    public bool readyToJump = true;
    private float jumpCooldown = 1f;
    private bool isPullingUp = false;
    public float jumpForce = 550f;
    private float pullUpCooldown = 1f;

    //Falling
    private Vector3 lastFallPos;
    private Vector3 firstFallPos;
    private bool falling = false;
    private float timesFallen = 0;
    private float fallLength = 0;
    private bool checkPosOnce = false;

    //Follower
    public GameObject follower;

    //Input
    float x, y;
    bool jumping, sprinting, crouching;

    //Sliding
    private Vector3 normalVector = Vector3.up;
    private Vector3 wallNormalVector;

    //Teleports
    public bool teleport;

    //Level finish
    public bool finished;
    
    void Awake()
    {
        //Initiate scripts
        sp = GetComponent<SavePoints>();
        teleportScript = GetComponent<TeleportScript>();
        checkArea = GetComponent<CheckArea>();

        rb = GetComponent<Rigidbody>();
        slidingCoat = GameObject.Find("SlidingCoat");

        for (var i = 0; i < 200; i++)
        {
            var tempCheckPoint = GameObject.Find("CheckPoint" + i);
            var tempFinish = GameObject.Find("Finish" + i);

            if (tempCheckPoint != null)
                checkPoints.Add(tempCheckPoint);

            if (tempFinish != null)
            {
                finish.Add(tempFinish);
            }
        }        
    }

    void Start()
    {
        slidingCoat.GetComponent<MeshRenderer>().enabled = false;

        Physics.IgnoreLayerCollision(9, 10);
        Physics.IgnoreLayerCollision(9, 11);

        playerScale = transform.localScale;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;        

       /* if (PlayerPrefs.HasKey("lastPlayerPosX") && PlayerPrefs.GetFloat("lastPlayerPosX") != 0)
        {
            player.transform.position = new Vector3(PlayerPrefs.GetFloat("lastPlayerPosX"), PlayerPrefs.GetFloat("lastPlayerPosY"), PlayerPrefs.GetFloat("lastPlayerPosZ"));
        }*/
    }


    private void FixedUpdate()
    {
        Movement();

        playerSpeed = rb.velocity.magnitude;

        if (climbing.isClimbing)
        {
            jumpForce = 225f;
            moveSpeed = 2500f;            

            //Reset checkPos
            checkPosOnce = false;
        }
        else
        {
            jumpForce = 275f;
            moveSpeed = 2000f;
        }        

        if (!climbing.isClimbing)
        {
            //Makes sure not to constantly check for fall
            if (rb.velocity.y < -2f && !falling)
            {
                /*CheckForFall();*/

                if (!checkPosOnce)
                {
                    firstFallPos = player.transform.position;
                    checkPosOnce = true;
                }
            }

            //Saves position for possible fall
            lastFallPos = player.transform.position;
        }
       
        //if the player is falling but has since hit the ground or saved themselves they stop falling.
        if (falling && grounded || arms.leftGrabbing || arms.rightGrabbing)
        {
            falling = false;
        }

        sensitivity = InputManager.IM.mouseSensitivity;
    }

    private void Update()
    {
        MyInput();
        Look();
    }    

    /// <summary>
    /// Find user input. Should probably be put in it's own class.
    /// </summary>
    private void MyInput()
    {
        x = Input.GetAxisRaw("Horizontal");
        y = Input.GetAxisRaw("Vertical");
        jumping = Input.GetButton("Jump");
        crouching = Input.GetKey(KeyCode.LeftControl);
    }

    private void StartCrouch()
    {
        /*transform.localScale = crouchScale;*/
        transform.position = new Vector3(transform.position.x, transform.position.y - 0.5f, transform.position.z);
        if (rb.velocity.magnitude > 0.5f)
        {
            if (grounded)
            {
                rb.AddForce(orientation.transform.forward * slideForce);
            }
        }
    }

    private void StopCrouch()
    {
        transform.localScale = playerScale;
        transform.position = new Vector3(transform.position.x, transform.position.y + 0.5f, transform.position.z);
    }

    private void Movement()
    {
        //Extra gravity
        rb.AddForce(Vector3.down * Time.deltaTime * 10);

        //Find actual velocity relative to where player is looking
        Vector2 mag = FindVelRelativeToLook();
        float xMag = mag.x, yMag = mag.y;

        //Counteract sliding and sloppy movement
        CounterMovement(x, y, mag);

        //If holding jump && ready to jump, then jump
        if (readyToJump && jumping && !climbing.isClimbing) Jump();

        //If holding jump && ready to jump && player is climbing, then pull up
        if (readyToJump && jumping && climbing.isClimbing) PullUp();

        if (Input.GetButtonUp("Jump"))
        {
            isPullingUp = false;
        }

        //Set max speed
        float maxSpeed = this.maxSpeed;

        //If falling down, add force down so player builds speed
        if (!climbing.isClimbing && !grounded)
        {
            maxSpeed = 80f;
            rb.AddForce(Vector3.down * Time.deltaTime * Mathf.Lerp(0, 50000, Time.deltaTime * 0.75f));

            if (rb.velocity.y < -10f && !checkArea.antiGravity)
            {
                rb.AddForce(Vector3.down * Time.deltaTime * Mathf.Lerp(0, 50000, Time.deltaTime * 2f));
            }
        }
        else
        {
            maxSpeed = 15f;
        }

        //If speed is larger than maxspeed, cancel out the input so you don't go over max speed
        if (x > 0 && xMag > maxSpeed) x = 0;
        if (x < 0 && xMag < -maxSpeed) x = 0;
        if (y > 0 && yMag > maxSpeed) y = 0;
        if (y < 0 && yMag < -maxSpeed) y = 0;

        //Some multipliers
        float multiplier = 1f, multiplierV = 1f;

        // Movement in air
        if (!grounded)
        {
            multiplier = 0.5f;
            multiplierV = 0.5f;

            rb.drag = 1.25f;
            rb.angularDrag = .625f;
        }

        // Movement while sliding
        if (grounded && crouching) multiplierV = 0f;

        //Apply forces to move player
        rb.AddForce(orientation.transform.forward * y * moveSpeed * Time.deltaTime * multiplier * multiplierV);
        rb.AddForce(orientation.transform.right * x * moveSpeed * Time.deltaTime * multiplier);
    }

    private void Jump()
    {
        if (grounded && readyToJump)
        {
            readyToJump = false;

            //Add jump forces
            rb.AddForce(Vector2.up * jumpForce * 1.5f);
            rb.AddForce(normalVector * jumpForce * 0.5f);

            //If jumping while falling, reset y velocity.
            Vector3 vel = rb.velocity;
            if (rb.velocity.y < 0.5f)
                rb.velocity = new Vector3(vel.x, 0, vel.z);
            else if (rb.velocity.y > 0)
                rb.velocity = new Vector3(vel.x, vel.y / 2, vel.z);

            Invoke(nameof(ResetJump), jumpCooldown);
        }
    }

    private void PullUp()
    {
        //Pull up input and physics
        if (climbing.isClimbing && readyToJump)
        {
            readyToJump = false;

            if (arms.lSphere && arms.rSphere)
            {                
                if (rb.velocity.y < 15f /*&& (arms.offsetLHandBody.y > -4f && arms.offsetLHandBody.y < 10f) && (arms.offsetRHandBody.y > -4f && arms.offsetRHandBody.y < 10f)*/)
                {
                    if (climbing.grabbingLedge)
                    {
                        LedgeClimbUp();
                    }
                    else
                    {
                        isPullingUp = true;

                        //Add pull up forces
                        rb.AddForce(Vector2.up * jumpForce * 2.5f);
                        rb.AddForce(normalVector * jumpForce * 0.5f);

                        //If pulling up while falling, reset y velocity.
                        Vector3 vel = rb.velocity;
                        if (rb.velocity.y < 0.5f)
                            rb.velocity = new Vector3(vel.x, 0, vel.z);
                        else if (rb.velocity.y > 0)
                            rb.velocity = new Vector3(vel.x, vel.y / 2, vel.z);

                        //Delete hands to prevent jerky motion
                        arms.DeleteHand(true);
                        arms.DeleteHand(false);
                    }                    
                }
            }

            if ((arms.lSphere && !arms.rSphere) || (!arms.lSphere && arms.rSphere))
            {
                if (rb.velocity.y < 15f /*&& (arms.offsetLHandBody.y > -1f || arms.offsetLHandBody.y < 7f) && (arms.offsetRHandBody.y > -1f || arms.offsetRHandBody.y < 7f)*/)
                {
                    if (climbing.grabbingLedge)
                    {
                        LedgeClimbUp();
                    }
                    else
                    {
                        isPullingUp = true;

                        //Add pull up forces
                        rb.AddForce(Vector2.up * jumpForce * 1.25f);
                        rb.AddForce(normalVector * jumpForce * 0.5f);

                        //If pulling up while falling, reset y velocity.
                        Vector3 vel = rb.velocity;
                        if (rb.velocity.y < 0.5f)
                            rb.velocity = new Vector3(vel.x, 0, vel.z);
                        else if (rb.velocity.y > 0)
                            rb.velocity = new Vector3(vel.x, vel.y / 2, vel.z);
                    }
                }
            }            
            Invoke(nameof(ResetJump), pullUpCooldown);
        }
    }

    private void ResetJump()
    {
        readyToJump = true;
    }

    float currentDesiredX = -500f;
    private void Look()
    {
        mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.fixedDeltaTime * sensMultiplier;
        mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.fixedDeltaTime * sensMultiplier;

        //Find current look rotation
        Vector3 rot = playerCam.transform.localRotation.eulerAngles;
        desiredX = rot.y + mouseX;       

        //Rotate, and also make sure we dont over- or under-rotate.
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        //Save body rotation of player whilst not climbing        
        if (!climbing.isClimbing && !clampRotation)
        {
            currentDesiredX = desiredX;            
        }

        //Perform the rotations
        playerCam.transform.localRotation = Quaternion.Euler(xRotation, desiredX, 0);
        orientation.transform.localRotation = Quaternion.Euler(0, desiredX, 0);    
    }

    private void CounterMovement(float x, float y, Vector2 mag)
    {
        if (!grounded || jumping) return;

        //Slow down sliding
        if (crouching)
        {
            rb.AddForce(moveSpeed * Time.deltaTime * -rb.velocity.normalized * slideCounterMovement);
            return;
        }

        //Counter movement
        if (Mathf.Abs(mag.x) > threshold && Mathf.Abs(x) < 0.05f || (mag.x < -threshold && x > 0) || (mag.x > threshold && x < 0))
        {
            rb.AddForce(moveSpeed * orientation.transform.right * Time.deltaTime * -mag.x * counterMovement);
        }
        if (Mathf.Abs(mag.y) > threshold && Mathf.Abs(y) < 0.05f || (mag.y < -threshold && y > 0) || (mag.y > threshold && y < 0))
        {
            rb.AddForce(moveSpeed * orientation.transform.forward * Time.deltaTime * -mag.y * counterMovement);
        }

        //Limit diagonal running. This will also cause a full stop if sliding fast and un-crouching, so not optimal.
        if (Mathf.Sqrt((Mathf.Pow(rb.velocity.x, 2) + Mathf.Pow(rb.velocity.z, 2))) > maxSpeed)
        {
            float fallspeed = rb.velocity.y;
            Vector3 n = rb.velocity.normalized * maxSpeed;
            rb.velocity = new Vector3(n.x, fallspeed, n.z);
        }
    }

    /// <summary>
    /// Find the velocity relative to where the player is looking
    /// Useful for vectors calculations regarding movement and limiting movement
    /// </summary>
    /// <returns></returns>
    public Vector2 FindVelRelativeToLook()
    {
        float lookAngle = orientation.transform.eulerAngles.y;
        float moveAngle = Mathf.Atan2(rb.velocity.x, rb.velocity.z) * Mathf.Rad2Deg;

        float u = Mathf.DeltaAngle(lookAngle, moveAngle);
        float v = 90 - u;

        float magnitue = rb.velocity.magnitude;
        float yMag = magnitue * Mathf.Cos(u * Mathf.Deg2Rad);
        float xMag = magnitue * Mathf.Cos(v * Mathf.Deg2Rad);

        return new Vector2(xMag, yMag);
    }

    private int finishClimbed;
    /// <summary>
    /// Moves player upon ledge
    /// </summary>
    private void LedgeClimbUp()
    {
        arms.DeleteHand(true);
        arms.DeleteHand(false);

        GameObject closestCheckpoint = GetClosestCheckPoint(checkPoints);
        GameObject closestFinish = GetClosestCheckPoint(finish);

        Vector3 checkPointMovementPosition = closestCheckpoint.transform.position;
        Vector3 finishPosition = closestFinish.transform.position;

        /*checkPointMovementPosition.y += 12f;    */    

        /*player.transform.position = Vector3.Lerp(player.transform.position, checkPointMovementPosition, Time.deltaTime * 10);*/
/*
        if (playerCam.transform.rotation.y < 0f || playerCam.transform.rotation.y > 45f || playerCam.transform.rotation.y < 135f || playerCam.transform.rotation.y > 180f)
        {
            Debug.Log("Naar voren");
            checkPointMovementPosition.x += 5f;
        }
        if (playerCam.transform.rotation.y > 0f || playerCam.transform.rotation.y < 45f || playerCam.transform.rotation.y > 135f || playerCam.transform.rotation.y < -180f)
        {
            Debug.Log("Naar achteren");
            checkPointMovementPosition.x -= 5f;
        }*/

        Debug.Log("finish pos: " + finishPosition);

        if (UserSession.playerHeight < 12f)
        {
            teleportScript.TeleportPlayer(finish[0].transform.position);

            finishClimbed += 1;
        }        
        else
        {
            teleportScript.TeleportPlayer(finish[finishClimbed].transform.position);

            finishClimbed += 1;
        }

        Debug.Log(rb.velocity);

/*        return;
*/    }

    GameObject GetClosestCheckPoint(List<GameObject> cps)
    {
        GameObject tMin = null;
        float minDist = Mathf.Infinity;
        Vector3 currentPos = transform.position;
        foreach (GameObject t in cps)
        {
            float dist = Vector3.Distance(t.transform.position, currentPos);
            if (dist < minDist)
            {
                tMin = t;
                minDist = dist;
            }
        }
        return tMin;
    }

    private bool IsFloor(Vector3 v)
    {
        float angle = Vector3.Angle(Vector3.up, v);        
        return angle < maxSlopeAngle;
    }

    private bool cancellingGrounded;

    /// <summary>
    /// Handle ground detection
    /// </summary>
    private void OnCollisionStay(Collision other)
    {
        //Make sure we are only checking for walkable layers
        int layer = other.gameObject.layer;
        if (whatIsGround != (whatIsGround | (1 << layer))) return;

        //Iterate through every collision in a physics update
        for (int i = 0; i < other.contactCount; i++)
        {
            Vector3 normal = other.contacts[i].normal;
            //FLOOR
            if (IsFloor(normal))
            {
                grounded = true;
                cancellingGrounded = false;
                normalVector = normal;

                rb.drag = 2f;
                rb.angularDrag = 1f;

                //Check for other tags
                if (other.collider.tag == "SavePoint")
                    sp.isOnSavePoint = true;
                else if (other.collider.tag == "Teleporter")
                    teleport = true;
                else if (other.collider.tag == "LevelFinish")
                    finished = true;

                //Reset tags
                else
                {
                    sp.isOnSavePoint = false;
                    teleport = false;
                }

                CancelInvoke(nameof(StopGrounded));
            }
        }

        //Invoke ground/wall cancel, since we can't check normals with CollisionExit
        float delay = 1.1f;
        if (!cancellingGrounded)
        {            
            cancellingGrounded = true;
            Invoke(nameof(StopGrounded), Time.deltaTime * delay);
        }
    }


    private void StopGrounded()
    {
        grounded = false;
        sp.isOnSavePoint = false;
    }

    /// <summary>
    /// Checks for possible falling scenarios:
    /// Scenario 1: Player jumps and misses hold or simply forgets to hold on --> hits ground                               DONE
    /// Scenario 2: Player jumps and misses hold or simply forgets to hold on --> saves themselves                          DONE
    ///             Possible problems : might not feel like fall if it's not that far --> possible restrictions needed      RESTRICTIONS STILL NEED TO BE SPECIFIED
    /// Scenario 3: Player breaks from hold --> hits ground                                                                 DONE
    /// Scenario 4: Player breaks from hold --> saves themselves                                                            DONE
    ///             Possible poblems : same as Scenario 2                                                                   RESTRICTIONS STILL NEED TO BE SPECIFIED
    /// Also counts amount of falls and stores them.                                                                        DONE
    /// </summary>
    private void CheckForFall()
    {
        Vector3 lastPosition = lastFallPos;
        Vector3 firstPosition = firstFallPos;

        //Scenario 1
        //Checks for negative y velocity and if it's not a jump
        if (rb.velocity.y < -7.5f && readyToJump)
        {
            RaycastHit fallHit;
            if (Physics.SphereCast(player.transform.position, .25f, Vector3.down, out fallHit, 2f, whatIsGround))
            {
                falling = true;
                timesFallen += 1;

                Debug.Log("Gevallen" + "nr: " + timesFallen);

                fallLength = firstPosition.y - fallHit.point.y;
            }            
        }
    }

    private void OnJointBreak(float breakForce)
    {
        if (arms.leftGrabbing && !arms.rightGrabbing)
        {            
            arms.leftGrabbing = false;
            arms.DeleteHand(true);

            Debug.Log("Linkerarm brak af");
            Debug.Log("breakforce: " + breakForce);
        }

        if (!arms.leftGrabbing && arms.rightGrabbing)
        {            
            arms.rightGrabbing = false;
            arms.DeleteHand(false);

            Debug.Log("Rechterarm brak af");
            Debug.Log("breakforce: " + breakForce);
        }

        if (arms.leftGrabbing && arms.rightGrabbing)
        {            
            arms.leftGrabbing = false;
            arms.rightGrabbing = false;
            arms.DeleteHand(true);
            arms.DeleteHand(false);

            Debug.Log("Beide armen braken af");
            Debug.Log("breakforce: " + breakForce);
        }
    }
}
