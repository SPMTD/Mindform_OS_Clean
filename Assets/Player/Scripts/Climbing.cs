using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Climbing : MonoBehaviour
{
    //Scipts
    public Arms arms;
    public Swinging swinging;
    public PlayerForceWarning playerForceWarning;
    public PlayerMove playerMove;
    public HeightController heightController;
    public Menu menu;
    public LoadNextScene loadNextScene;
    public PlayerPlaceObject playerPlaceObject;
    public IKControl lIKC, rIKC;
    public TeleportScript teleportScript;
    public AudioManager audioManager;
    public EndingScript endingScript;

    public bool leftHand = false;
    public bool rightHand = false;
    public bool isClimbing = false;
    public bool isSwinging = false;
    public bool grabbingLedge = false;
    public bool leftIsSlidingLeft, leftIsSlidingRight;
    public bool rightIsSlidingLeft, rightIsSlidingRight;
    public bool isSliding = false;
    public bool brokeOffHold = false;

    float slideSpeed = .5f;

    public Transform l_Helper, r_Helper, mainCamera, player;
    public GameObject lSphere;
    public GameObject rSphere;

    public ParticleSystem leftHandParticleSystem;
    public ParticleSystem rightHandParticleSystem;

    //Audio
    public AudioSource leftHandSource;
    public AudioSource rightHandSource;
    public AudioClip grabbingHoldAudioClip;

    //LayerMasks
    public LayerMask whatIsGrabbable, whatIsMountain;

    //Joints
    public ConfigurableJoint lArmJoint;
    public ConfigurableJoint rArmJoint;

    //Vectors
    private Vector3 leftHandGrabbingPoint;
    private Vector3 rightHandGrabbingPoint;
    private Vector3 leftJointGrabbingPoint;
    private Vector3 rightJointGrabbingPoint;

    //Holds
    [HideInInspector]
    public bool leftFlakeHold = false;
    [HideInInspector]
    public bool rightFlakeHold = false;
    [HideInInspector]
    public bool leftPinchHold = false;
    [HideInInspector]
    public bool rightPinchHold = false;
    [HideInInspector]
    public bool leftUnderclingHold = false;
    [HideInInspector]
    public bool rightUnderclingHold = false;
    [HideInInspector]
    public bool leftJugHold = false;
    [HideInInspector]
    public bool rightJugHold = false;
    [HideInInspector]
    public bool leftCrimpHold = false;
    [HideInInspector]
    public bool rightCrimpHold = false;
    [HideInInspector]
    public bool leftLedgeHold = false;
    [HideInInspector]
    public bool rightLedgeHold = false;
    [HideInInspector]
    public bool firstRouteStartHold = false;
    [HideInInspector]
    public bool firstRouteEndHold = false;

    //Raycasts
    RaycastHit leftHit;
    RaycastHit rightHit;

    private void Start()
    {
        //Setup scripts
        arms = GetComponent<Arms>();
        swinging = GetComponent<Swinging>();
        playerMove = GetComponentInParent<PlayerMove>();
        teleportScript = GetComponentInParent<TeleportScript>();

        playerForceWarning = GameObject.Find("PlayerForceCanvas").GetComponent<PlayerForceWarning>();

        //Setup player and camera
        mainCamera = GetComponentInParent<Transform>();
        player = GameObject.Find("Player").GetComponent<Transform>();

        //Setup Animation controller
        lIKC = lSphere.GetComponent<IKControl>();
        rIKC = rSphere.GetComponent<IKControl>();

        //Setup particle systems
        leftHandParticleSystem = lSphere.GetComponentInChildren<ParticleSystem>();
        rightHandParticleSystem = rSphere.GetComponentInChildren<ParticleSystem>();
    }

    private void FixedUpdate()
    {
        if (arms.leftGrabbing)
        {
            
        }
        if (arms.rightGrabbing)
        {
            
        }
    }

    private void LateUpdate()
    {
        if (isClimbing)
        {
            CheckHands();
            UpdateHandPositionOnHold();
        }

        //if ((leftIsSlidingLeft && arms.leftGrabbing) || (rightIsSlidingLeft && arms.rightGrabbing))
        //    StartSlidingLeft();

        //if ((leftIsSlidingRight && arms.leftGrabbing) || (rightIsSlidingRight && arms.rightGrabbing))
        //    StartSlidingRight();

        if (!arms.leftGrabbing)
        {
            leftIsSlidingLeft = false;
            leftIsSlidingRight = false;
            isSliding = false;
        }
        if (!arms.rightGrabbing)
        {
            rightIsSlidingLeft = false;
            rightIsSlidingRight = false;
            isSliding = false;
        }
    }

    public void StartClimbingLeft(RaycastHit hit, Collider col, string pos)
    {
        leftHit = hit;       
       
        leftHandGrabbingPoint = new Vector3(hit.point.x, hit.point.y, hit.point.z);
        leftJointGrabbingPoint = new Vector3(hit.point.x, hit.point.y, hit.point.z);

        if (!isClimbing || (arms.rightGrabbing && !arms.leftGrabbing))
        {
            //Non climbing rotation
            lSphere.transform.rotation = Quaternion.Euler(90, mainCamera.transform.eulerAngles.y - 180f, lSphere.transform.rotation.z);

            //start climbing
            arms.leftGrabbing = true;
            isClimbing = true;

            //Play audio clip
            audioManager.PlayAudio(leftHandSource, grabbingHoldAudioClip);

            //Play particle system animation
            if (!leftHandParticleSystem.isPlaying)
            {
                leftHandParticleSystem.Stop();
                leftHandParticleSystem.enableEmission = true;
                leftHandParticleSystem.Play();
            }                
            else
            {
                leftHandParticleSystem.Stop();
                leftHandParticleSystem.enableEmission = true;
                leftHandParticleSystem.Play();
            }

            CreateArmJoint(true);
        }

        //Z rotation of grabbed hold
        float leftLookObjZ = hit.transform.localRotation.eulerAngles.z;

        //if the Z rotation of the hold exceeds 20 degrees, slide the the hands to the lowest point.
        if (leftLookObjZ > 20 && leftLookObjZ < 160)
        {
            RaycastHit rotationHit;
            if (Physics.SphereCast(hit.transform.position, .25f, hit.collider.transform.up, out rotationHit, whatIsGrabbable))
            {
                Debug.DrawRay(hit.transform.position, hit.collider.transform.up, Color.magenta, 10);

                Debug.Log("left");

                leftIsSlidingLeft = true;
            }
        }
        else if (leftLookObjZ > 200 && leftLookObjZ < 340)
        {
            RaycastHit rotationHit;
            if (Physics.SphereCast(hit.transform.position, .25f, -hit.collider.transform.up, out rotationHit, whatIsGrabbable))
            {
                Debug.DrawRay(hit.transform.position, -hit.transform.up, Color.green, 10);

                Debug.Log("right");

                leftIsSlidingRight = true;
            }
        }
        else
        {
            if (leftPinchHold)
                leftHandGrabbingPoint = hit.point;
            /*if (leftUnderclingHold)
                leftHandGrabbingPoint = new Vector3(hit.point.x, col.bounds.center.y - .75f, hit.point.z);*/
            else
                leftHandGrabbingPoint = new Vector3(hit.point.x, col.bounds.center.y - .25f, hit.point.z);

            leftIsSlidingLeft = false;
            leftIsSlidingRight = false;
        }

        //TODO:
        //use angle of hold to rotate hands
    }

    public void StartClimbingRight(RaycastHit hit, Collider col)
    {
        rightHit = hit;        

        rightHandGrabbingPoint = new Vector3(hit.point.x, hit.point.y, hit.point.z);
        rightJointGrabbingPoint = new Vector3(hit.point.x, hit.point.y, hit.point.z);

        //Setup climbing
        if (!isClimbing || (arms.leftGrabbing && !arms.rightGrabbing))
        {
            //Last rotational adjustment before climbing
            rSphere.transform.rotation = Quaternion.Euler(90, mainCamera.transform.eulerAngles.y - 180f, rSphere.transform.rotation.z);

            arms.rightGrabbing = true;
            isClimbing = true;

            //Play audio clip
            audioManager.PlayAudio(rightHandSource, grabbingHoldAudioClip);

            //Play particle system animation
            if (!rightHandParticleSystem.isPlaying)
            {
                rightHandParticleSystem.enableEmission = true;
                rightHandParticleSystem.Play();
            }                
            else
            {
                rightHandParticleSystem.Stop();
                rightHandParticleSystem.Play();
            }

            CreateArmJoint(false);

            //Update position
            rSphere.transform.position = Vector3.MoveTowards(rSphere.transform.position, rightHandGrabbingPoint, hit.distance);
        }

        //Z rotation of grabbed hold
        float rightLookObjectZ = hit.transform.localRotation.eulerAngles.z;            

        //if the Z rotation of the hold exceeds 20 degrees either side, slide the the hands to the lowest point.
        if (rightLookObjectZ > 20 && rightLookObjectZ < 160)
        {
            RaycastHit rotationHit;
            if (Physics.SphereCast(hit.transform.position, .25f, hit.collider.transform.up, out rotationHit, whatIsGrabbable))
            {
                Debug.DrawRay(hit.transform.position, hit.collider.transform.up, Color.magenta, 10);
                /*Debug.Log(rotationHit.point);*/

                /*rightHit = rotationHit;*/

                rightIsSlidingLeft = true;
                //StartSlidingLeft(rotationHit);  
            }
        }
        else if (rightLookObjectZ > 200 && rightLookObjectZ < 340)
        {
            RaycastHit rotationHit;
            if (Physics.SphereCast(hit.transform.position, .25f, -hit.collider.transform.up, out rotationHit, whatIsGrabbable))
            {
                Debug.DrawRay(hit.transform.position, -hit.transform.up, Color.green, 10);
                /*Debug.Log(rotationHit.point);*/

                /*rightHit = rotationHit;*/

                rightIsSlidingRight = true;
                //StartSlidingRight(rotationHit);
            }
        }
        else
        {
            //Check for hold
            if (rightPinchHold)
                rightHandGrabbingPoint = hit.point;
            /*if (rightUnderclingHold)
                rightHandGrabbingPoint = new Vector3(hit.point.x, col.bounds.center.y - .75f, hit.point.z);*/
            else
                rightHandGrabbingPoint = new Vector3(hit.point.x, col.bounds.center.y - .25f, hit.point.z);

            rightIsSlidingLeft = false;
            rightIsSlidingRight = false;
        }

        //TODO:
        //use angle of hold to rotate hands
    }

    /// <summary>
    /// Function to manage sliding for the left hand along a steep enough hold
    /// </summary>
    public void StartSlidingLeft()
    {
        isSliding = true;

        Vector3 leftSlidingVector;
        Vector3 rightSlidingVector;

        if (lSphere)
        {
            //Move hand towards vector
            if (leftIsSlidingLeft)
            {
                //Y rotation of grabbed hold
                float leftLookObjectY = leftHit.transform.localRotation.eulerAngles.y;

                //X rotation of parent of grabbed hold
                float leftLookObjectParentX = leftHit.collider.transform.parent.localRotation.eulerAngles.x;

                //if the y rotation of the hold exceeds 20 degrees either side, slide the the hands to the lowest point.
                if (leftLookObjectY > 20 && leftLookObjectY < 160)
                {
                    //If X rotation of parent exceeds 10 degrees either side, slide the hand towards the wall
                    if (leftLookObjectParentX > 10 && leftLookObjectParentX < 170)
                    {
                        leftSlidingVector = new Vector3(leftHit.collider.bounds.min.x, leftHit.collider.bounds.min.y, leftHit.collider.bounds.min.z - .05f);
                    }
                    else if (leftLookObjectParentX > 190 && leftLookObjectParentX < 350)
                    {
                        leftSlidingVector = new Vector3(leftHit.collider.bounds.min.x, leftHit.collider.bounds.min.y, leftHit.collider.bounds.max.z + 0.5f);
                    }
                    else
                    {
                        leftSlidingVector = new Vector3(leftHit.collider.bounds.min.x, leftHit.collider.bounds.min.y, leftHit.collider.bounds.max.z);
                    }                    
                }
                else if (leftLookObjectY > 200 && leftLookObjectY < 340)
                {
                    //If X rotation of parent exceeds 10 degrees either side, slide the hand towards the wall
                    if (leftLookObjectParentX > 10 && leftLookObjectParentX < 170)
                    {
                        leftSlidingVector = new Vector3(leftHit.collider.bounds.max.x, leftHit.collider.bounds.min.y, leftHit.collider.bounds.max.z - 0.5f);
                    }
                    else if (leftLookObjectParentX > 190 && leftLookObjectParentX < 350)
                    {
                        leftSlidingVector = new Vector3(leftHit.collider.bounds.max.x, leftHit.collider.bounds.min.y, leftHit.collider.bounds.max.z + 0.5f);
                    }
                    else
                    {
                        leftSlidingVector = new Vector3(leftHit.collider.bounds.max.x, leftHit.collider.bounds.min.y, leftHit.collider.bounds.max.z);
                    }                                                           
                }
                else
                {
                    //If X rotation of parent exceeds 10 degrees either side, slide the hand towards the wall
                    if (leftLookObjectParentX > 10 && leftLookObjectParentX < 170)
                    {
                        //Debug.Log("tussen 10-170: " + leftLookObjectParentX);
                        leftSlidingVector = new Vector3(leftHit.collider.bounds.max.x, leftHit.collider.bounds.min.y, leftHit.collider.bounds.min.z - .05f);
                    }
                    else if (leftLookObjectParentX > 190 && leftLookObjectParentX < 350)
                    {
                        //Debug.Log("tussen 190-350: " + leftLookObjectParentX);
                        leftSlidingVector = new Vector3(leftHit.collider.bounds.max.x, leftHit.collider.bounds.min.y, leftHit.collider.bounds.min.z + .05f);
                    }
                    else
                    {
                        //Debug.Log(leftHit.collider.transform.parent.localRotation.eulerAngles.x);
                        leftSlidingVector = new Vector3(leftHit.collider.bounds.max.x, leftHit.collider.bounds.min.y, leftHit.collider.bounds.min.z);
                    }                    
                }

                //Debug.Log("sliding left: " + leftSlidingVector + " + " + leftHit.transform.localRotation.eulerAngles.y);

                lSphere.transform.position = Vector3.Lerp(lSphere.transform.localPosition, leftSlidingVector, Time.deltaTime * slideSpeed);
                lArmJoint.connectedAnchor = Vector3.Lerp(lArmJoint.connectedAnchor, leftSlidingVector, Time.deltaTime * slideSpeed);
            }
        }

        if (rSphere)
        {
            //Move hand towards vector
            if (rightIsSlidingLeft)
            {
                //Y rotation of grabbed hold
                float rightLookObjectY = rightHit.transform.localRotation.eulerAngles.y;

                //X rotation of parent of grabbed hold
                float rightLookObjectParentX = rightHit.collider.transform.parent.localRotation.eulerAngles.x;

                //if the y rotation of the hold exceeds 20 degrees either side, slide the the hands to the lowest point.
                if (rightLookObjectY > 20 && rightLookObjectY < 160)
                {
                    //If X rotation of parent exceeds 10 degrees either side, slide the hand towards the wall
                    if (rightLookObjectParentX > 10 && rightLookObjectParentX < 170)
                    {                        
                        rightSlidingVector = new Vector3(rightHit.collider.bounds.min.x, rightHit.collider.bounds.min.y, rightHit.collider.bounds.min.z - .05f);
                    }
                    else if (rightLookObjectParentX > 190 && rightLookObjectParentX < 350)
                    {
                        rightSlidingVector = new Vector3(rightHit.collider.bounds.min.x, rightHit.collider.bounds.min.y, rightHit.collider.bounds.max.z + .05f);
                    }
                    else
                    {
                        rightSlidingVector = new Vector3(rightHit.collider.bounds.min.x, rightHit.collider.bounds.min.y, rightHit.collider.bounds.max.z);
                    }                    
                }
                else if (rightLookObjectY > 200 && rightLookObjectY < 340)
                {
                    //If X rotation of parent exceeds 10 degrees either side, slide the hand towards the wall
                    if (rightLookObjectParentX > 10 && rightLookObjectParentX < 170)
                    {
                        rightSlidingVector = new Vector3(rightHit.collider.bounds.max.x, rightHit.collider.bounds.min.y, rightHit.collider.bounds.max.z - .05f);
                    }
                    else if (rightLookObjectParentX > 190 && rightLookObjectParentX < 350)
                    {
                        rightSlidingVector = new Vector3(rightHit.collider.bounds.max.x, rightHit.collider.bounds.min.y, rightHit.collider.bounds.max.z + .05f);
                    }
                    else
                    {
                        rightSlidingVector = new Vector3(rightHit.collider.bounds.max.x, rightHit.collider.bounds.min.y, rightHit.collider.bounds.max.z);
                    }
                    
                }
                else
                {
                    //If X rotation of parent exceeds 10 degrees either side, slide the hand towards the wall
                    if (rightLookObjectParentX > 10 && rightLookObjectParentX < 170)
                    {
                        rightSlidingVector = new Vector3(rightHit.collider.bounds.max.x, rightHit.collider.bounds.min.y, rightHit.collider.bounds.min.z - .05f);
                    }
                    else if (rightLookObjectParentX > 190 && rightLookObjectParentX < 350)
                    {
                        rightSlidingVector = new Vector3(rightHit.collider.bounds.max.x, rightHit.collider.bounds.min.y, rightHit.collider.bounds.min.z + .05f);
                    }
                    else
                    {
                        rightSlidingVector = new Vector3(rightHit.collider.bounds.max.x, rightHit.collider.bounds.min.y, rightHit.collider.bounds.min.z);
                    }                    
                }

                //Debug.Log(rightSlidingVector + " + " + rightHit.transform.localRotation.eulerAngles.y);

                rSphere.transform.position = Vector3.Lerp(rSphere.transform.localPosition, rightSlidingVector, Time.deltaTime * slideSpeed);
                rArmJoint.connectedAnchor = Vector3.Lerp(rArmJoint.connectedAnchor, rightSlidingVector, Time.deltaTime * slideSpeed);
            }
        }        
    }

    /// <summary>
    /// Function to manage sliding for the right hand along a steep enough hold
    /// </summary>
    public void StartSlidingRight()
    {
        isSliding = true;

        Vector3 leftSlidingVector;
        Vector3 rightSlidingVector;

        //Setup sliding vectors
        if (lSphere.activeSelf)
        {
            //Move hands towards vectors
            if (leftIsSlidingRight)
            {
                //Y rotation of grabbed hold
                float leftLookObjectY = leftHit.transform.localRotation.eulerAngles.y;

                //X rotation of parent of grabbed hold
                float leftLookObjectParentX = leftHit.transform.parent.localRotation.eulerAngles.x;

                //if the y rotation of the hold exceeds 20 degrees either side, slide the the hands to the lowest point.
                if (leftLookObjectY > 20 && leftLookObjectY < 160)
                {
                    if (leftLookObjectParentX > 10 && leftLookObjectParentX < 170)
                    {
                        leftSlidingVector = new Vector3(leftHit.collider.bounds.min.x, leftHit.collider.bounds.min.y, leftHit.collider.bounds.max.z - 0.5f);
                    }
                    else if (leftLookObjectParentX > 190 && leftLookObjectParentX < 350)
                    {
                        leftSlidingVector = new Vector3(leftHit.collider.bounds.min.x, leftHit.collider.bounds.min.y, leftHit.collider.bounds.max.z + 0.5f);
                    }
                    else
                    {
                        leftSlidingVector = new Vector3(leftHit.collider.bounds.min.x, leftHit.collider.bounds.min.y, leftHit.collider.bounds.max.z);
                    }                    
                }
                //If X rotation of parent exceeds 10 degrees either side, slide the hand towards the wall
                else if (leftLookObjectY > 200 && leftLookObjectY < 340)
                {
                    if (leftLookObjectParentX > 10 && leftLookObjectParentX < 170)
                    {
                        leftSlidingVector = new Vector3(leftHit.collider.bounds.max.x, leftHit.collider.bounds.min.y, leftHit.collider.bounds.min.z - 0.5f);
                    }
                    else if (leftLookObjectParentX > 190 && leftLookObjectParentX < 350)
                    {
                        leftSlidingVector = new Vector3(leftHit.collider.bounds.max.x, leftHit.collider.bounds.min.y, leftHit.collider.bounds.min.z + 0.5f);
                    }
                    else
                    {
                        leftSlidingVector = new Vector3(leftHit.collider.bounds.max.x, leftHit.collider.bounds.min.y, leftHit.collider.bounds.min.z);
                    }                    
                }
                //If X rotation of parent exceeds 10 degrees either side, slide the hand towards the wall
                else
                {
                    if (leftLookObjectParentX > 10 && leftLookObjectParentX < 170)
                    {
                        leftSlidingVector = new Vector3(leftHit.collider.bounds.min.x, leftHit.collider.bounds.min.y, leftHit.collider.bounds.min.z - 0.5f);
                    }
                    else if (leftLookObjectParentX > 190 && leftLookObjectParentX < 350)
                    {
                        leftSlidingVector = new Vector3(leftHit.collider.bounds.min.x, leftHit.collider.bounds.min.y, leftHit.collider.bounds.min.z + 0.5f);
                    }
                    else
                    {
                        leftSlidingVector = new Vector3(leftHit.collider.bounds.min.x, leftHit.collider.bounds.min.y, leftHit.collider.bounds.min.z);
                    }                    
                }

                //Debug.Log(leftSlidingVector + " + " + leftHit.transform.localRotation.eulerAngles.y);

                lSphere.transform.position = Vector3.Lerp(lSphere.transform.localPosition, leftSlidingVector, Time.deltaTime * slideSpeed);
                lArmJoint.connectedAnchor = Vector3.Lerp(lArmJoint.connectedAnchor, leftSlidingVector, Time.deltaTime * slideSpeed);
            }            

            /*Debug.Log(lSphere.transform.position);*/
        }            

        if (rSphere.activeSelf)
        {            
            if (rightIsSlidingRight)
            {
                //Y rotation of grabbed hold
                float rightLookObjectY = rightHit.transform.localRotation.eulerAngles.y;

                //X rotation of parent of grabbed hold
                float rightLookObjectParentX = rightHit.transform.parent.localRotation.eulerAngles.x;

                //if the y rotation of the hold exceeds 20 degrees either side, slide the the hands to the lowest point.
                if (rightLookObjectY > 20 && rightLookObjectY < 160)
                {
                    if (rightLookObjectParentX > 10 && rightLookObjectParentX < 170)
                    {
                        rightSlidingVector = new Vector3(rightHit.collider.bounds.min.x, rightHit.collider.bounds.min.y, rightHit.collider.bounds.max.z - 0.5f);
                    }
                    else if (rightLookObjectParentX > 190 && rightLookObjectParentX < 350)
                    {
                        rightSlidingVector = new Vector3(rightHit.collider.bounds.min.x, rightHit.collider.bounds.min.y, rightHit.collider.bounds.max.z + 0.5f);
                    }
                    else
                    {
                        rightSlidingVector = new Vector3(rightHit.collider.bounds.min.x, rightHit.collider.bounds.min.y, rightHit.collider.bounds.max.z);
                    }                    
                }
                else if (rightLookObjectY > 200 && rightLookObjectY < 340)
                {
                    if (rightLookObjectParentX > 10 && rightLookObjectParentX < 170)
                    {
                        rightSlidingVector = new Vector3(rightHit.collider.bounds.max.x, rightHit.collider.bounds.min.y, rightHit.collider.bounds.min.z - 0.5f);
                    }
                    else if (rightLookObjectParentX > 190 && rightLookObjectParentX < 350)
                    {
                        rightSlidingVector = new Vector3(rightHit.collider.bounds.max.x, rightHit.collider.bounds.min.y, rightHit.collider.bounds.min.z + 0.5f);
                    }
                    else
                    {
                        rightSlidingVector = new Vector3(rightHit.collider.bounds.max.x, rightHit.collider.bounds.min.y, rightHit.collider.bounds.min.z);
                    }
                    
                }
                else
                {
                    if (rightLookObjectParentX > 10 && rightLookObjectParentX < 170)
                    {
                        rightSlidingVector = new Vector3(rightHit.collider.bounds.min.x, rightHit.collider.bounds.min.y, rightHit.collider.bounds.min.z - 0.5f);
                    }
                    else if (rightLookObjectParentX > 190 && rightLookObjectParentX < 350)
                    {
                        rightSlidingVector = new Vector3(rightHit.collider.bounds.min.x, rightHit.collider.bounds.min.y, rightHit.collider.bounds.min.z + 0.5f);
                    }
                    else
                    {
                        rightSlidingVector = new Vector3(rightHit.collider.bounds.min.x, rightHit.collider.bounds.min.y, rightHit.collider.bounds.min.z);
                    }
                    
                }

                //Debug.Log(rightSlidingVector + " + " + rightHit.transform.localRotation.eulerAngles.y);

                rSphere.transform.position = Vector3.Lerp(rSphere.transform.localPosition, rightSlidingVector, Time.deltaTime * slideSpeed);
                rArmJoint.connectedAnchor = Vector3.Lerp(rArmJoint.connectedAnchor, rightSlidingVector, Time.deltaTime * slideSpeed);
            }                

            /*Debug.Log(rSphere.transform.position);*/
        }                          
    }

    void CreateArmJoint(bool l)
    {
        if (l)
        {
            Destroy(lArmJoint);

            if (!lArmJoint)
            {
                if (!isSwinging)
                {
                    
                    lArmJoint = player.gameObject.AddComponent<ConfigurableJoint>();
                    lArmJoint.autoConfigureConnectedAnchor = false;
                    lArmJoint.connectedAnchor = new Vector3(leftJointGrabbingPoint.x, leftJointGrabbingPoint.y, leftJointGrabbingPoint.z);

                    ConfigurableJointMotion lHandXConfigurableJointMotion = new ConfigurableJointMotion();
                    lHandXConfigurableJointMotion = ConfigurableJointMotion.Limited;
                    ConfigurableJointMotion lHandYConfigurableJointMotion = new ConfigurableJointMotion();
                    lHandYConfigurableJointMotion = ConfigurableJointMotion.Limited;
                    ConfigurableJointMotion lHandZConfigurableJointMotion = new ConfigurableJointMotion();
                    lHandZConfigurableJointMotion = ConfigurableJointMotion.Limited;

                    lArmJoint.xMotion = lHandXConfigurableJointMotion;
                    lArmJoint.yMotion = lHandYConfigurableJointMotion;
                    lArmJoint.zMotion = lHandZConfigurableJointMotion;

                    float distanceFromPoint = Vector3.Distance(l_Helper.transform.position, lSphere.transform.position);

                    SoftJointLimit lArmSoftJointLimit = new SoftJointLimit();
                    lArmSoftJointLimit.limit = arms.maxArmLength;
                    lArmSoftJointLimit.bounciness = 0f;

                    lArmJoint.linearLimit = lArmSoftJointLimit;

                    return;
                }

                lArmJoint = player.gameObject.AddComponent<ConfigurableJoint>();
                lArmJoint.autoConfigureConnectedAnchor = false;
                lArmJoint.enableCollision = false;

                lArmJoint.breakForce = Mathf.Infinity;
                lArmJoint.breakTorque = Mathf.Infinity;

                ConfigurableJointMotion swingingLHandXConfigurableJointMotion = new ConfigurableJointMotion();
                swingingLHandXConfigurableJointMotion = ConfigurableJointMotion.Limited;
                ConfigurableJointMotion swingingLHandYConfigurableJointMotion = new ConfigurableJointMotion();
                swingingLHandYConfigurableJointMotion = ConfigurableJointMotion.Limited;
                ConfigurableJointMotion swiningLHandZConfigurableJointMotion = new ConfigurableJointMotion();
                swiningLHandZConfigurableJointMotion = ConfigurableJointMotion.Limited;

                lArmJoint.xMotion = swingingLHandXConfigurableJointMotion;
                lArmJoint.yMotion = swingingLHandYConfigurableJointMotion;
                lArmJoint.zMotion = swiningLHandZConfigurableJointMotion;


                SoftJointLimit swingingLArmSoftJointLimit = new SoftJointLimit();
                swingingLArmSoftJointLimit.limit = arms.maxArmLength;
                swingingLArmSoftJointLimit.bounciness = 0f;

                lArmJoint.linearLimit = swingingLArmSoftJointLimit;
            }
        }
        if (!l)
        { 
            Destroy(rArmJoint);

            if (!rArmJoint)
            {
                if (!isSwinging)
                {
                    rArmJoint = player.gameObject.AddComponent<ConfigurableJoint>();
                    rArmJoint.autoConfigureConnectedAnchor = false;
                    rArmJoint.connectedAnchor = new Vector3(rightJointGrabbingPoint.x, rightJointGrabbingPoint.y, rightJointGrabbingPoint.z);

                    ConfigurableJointMotion rHandXConfigurableJointMotion = new ConfigurableJointMotion();
                    rHandXConfigurableJointMotion = ConfigurableJointMotion.Limited;
                    ConfigurableJointMotion rHandYConfigurableJointMotion = new ConfigurableJointMotion();
                    rHandYConfigurableJointMotion = ConfigurableJointMotion.Limited;
                    ConfigurableJointMotion rHandZConfigurableJointMotion = new ConfigurableJointMotion();
                    rHandZConfigurableJointMotion = ConfigurableJointMotion.Limited;

                    rArmJoint.xMotion = rHandXConfigurableJointMotion;
                    rArmJoint.yMotion = rHandYConfigurableJointMotion;
                    rArmJoint.zMotion = rHandZConfigurableJointMotion;

                    float distanceFromPoint = Vector3.Distance(r_Helper.transform.position, rSphere.transform.position);

                    SoftJointLimit rArmSoftJointLimit = new SoftJointLimit();
                    rArmSoftJointLimit.limit = arms.maxArmLength;
                    rArmSoftJointLimit.bounciness = 0f;

                    rArmJoint.linearLimit = rArmSoftJointLimit;

                    return;
                }

                rArmJoint = player.gameObject.AddComponent<ConfigurableJoint>();
                rArmJoint.autoConfigureConnectedAnchor = false;
                rArmJoint.enableCollision = false;

                rArmJoint.breakForce = Mathf.Infinity;
                rArmJoint.breakTorque = Mathf.Infinity;

                ConfigurableJointMotion swingingRHandXConfigurableJointMotion = new ConfigurableJointMotion();
                swingingRHandXConfigurableJointMotion = ConfigurableJointMotion.Limited;
                ConfigurableJointMotion swingingRHandYConfigurableJointMotion = new ConfigurableJointMotion();
                swingingRHandYConfigurableJointMotion = ConfigurableJointMotion.Limited;
                ConfigurableJointMotion swiningRHandZConfigurableJointMotion = new ConfigurableJointMotion();
                swiningRHandZConfigurableJointMotion = ConfigurableJointMotion.Limited;

                rArmJoint.xMotion = swingingRHandXConfigurableJointMotion;
                rArmJoint.yMotion = swingingRHandYConfigurableJointMotion;
                rArmJoint.zMotion = swiningRHandZConfigurableJointMotion;

                SoftJointLimit swingingRArmSoftJointLimit = new SoftJointLimit();
                swingingRArmSoftJointLimit.limit = arms.maxArmLength;
                swingingRArmSoftJointLimit.bounciness = 0f;

                rArmJoint.linearLimit = swingingRArmSoftJointLimit;
            }
        }
    }


    /// <summary>
    /// Check hands for hold tag and adjust possible movement on hold
    /// </summary>
    private void CheckHands()
    {
        if (lSphere.activeSelf && !rSphere.activeSelf)
        {
            foreach (var lHitCollider in arms.lHitColliders)
            {
                //If it's a moving hold, update position
                if (lHitCollider.CompareTag("moveable"))
                {
                    isSwinging = true;
                    swinging.enabled = true;

                    swinging.swingObject = lHitCollider.gameObject;

                    leftFlakeHold = true;

                    if (lArmJoint)
                    {
                        player.GetComponent<ConfigurableJoint>().connectedBody = lHitCollider.attachedRigidbody;
                        lArmJoint.connectedAnchor = lHitCollider.transform.position;
                    }

                    leftJointGrabbingPoint = leftHit.rigidbody.ClosestPointOnBounds(leftJointGrabbingPoint);
                    leftHandGrabbingPoint = new Vector3(leftHit.point.x, lHitCollider.bounds.min.y - .15f, leftHit.point.z);
                }

                if (lHitCollider.CompareTag("Flake"))
                {
                    lIKC.hold = "Flake";

                    leftFlakeHold = true;

                    playerForceWarning.Warning(0);
                }

                if (lHitCollider.CompareTag("Pinch"))
                {
                    if (playerMove.playerSpeed > 4.2f)
                    {
                        playerForceWarning.Warning(playerMove.playerSpeed * 50f);
                    }
                    else
                    {
                        playerForceWarning.Warning(0);
                    }

                    if (playerMove.playerSpeed > 8.5f)
                    {
                        Debug.Log("Gevallen met 1 hand");
                        brokeOffHold = true;
                        arms.DeleteHand(true);                        
                    }
                    lIKC.hold = "Pinch";

                    leftPinchHold = true;
                }

                if (lHitCollider.CompareTag("UnderCling"))
                {
                    if (playerMove.playerSpeed > 3f)
                    {
                        playerForceWarning.Warning(playerMove.playerSpeed * 50f);
                    }
                    else
                    {
                        playerForceWarning.Warning(0);
                    }

                    if (playerMove.playerSpeed > 6.5f)
                    {
                        Debug.Log("Gevallen met 1 hand");
                        brokeOffHold = true;
                        arms.DeleteHand(true);
                    }

                    lIKC.hold = "Undercling";

                    leftUnderclingHold = true;
                }

                if (lHitCollider.CompareTag("Jug"))
                {
                    if (playerMove.playerSpeed > 2f)
                    {
                        playerForceWarning.Warning(playerMove.playerSpeed * 50f);
                    }
                    else
                    {
                        playerForceWarning.Warning(0);
                    }

                    if (playerMove.playerSpeed > 5.5f)
                    {
                        Debug.Log("Gevallen met 1 hand");
                        brokeOffHold = true;
                        arms.DeleteHand(true);
                    }

                    lIKC.hold = "Jug";

                    leftJugHold = true;
                }

                if (lHitCollider.CompareTag("Crimp"))
                {
                    if (playerMove.playerSpeed > 1.2f)
                    {
                        playerForceWarning.Warning(playerMove.playerSpeed * 50f);
                    }
                    else
                    {
                        playerForceWarning.Warning(0);
                    }

                    if (playerMove.playerSpeed > 4.5f)
                    {
                        Debug.Log("Gevallen met 1 hand");
                        brokeOffHold = true;
                        arms.DeleteHand(true);
                    }

                    lIKC.hold = "Crimp";

                    leftCrimpHold = true;
                }

                if (lHitCollider.CompareTag("Ledge"))
                {                   
                    lIKC.hold = "Ledge";

                    leftLedgeHold = true;
                }

                if (lHitCollider.CompareTag("FinishHold"))
                {
                    lIKC.hold = "flake";
                    leftFlakeHold = true;

                    endingScript.playerGrabbedFinishHold = true;

                    /*loadNextScene.NextScene();*/

                }

                if (lHitCollider.CompareTag("FirstRouteStart"))
                {
                    lIKC.hold = "flake";
                    firstRouteStartHold = true;
                }

                if (lHitCollider.CompareTag("FirstRouteEnd"))
                {
                    lIKC.hold = "flake";
                    firstRouteEndHold = true;
                }

                /*if (lHitCollider.CompareTag("TeleportHold"))
                {
                    teleportScript.TeleportPlayer(teleportScript.TestLevelSpawnMarker.transform.position);
                }*/
            }
        }
        else if (rSphere.activeSelf && !lSphere.activeSelf)
        {
            foreach (var rHitCollider in arms.rHitColliders)
            {
                if (rHitCollider.CompareTag("moveable"))
                {
                    isSwinging = true;
                    swinging.enabled = true;

                    swinging.swingObject = rHitCollider.gameObject;

                    rightFlakeHold = true;

                    if (rArmJoint)
                    {
                        player.GetComponent<ConfigurableJoint>().connectedBody = rHitCollider.attachedRigidbody;
                        rArmJoint.connectedAnchor = rHitCollider.transform.position;
                    }

                }
                if (rHitCollider.CompareTag("Flake"))
                {

                    rIKC.hold = "Flake";

                    rightFlakeHold = true;
                    playerForceWarning.Warning(0);
                }

                if (rHitCollider.CompareTag("Pinch"))
                {
                    if (playerMove.playerSpeed > 4f)
                    {
                        playerForceWarning.Warning(playerMove.playerSpeed * 50f);
                    }
                    else
                    {
                        playerForceWarning.Warning(0);
                    }

                    if (playerMove.playerSpeed > 8.5f)
                    {
                        Debug.Log("Gevallen met 1 hand");
                        brokeOffHold = true;
                        arms.DeleteHand(false);
                    }

                    rIKC.hold = "Pinch";

                    rightPinchHold = true;
                }

                if (rHitCollider.CompareTag("UnderCling"))
                {
                    if (playerMove.playerSpeed > 3f)
                    {
                        playerForceWarning.Warning(playerMove.playerSpeed * 50f);

                    }
                    else
                    {
                        playerForceWarning.Warning(0);
                    }

                    if (playerMove.playerSpeed > 6.5f)
                    {
                        Debug.Log("Gevallen met 1 hand");
                        brokeOffHold = true;
                        arms.DeleteHand(false);
                    }

                    rIKC.hold = "Undercling";

                    rightUnderclingHold = true;
                }

                if (rHitCollider.CompareTag("Jug"))
                {
                    if (playerMove.playerSpeed > 2f)
                    {
                        playerForceWarning.Warning(playerMove.playerSpeed * 50f);
                    }
                    else
                    {
                        playerForceWarning.Warning(0);
                    }

                    if (playerMove.playerSpeed > 5.5f)
                    {
                        Debug.Log("Gevallen met 1 hand");
                        brokeOffHold = true;
                        arms.DeleteHand(false);
                    }

                    rIKC.hold = "Jug";

                    rightJugHold = true;
                }

                if (rHitCollider.CompareTag("Crimp"))
                {
                    if (playerMove.playerSpeed > 1.2f)
                    {
                        playerForceWarning.Warning(playerMove.playerSpeed * 50f);
                    }
                    else
                    {
                        playerForceWarning.Warning(0);
                    }

                    if (playerMove.playerSpeed > 4.5f)
                    {
                        Debug.Log("Gevallen met 1 hand");
                        brokeOffHold = true;
                        arms.DeleteHand(false);
                    }

                    rIKC.hold = "Crimp";

                    rightCrimpHold = true;
                }

                if (rHitCollider.CompareTag("Ledge"))
                {
                    /*grabbingLedge = true;*/

                    rIKC.hold = "Ledge";

                    rightLedgeHold = true;
                }

                if (rHitCollider.CompareTag("FinishHold"))
                {
                    rIKC.hold = "flake";
                    rightFlakeHold = true;

                    endingScript.playerGrabbedFinishHold = true;

                    /*loadNextScene.NextScene();*/
                }

                if (rHitCollider.CompareTag("FirstRouteStart"))
                {
                    lIKC.hold = "flake";
                    firstRouteStartHold = true;
                }

                if (rHitCollider.CompareTag("FirstRouteEnd"))
                {
                    lIKC.hold = "flake";
                    firstRouteEndHold = true;
                }

                /*if (rHitCollider.CompareTag("TeleportHold"))
                {
                    teleportScript.TeleportPlayer(teleportScript.TestLevelSpawnMarker.transform.position);
                }*/
            }
        }
        else if (lSphere.activeSelf && rSphere.activeSelf)
        {
            foreach (var lHitCollider in arms.lHitColliders)
            {
                if (lHitCollider.CompareTag("moveable"))
                {
                    isSwinging = true;
                    swinging.enabled = true;

                    swinging.swingObject = lHitCollider.gameObject;

                    leftFlakeHold = true;

                    if (lArmJoint)
                    {
                        player.GetComponent<ConfigurableJoint>().connectedBody = lHitCollider.attachedRigidbody;
                        lArmJoint.connectedAnchor = lHitCollider.transform.position;
                    }
                }
                if (lHitCollider.CompareTag("Flake"))
                {
                    lIKC.hold = "Flake";
                    leftFlakeHold = true;
                    playerForceWarning.Warning(0);
                }
                if (lHitCollider.CompareTag("Pinch"))
                {
                    if (playerMove.playerSpeed > 7f)
                    {
                        playerForceWarning.Warning(playerMove.playerSpeed * 50f);
                    }
                    else
                    {
                        playerForceWarning.Warning(0);
                    }

                    if (playerMove.playerSpeed > 10.5f)
                    {
                        Debug.Log("Gevallen met 2 handen");
                        brokeOffHold = true;
                        arms.DeleteHand(true);
                    }

                    lIKC.hold = "Pinch";
                    leftPinchHold = true;
                }

                if (lHitCollider.CompareTag("UnderCling"))
                {
                    if (playerMove.playerSpeed > 4f)
                    {
                        playerForceWarning.Warning(playerMove.playerSpeed * 50f);
                    }
                    else
                    {
                        playerForceWarning.Warning(0);
                    }

                    if (playerMove.playerSpeed > 8.5f)
                    {
                        Debug.Log("Gevallen met 2 handen");
                        brokeOffHold = true;
                        arms.DeleteHand(true);
                    }

                    lIKC.hold = "Undercling";
                    leftUnderclingHold = true;
                }

                if (lHitCollider.CompareTag("Jug"))
                {
                    if (playerMove.playerSpeed > 3.5f)
                    {
                        playerForceWarning.Warning(playerMove.playerSpeed * 50f);
                    }
                    else
                    {
                        playerForceWarning.Warning(0);
                    }

                    if (playerMove.playerSpeed > 7.5f)
                    {
                        Debug.Log("Gevallen met 2 handen");
                        brokeOffHold = true;
                        arms.DeleteHand(true);
                    }

                    lIKC.hold = "Jug";
                    leftJugHold = true;
                }

                if (lHitCollider.CompareTag("Crimp"))
                {
                    if (playerMove.playerSpeed > 2.2f)
                    {
                        playerForceWarning.Warning(playerMove.playerSpeed * 50f);
                    }
                    else
                    {
                        playerForceWarning.Warning(0);
                    }

                    if (playerMove.playerSpeed > 6.5f)
                    {
                        Debug.Log("Gevallen met 2 handen");
                        brokeOffHold = true;
                        arms.DeleteHand(true);
                    }

                    lIKC.hold = "Crimp";
                    leftCrimpHold = true;
                }

                if (lHitCollider.CompareTag("Ledge"))
                {
                    lIKC.hold = "Ledge";

                    leftLedgeHold = true;

                    if (rightLedgeHold)
                        grabbingLedge = true;
                    else
                        grabbingLedge = false;
                }

                if (lHitCollider.CompareTag("FinishHold"))
                {
                    lIKC.hold = "flake";
                    leftFlakeHold = true;

                    endingScript.playerGrabbedFinishHold = true;

                    /*loadNextScene.NextScene();*/
                }

                if (lHitCollider.CompareTag("TutorialTeleportHold"))
                {
                    teleportScript.TeleportPlayer(teleportScript.mindfulStageSpawnMarker.transform.position);

                    grabbingLedge = true;

                    leftLedgeHold = true;
                }

                if (lHitCollider.CompareTag("TeleportHold"))
                {
                    teleportScript.TeleportPlayer(teleportScript.stadiumStageSpawnMarker.transform.position);

                    grabbingLedge = true;

                    leftLedgeHold = true;

                    Invoke(nameof(RedirectToCHand), .05f);
                }

                if (lHitCollider.CompareTag("FirstRouteStart"))
                {
                    lIKC.hold = "flake";
                    firstRouteStartHold = true;
                }

                if (lHitCollider.CompareTag("FirstRouteEnd"))
                {
                    lIKC.hold = "flake";
                    firstRouteEndHold = true;
                }
            }

            foreach (var rHitCollider in arms.rHitColliders)
            {
                if (rHitCollider.CompareTag("moveable"))
                {
                    isSwinging = true;
                    swinging.enabled = true;

                    swinging.swingObject = rHitCollider.gameObject;

                    rightFlakeHold = true;

                    if (rArmJoint)
                    {
                        player.GetComponent<ConfigurableJoint>().connectedBody = rHitCollider.attachedRigidbody;
                        rArmJoint.connectedAnchor = rHitCollider.transform.position;
                    }
                }

                if (rHitCollider.CompareTag("Flake"))
                {
                    rIKC.hold = "Flake";
                    rightFlakeHold = true;

                    playerForceWarning.Warning(0);

                }
                if (rHitCollider.CompareTag("Pinch"))
                {
                    if (playerMove.playerSpeed > 10.5f)
                    {
                        brokeOffHold = true;
                        arms.DeleteHand(false);
                    }

                    rIKC.hold = "Pinch";
                    rightPinchHold = true;
                    
                }

                if (rHitCollider.CompareTag("UnderCling"))
                {
                    if (playerMove.playerSpeed > 8.5f)
                    {
                        brokeOffHold = true;
                        arms.DeleteHand(false);
                    }

                    rIKC.hold = "Undercling";
                    rightUnderclingHold = true;
                    
                }

                if (rHitCollider.CompareTag("Jug"))
                {
                    if (playerMove.playerSpeed > 7.5f)
                    {
                        brokeOffHold = true;
                        arms.DeleteHand(false);
                    }

                    rIKC.hold = "Jug";
                    rightJugHold = true;
                }

                if (rHitCollider.CompareTag("Crimp"))
                {
                    if (playerMove.playerSpeed > 6.5f)
                    {
                        brokeOffHold = true;
                        arms.DeleteHand(false);
                    }

                    rIKC.hold = "Crimp";
                    rightCrimpHold = true;
                    
                }

                if (rHitCollider.CompareTag("Ledge"))
                {
                    rIKC.hold = "Ledge";                    

                    rightLedgeHold = true;

                    if (leftLedgeHold)
                        grabbingLedge = true;
                    else
                        grabbingLedge = false;
                }

                if (rHitCollider.CompareTag("FinishHold"))
                {
                    rIKC.hold = "flake";
                    rightFlakeHold = true;

                    endingScript.playerGrabbedFinishHold = true;

                    /*loadNextScene.NextScene();*/
                }

                if (rHitCollider.CompareTag("TutorialTeleportHold"))
                {
                    teleportScript.TeleportPlayer(teleportScript.mindfulStageSpawnMarker.transform.position);

                    grabbingLedge = true;

                    rightLedgeHold = true;
                }

                if (rHitCollider.CompareTag("TeleportHold"))
                {
                    teleportScript.TeleportPlayer(teleportScript.stadiumStageSpawnMarker.transform.position);

                    grabbingLedge = true;

                    rightLedgeHold = true;
                }

                if (rHitCollider.CompareTag("FirstRouteStart"))
                {
                    lIKC.hold = "flake";
                    firstRouteStartHold = true;
                }

                if (rHitCollider.CompareTag("FirstRouteEnd"))
                {
                    lIKC.hold = "flake";
                    firstRouteEndHold = true;
                }
            }
        }
    }

    /// <summary>
    /// Function to redirect to arms.CreateHand(true/false);
    /// </summary>
    void RedirectToCHand()
    {
        arms.CreateHand(true);
        arms.CreateHand(false);

        Invoke(nameof(RedirectToDHand), .05f);
    }

    void RedirectToDHand()
    {
        arms.DeleteHand(true);
        arms.DeleteHand(false);
    }

    void UpdateHandPositionOnHold()
    {
        if (lSphere.activeSelf && arms.leftGrabbing && !isSliding)
        {           
            //Update position
            lSphere.transform.position = Vector3.MoveTowards(lSphere.transform.position, leftHandGrabbingPoint, leftHit.distance);
        }
        if (rSphere.activeSelf && arms.rightGrabbing && !isSliding)
        {
            //Update position
            rSphere.transform.position = Vector3.MoveTowards(rSphere.transform.position, rightHandGrabbingPoint, rightHit.distance);
        }
    }
}
