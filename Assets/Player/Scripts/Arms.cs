using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Arms : MonoBehaviour
{
    //Hands
    public GameObject lSphere;
    public GameObject rSphere;
    public GameObject lWristRoll;
    public GameObject rWristRoll;
    public RigidbodyInterpolation handInterpolation;
    public Collider[] lHitColliders;
    public Collider[] rHitColliders;
    RaycastHit leftHandHit;
    RaycastHit rightHandHit;

    public Transform lHoldRotation;
    public Rigidbody rigidbody;

    //Vectors
    private Vector3 leftHandGrabbingPoint;
    private Vector3 rightHandGrabbingPoint;
    private Vector3 leftJointGrabbingPoint;
    private Vector3 rightJointGrabbingPoint;
    private Vector3 leftHandStartingPos;
    private Vector3 rightHandStartingPos;
    private Vector3 sphereScale;    
    public Vector3 offsetLHandBody, offsetRHandBody;

    public Vector3 leftHelperStartingPos;
    public Vector3 rightHelperStartingPos;

    //Joints
    private ConfigurableJoint lHandJoint;
    private ConfigurableJoint rHandJoint;
    private ConfigurableJoint lArmJoint;
    private ConfigurableJoint rArmJoint;

    //Inputs
    public float maxArmLength = 10.6f;
    private float armMoveSpeed = 15f;
    private float sensitivity = 25f;
    private float sensMultiplier = 1f;    

    //Bools
    private bool leftHandMade = false;
    private bool rightHandmade = false;
    public bool grabbingLedge = false;
    public bool leftGrabbing = false;
    public bool rightGrabbing = false;
    public bool isSwinging = false;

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
    public bool lefttLedgeHold = false;
    [HideInInspector]
    public bool rightLedgeHold = false;

    //Assignables
    public Transform l_Helper, r_Helper, mainCamera, player, playerBody;
    public PlayerMove playerMove;
    public Climbing climbing;
    public Swinging swinging;
    public PlayerForceWarning playerForceWarning;
    public IKControl lIKC, rIKC;
    public AudioSourceManager audioManager;
    public LineRenderer lrL;
    public LineRenderer lrR;
    public CapsuleCollider lArmCapsuleCollider;
    public CapsuleCollider rArmCapsuleCollider;
    public LayerMask wall;
    public LayerMask ground;
    public LayerMask climable;

    private void Awake()
    {
        lSphere = GameObject.Find("MaleHand_L");
        rSphere = GameObject.Find("MaleHand_R");
    }

    public void Start()
    {
        //Setup swinging script
        swinging = GetComponent<Swinging>();
        swinging.enabled = false;

        l_Helper.transform.localPosition = mainCamera.transform.localPosition + leftHelperStartingPos;
        r_Helper.transform.localPosition = mainCamera.transform.localPosition  + rightHelperStartingPos;

        rigidbody = playerBody.GetComponentInParent<Rigidbody>();

        lSphere.SetActive(false);
        rSphere.SetActive(false);
    }

    private void Update()
    {      
        //Left mouse button
        if (Input.GetButtonDown("Fire1"))
        {
            climbing.leftHand = true;
            StartGrabbing(0);

        }
        else if (Input.GetButtonUp("Fire1"))
        {
            StopGrabbing(0);
        }        

        //Right mouse button
        if (Input.GetButtonDown("Fire2"))
        {
            climbing.rightHand = true;
            StartGrabbing(1);
        }
        else if (Input.GetButtonUp("Fire2"))
        {
            StopGrabbing(1);
        }        

        if (climbing.isClimbing)
        {
            if(lSphere)
            {
                
                offsetLHandBody = lSphere.transform.position - l_Helper.transform.position;
            }            
            if(rSphere)
            {
                
                offsetRHandBody = rSphere.transform.position - r_Helper.transform.position; 
            }            
        }

        if (isSwinging)
        {
            Physics.IgnoreLayerCollision(12, 9);
            Physics.IgnoreLayerCollision(14, 9);
            lSphere.GetComponent<SphereCollider>().enabled = false;
            rSphere.GetComponent<SphereCollider>().enabled = false;
            rigidbody.mass = 10;
            rigidbody.drag = 2;
        }
    }    

    private void LateUpdate()
    {
        if (lSphere || rSphere)
            DrawRope();

        //If hand is made, able to move
        if (leftHandMade)
        {
            MoveLeftHand();
        }

        if (rightHandmade)
        {
            MoveRightHand();
        }

        if (leftHandMade && rightHandmade)
        {
            HandsDontTouch();
        }

        UpdateHandRotation();
    }

    /// <summary>
    /// Call whenever we want to start grabbing to climb
    /// </summary>
    void StartGrabbing(float mouseButton)
    {      
        if (mouseButton == 0)
        {
            lrL.positionCount = 2;

            CreateHand(true);
        }
        if (mouseButton == 1)
        {
            lrR.positionCount = 2;

            CreateHand(false);
        }

    }

    public void CreateHand(bool l)
    {
        //Set scale of hands
        sphereScale = new Vector3(0.5f, 0.5f, 0.5f);

        //Set starting position of hand
        leftHandStartingPos = l_Helper.position;
        rightHandStartingPos = r_Helper.position;

        //If left hand is used
        if (l)
        {
            if (!lSphere.activeSelf)
            {
                l_Helper.position = mainCamera.transform.position;
                leftHelperStartingPos = mainCamera.transform.position;
                l_Helper.transform.rotation = mainCamera.transform.rotation;

                lSphere.SetActive(true);

                //Set object layer
                lSphere.gameObject.layer = 12;

                //Ignore player collision
                Physics.IgnoreCollision(lSphere.GetComponent<SphereCollider>(), playerMove.slidingCoat.GetComponent<CapsuleCollider>());
                Physics.IgnoreCollision(lSphere.GetComponent<SphereCollider>(), playerMove.GetComponent<CapsuleCollider>());

                //Ignore holds layer collision
                Physics.IgnoreLayerCollision(12, 9);
                Physics.IgnoreLayerCollision(12, 10);
                Physics.IgnoreLayerCollision(12, 11);

                //Set starting position
                lSphere.transform.position = new Vector3(leftHandStartingPos.x - .6f, leftHandStartingPos.y - .8f, leftHandStartingPos.z);

                leftHandMade = true;
            }
        }

        //If right hand is used
        if (!l)
        {
            if (!rSphere.activeSelf)
            {
                r_Helper.position = mainCamera.transform.position;
                rightHelperStartingPos = mainCamera.transform.position;
                r_Helper.transform.rotation = mainCamera.transform.rotation;

                rSphere.SetActive(true);

                //Set object layer
                rSphere.gameObject.layer = 12;

                //Ignore player collision
                Physics.IgnoreCollision(rSphere.GetComponent<SphereCollider>(), playerMove.GetComponent<CapsuleCollider>());
                Physics.IgnoreCollision(rSphere.GetComponent<SphereCollider>(), playerMove.slidingCoat.GetComponent<CapsuleCollider>());

                //Ignore holds layer collision
                Physics.IgnoreLayerCollision(12, 9);
                Physics.IgnoreLayerCollision(12, 10);
                Physics.IgnoreLayerCollision(12, 11);

                //Set starting position
                rSphere.transform.position = new Vector3(rightHandStartingPos.x + .6f, rightHandStartingPos.y - .8f, rightHandStartingPos.z); ;

                rightHandmade = true;
            }
        }
    }

    private Vector3 GetMouseWorldPos(bool h)
    {
        //pixel coordinates (x,y)
        Vector3 mousePoint = Input.mousePosition;
        Vector3 armMousePoint = mousePoint;

        //z coordinate of game object on screen
        mousePoint.z = Mathf.Clamp(mousePoint.z, 1f, 2f);
        mousePoint.z *= (maxArmLength - .6f);
        armMousePoint.z *= (maxArmLength);

        if (lSphere.activeSelf)
        {
            if (!leftGrabbing)
            {
                //Left Hand - wall collision check
                Collider[] lWallHitColliders = Physics.OverlapSphere(lSphere.transform.position, .2f, wall);
                foreach (var lWallHitCollider in lWallHitColliders)
                {
                    RaycastHit lWallHandHit;
                    if (Physics.Raycast(mainCamera.transform.position, mainCamera.forward, out lWallHandHit, maxArmLength - .75f, wall))
                    {                        
                        mousePoint.z = Mathf.Clamp(mousePoint.z, 0f, lWallHandHit.distance - .1f);
                    }
                }

                //Left hand ground collision check
                Collider[] lGroundHitColliders = Physics.OverlapSphere(rSphere.transform.position, .2f, ground);
                foreach (var lgroundHitCollider in lGroundHitColliders)
                {
                    /*mousePoint.z = Mathf.Clamp(mousePoint.z, 0f, rWallHitCollider.ClosestPoint);*/
                    RaycastHit lGroundHandHit;
                    if (Physics.Raycast(mainCamera.transform.position, mainCamera.forward, out lGroundHandHit, maxArmLength - .75f, ground))
                    {
                        mousePoint.z = Mathf.Clamp(mousePoint.z, 0f, lGroundHandHit.distance - .1f);
                    }
                }

                //Left hand hold collision check
                Collider[] lHoldHitColliders = Physics.OverlapSphere(rSphere.transform.position, .2f, climable);
                foreach (var lHoldHitCollider in lHoldHitColliders)
                {
                    /*mousePoint.z = Mathf.Clamp(mousePoint.z, 0f, rWallHitCollider.ClosestPoint);*/
                    RaycastHit lHoldHandHit;
                    if (Physics.Raycast(mainCamera.transform.position, mainCamera.forward, out lHoldHandHit, maxArmLength - .75f, climable))
                    {
                        mousePoint.z = Mathf.Clamp(mousePoint.z, 0f, lHoldHandHit.distance - .1f);
                    }
                }
            }
        }

        if (rSphere.activeSelf)
        {
            if (!rightGrabbing)
            {
                //Right Hand - wall collision check
                Collider[] rWallHitColliders = Physics.OverlapSphere(rSphere.transform.position, .2f, wall);
                foreach (var rWallHitCollider in rWallHitColliders)
                {
                    /*mousePoint.z = Mathf.Clamp(mousePoint.z, 0f, rWallHitCollider.ClosestPoint);*/
                    RaycastHit rWallHandHit;
                    if (Physics.Raycast(mainCamera.transform.position, mainCamera.forward, out rWallHandHit, maxArmLength - .75f, wall))
                    {
                        mousePoint.z = Mathf.Clamp(mousePoint.z, 0f, rWallHandHit.distance - .1f);
                    }
                }

                //Right hand ground collision check
                Collider[] rGroundHitColliders = Physics.OverlapSphere(rSphere.transform.position, .2f, ground);
                foreach (var rgroundHitCollider in rGroundHitColliders)
                {
                    /*mousePoint.z = Mathf.Clamp(mousePoint.z, 0f, rWallHitCollider.ClosestPoint);*/
                    RaycastHit rGroundHandHit;
                    if (Physics.Raycast(mainCamera.transform.position, mainCamera.forward, out rGroundHandHit, maxArmLength - .75f, ground))
                    {
                        mousePoint.z = Mathf.Clamp(mousePoint.z, 0f, rGroundHandHit.distance - .1f);
                    }
                }

                //Right hand hold collision check
                Collider[] rHoldHitColliders = Physics.OverlapSphere(rSphere.transform.position, .2f, climable);
                foreach (var rHoldHitCollider in rHoldHitColliders)
                {
                    /*mousePoint.z = Mathf.Clamp(mousePoint.z, 0f, rWallHitCollider.ClosestPoint);*/
                    RaycastHit rHoldHandHit;
                    if (Physics.Raycast(mainCamera.transform.position, mainCamera.forward, out rHoldHandHit, maxArmLength - .75f, climable))
                    {
                        mousePoint.z = Mathf.Clamp(mousePoint.z, 0f, rHoldHandHit.distance - .1f);
                    }
                }
            }
        }

        if (h)
        {
            return Camera.main.ScreenToWorldPoint(mousePoint);
        }
        else
        {
            return Camera.main.ScreenToWorldPoint(armMousePoint);
        }        
    }

    /*void MoveHands(bool l)
    {
        //Inputs
        float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;

        float lGoalX = mouseX * 0.05f;
        float rGoalX = mouseX * 0.05f;
        float goalY = mouseY * 0.05f;
        float goalZ = 0f;

        //Restrict goals
        lGoalX = Mathf.Clamp(lGoalX, 0f, maxArmLength);
        rGoalX = Mathf.Clamp(rGoalX, 0f, maxArmLength);
        goalY = Mathf.Clamp(goalY, 0f, maxArmLength);
        goalZ = Mathf.Clamp(goalZ, 0f, maxArmLength);

        //Create goal vectors
        Vector3 lGoalPosition = new Vector3(lGoalX, goalY - .2f, goalZ);
        Vector3 rGoalPosition = new Vector3(rGoalX, goalY - .2f, goalZ);
        Quaternion lGoalRotation = mainCamera.transform.rotation;
        lGoalRotation.y = lGoalRotation.y - 0.2f;

        //Create raycast vectors
        Vector3 lLowRaycastPos = new Vector3(lSphere.transform.localPosition.x, lSphere.transform.localPosition.y - .4f, lSphere.transform.localPosition.z + .5f);
        Vector3 lMidRaycastPos = new Vector3(lSphere.transform.localPosition.x, lSphere.transform.localPosition.y, lSphere.transform.localPosition.z + .5f);
        Vector3 lHightRaycastPos = new Vector3(lSphere.transform.localPosition.x, lSphere.transform.localPosition.y + .25f, lSphere.transform.localPosition.z + .5f);

        Vector3 rLowRaycastPos = new Vector3(rSphere.transform.localPosition.x, rSphere.transform.localPosition.y - .4f, rSphere.transform.localPosition.z + .5f);
        Vector3 rMidRaycastPos = new Vector3(rSphere.transform.localPosition.x, rSphere.transform.localPosition.y, rSphere.transform.localPosition.z + .5f);
        Vector3 rHighRaycastPos = new Vector3(rSphere.transform.localPosition.x, rSphere.transform.localPosition.y + .25f, rSphere.transform.localPosition.z + .5f);

        Collider leftCollider;
        Collider rightCollider;

        if (l)
        {            
            lHitColliders = Physics.OverlapSphere(lMidRaycastPos, 1f, climbing.whatIsGrabbable);
            foreach (var lHitCollider in lHitColliders) { }
            if (Physics.Raycast(lHightRaycastPos, -lSphere.transform.forward, out leftHandHit, 1f, climbing.whatIsGrabbable) && !leftGrabbing)
            {
                leftCollider = leftHandHit.collider;

                Debug.DrawRay(lHightRaycastPos, -lSphere.transform.forward, Color.red, 20);
    
                climbing.StartClimbingLeft(leftHandHit, leftCollider, "high");

                Debug.Log("left High");
            }                
            if (Physics.Raycast(lMidRaycastPos, -lSphere.transform.forward, out leftHandHit, 1f, climbing.whatIsGrabbable) && !leftGrabbing)
            {
                leftCollider = leftHandHit.collider;

                Debug.DrawRay(lMidRaycastPos, -lSphere.transform.forward, Color.white, 20);

                climbing.StartClimbingLeft(leftHandHit, leftCollider, "mid");

                Debug.Log("left mid");
            }
            if (Physics.Raycast(lLowRaycastPos, -lSphere.transform.forward, out leftHandHit, 1f, climbing.whatIsGrabbable) && !leftGrabbing)
            {
                leftCollider = leftHandHit.collider;

                Debug.DrawRay(lLowRaycastPos, -lSphere.transform.forward, Color.blue, 20);

                climbing.StartClimbingLeft(leftHandHit, leftCollider, "low");

                Debug.Log("left low");
            }

            if (!leftGrabbing)
            {
                //Set hold bools to false
                climbing.leftFlakeHold = false;
                climbing.leftPinchHold = false;
                climbing.leftUnderclingHold = false;
                climbing.leftJugHold = false;
                climbing.leftCrimpHold = false;
                climbing.leftLedgeHold = false;

                //Update hand rotation
                lSphere.transform.rotation = Quaternion.Euler(0, mainCamera.transform.eulerAngles.y - 180f, 0);

                //Move hand from helper (Shoulder) to goal position
                lSphere.transform.position = Vector3.Lerp(lSphere.transform.position, lGoalPosition + GetMouseWorldPos(true), armMoveSpeed * Time.deltaTime);
            }            
        }

        if (!l)
        {
            rHitColliders = Physics.OverlapSphere(rSphere.transform.position, 1f, climbing.whatIsGrabbable);
            foreach (var rHitCollider in rHitColliders) {}
            if (Physics.Raycast(rHighRaycastPos, -rSphere.transform.forward, out rightHandHit, 1f, climbing.whatIsGrabbable) && !rightGrabbing)
            {
                rightCollider = rightHandHit.collider;

                Debug.DrawRay(rHighRaycastPos, -rSphere.transform.forward, Color.red, 20);

                climbing.StartClimbingRight(rightHandHit, rightCollider);

                Debug.Log("right High");
            }
            if (Physics.Raycast(rMidRaycastPos, -rSphere.transform.forward, out rightHandHit, 1f, climbing.whatIsGrabbable) && !rightGrabbing)
            {
                rightCollider = rightHandHit.collider;

                Debug.DrawRay(rMidRaycastPos, -rSphere.transform.forward, Color.white, 20);

                climbing.StartClimbingRight(rightHandHit, rightCollider);

                Debug.Log("right mid");
            }                
            if (Physics.Raycast(rLowRaycastPos, -rSphere.transform.forward, out rightHandHit, 1f, climbing.whatIsGrabbable) && !rightGrabbing)
            {
                rightCollider = rightHandHit.collider;

                Debug.DrawRay(rLowRaycastPos, -rSphere.transform.forward, Color.blue, 20);

                climbing.StartClimbingRight(rightHandHit, rightCollider);

                Debug.Log("right low");
            }

            if (!rightGrabbing)
            {
                //Set hold bools to false
                climbing.rightFlakeHold = false;
                climbing.rightPinchHold = false;
                climbing.rightUnderclingHold = false;
                climbing.rightJugHold = false;
                climbing.rightCrimpHold = false;
                climbing.rightLedgeHold = false;

                //Update hand rotation
                rSphere.transform.rotation = Quaternion.Euler(0, mainCamera.transform.eulerAngles.y - 180f, 0);

                //Move hand from helper (Shoulder) to goal position
                rSphere.transform.position = Vector3.Lerp(rSphere.transform.position, (rGoalPosition + GetMouseWorldPos(true)), armMoveSpeed * Time.deltaTime);
            }
        }
    }*/
    
    void MoveLeftHand()
    {
        //Inputs
        float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;

        float lGoalX = mouseX * 0.05f;
        float goalY = mouseY * 0.05f;
        float goalZ = 0;

        //Restrict goals
        lGoalX = Mathf.Clamp(lGoalX, 0f, maxArmLength - .5f);
        goalY = Mathf.Clamp(goalY, 0f, maxArmLength);
        goalZ = Mathf.Clamp(goalZ, 0f, maxArmLength);

        //Create goal vectors
        Vector3 lGoalPosition = new Vector3(lGoalX, goalY - .2f, goalZ);
        Quaternion lGoalRotation = mainCamera.transform.rotation;
        lGoalRotation.y = lGoalRotation.y - 0.2f;

        //Create raycast vectors
        Vector3 lLowRaycastPos = new Vector3(lSphere.transform.localPosition.x, lSphere.transform.localPosition.y - .4f, lSphere.transform.localPosition.z );
        Vector3 lMidRaycastPos = new Vector3(lSphere.transform.localPosition.x, lSphere.transform.localPosition.y, lSphere.transform.localPosition.z );
        Vector3 lHightRaycastPos = new Vector3(lSphere.transform.localPosition.x, lSphere.transform.localPosition.y + .25f, lSphere.transform.localPosition.z );
        Vector3 lLeftRaycastPos = new Vector3(lSphere.transform.localPosition.x + 1f, lSphere.transform.localPosition.y, lSphere.transform.localPosition.z );
        Vector3 lRightRaycastPos = new Vector3(lSphere.transform.localPosition.x - 1f, lSphere.transform.localPosition.y, lSphere.transform.localPosition.z );
        Vector3 lCamRaycastPos = new Vector3(lSphere.transform.localPosition.x, lSphere.transform.localPosition.y, lSphere.transform.localPosition.z);
        Vector3 lBackUpRaycastPos = new Vector3(lSphere.transform.localPosition.x, lSphere.transform.localPosition.y, lSphere.transform.localPosition.z + 1f);

        Collider leftCollider;

        //Breaks if I don't leave it in.
        lHitColliders = Physics.OverlapSphere(lMidRaycastPos, 1f, climbing.whatIsGrabbable);
        foreach (var lHitCollider in lHitColliders) { }

        //Raycasts to check for holds
        if (Physics.Raycast(lHightRaycastPos, -lSphere.transform.forward, out leftHandHit, .5f, climbing.whatIsGrabbable) && !leftGrabbing)
        {
            leftCollider = leftHandHit.collider;

            Debug.DrawRay(lHightRaycastPos, -lSphere.transform.forward, Color.red, 200);

            climbing.StartClimbingLeft(leftHandHit, leftCollider, "high");

            Debug.Log("left High");
        }
        
        else if (Physics.Raycast(lMidRaycastPos, -lSphere.transform.forward, out leftHandHit, .5f, climbing.whatIsGrabbable) && !leftGrabbing)
        {
            leftCollider = leftHandHit.collider;

            Debug.DrawRay(lMidRaycastPos, -lSphere.transform.forward, Color.white, 200);

            climbing.StartClimbingLeft(leftHandHit, leftCollider, "mid");

            Debug.Log("left mid");
        }

        else if (Physics.Raycast(lLowRaycastPos, -lSphere.transform.forward, out leftHandHit, .5f, climbing.whatIsGrabbable) && !leftGrabbing)
        {
            leftCollider = leftHandHit.collider;

            Debug.DrawRay(lLowRaycastPos, -lSphere.transform.forward, Color.blue, 200);

            climbing.StartClimbingLeft(leftHandHit, leftCollider, "low");

            Debug.Log("left low");
        }

        else if (Physics.Raycast(lLeftRaycastPos, -lSphere.transform.right, out leftHandHit, 1.25f, climbing.whatIsGrabbable) && !leftGrabbing)
        {
            leftCollider = leftHandHit.collider;

            Debug.DrawRay(lLeftRaycastPos, -lSphere.transform.right, Color.yellow, 200);

            climbing.StartClimbingLeft(leftHandHit, leftCollider, "left");

            Debug.Log("left left");
        }

        else if (Physics.Raycast(lRightRaycastPos, lSphere.transform.right, out leftHandHit, 1.25f, climbing.whatIsGrabbable) && !leftGrabbing)
        {
            leftCollider = leftHandHit.collider;

            Debug.DrawRay(lRightRaycastPos, lSphere.transform.right, Color.green, 200);

            climbing.StartClimbingLeft(leftHandHit, leftCollider, "right");

            Debug.Log("left right");
        }

        else if (Physics.Raycast(lCamRaycastPos, mainCamera.forward, out leftHandHit, .5f, climbing.whatIsGrabbable) && !leftGrabbing)
        {
            leftCollider = leftHandHit.collider;

            Debug.DrawRay(lCamRaycastPos, mainCamera.forward, Color.black, 200);

            climbing.StartClimbingLeft(leftHandHit, leftCollider, "cam");

            Debug.Log("left cam");
        }

        else if (Physics.Raycast(lBackUpRaycastPos, -lSphere.transform.forward, out leftHandHit, 1.25f, climbing.whatIsGrabbable) && !leftGrabbing)
        {
            leftCollider = leftHandHit.collider;

            Debug.DrawRay(lBackUpRaycastPos, -lSphere.transform.forward, Color.yellow, 200);

            climbing.StartClimbingLeft(leftHandHit, leftCollider, "backup");

            Debug.Log("left back-up");
        }

        if (!leftGrabbing)
        {
            //Set hold bools to false
            climbing.leftFlakeHold = false;
            climbing.leftPinchHold = false;
            climbing.leftUnderclingHold = false;
            climbing.leftJugHold = false;
            climbing.leftCrimpHold = false;
            climbing.leftLedgeHold = false;

            //Update hand rotation
            lSphere.transform.rotation = Quaternion.Euler(0, mainCamera.transform.eulerAngles.y - 180f, 0);

            //Move hand from helper (Shoulder) to goal position
            lSphere.transform.position = Vector3.Lerp(lSphere.transform.position, lGoalPosition + GetMouseWorldPos(true), armMoveSpeed * Time.deltaTime);
        }
    }

    void MoveRightHand()
    {
        //Inputs
        float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;


        float rGoalX = mouseX * 0.05f;
        float goalY = mouseY * 0.05f;
        float goalZ = 0f;

        //Restrict goals
        rGoalX = Mathf.Clamp(rGoalX, 0f, maxArmLength);
        goalY = Mathf.Clamp(goalY, 0f, maxArmLength);
        goalZ = Mathf.Clamp(goalZ, 0f, maxArmLength);

        //Create goal vectors
        Vector3 rGoalPosition = new Vector3(rGoalX, goalY - .2f, goalZ);
        Quaternion lGoalRotation = mainCamera.transform.rotation;
        lGoalRotation.y = lGoalRotation.y - 0.2f;

        //Create raycast vectors
        Vector3 rLowRaycastPos = new Vector3(rSphere.transform.localPosition.x, rSphere.transform.localPosition.y - .4f, rSphere.transform.localPosition.z);
        Vector3 rMidRaycastPos = new Vector3(rSphere.transform.localPosition.x, rSphere.transform.localPosition.y, rSphere.transform.localPosition.z);
        Vector3 rHighRaycastPos = new Vector3(rSphere.transform.localPosition.x, rSphere.transform.localPosition.y + .25f, rSphere.transform.localPosition.z);
        Vector3 rLeftRaycastPos = new Vector3(rSphere.transform.localPosition.x + 1f, rSphere.transform.localPosition.y, rSphere.transform.localPosition.z);
        Vector3 rRightRaycastPos = new Vector3(rSphere.transform.localPosition.x - 1f, rSphere.transform.localPosition.y, rSphere.transform.localPosition.z);
        Vector3 rCamRaycastPos = new Vector3(rSphere.transform.localPosition.x, rSphere.transform.localPosition.y, rSphere.transform.localPosition.z);
        Vector3 rBackUpRaycastPos = new Vector3(rSphere.transform.localPosition.x, rSphere.transform.localPosition.y, rSphere.transform.localPosition.z + 1f);

        Collider rightCollider;

        //Have to keep it in to stop crashing
        rHitColliders = Physics.OverlapSphere(rSphere.transform.position, 1f, climbing.whatIsGrabbable);
        foreach (var rHitCollider in rHitColliders) { }

        //Raycasts to detect holds
        if (Physics.Raycast(rHighRaycastPos, -rSphere.transform.forward, out rightHandHit, .5f, climbing.whatIsGrabbable) && !rightGrabbing)
        {
            rightCollider = rightHandHit.collider;

            Debug.DrawRay(rHighRaycastPos, -rSphere.transform.forward, Color.red, 200);

            climbing.StartClimbingRight(rightHandHit, rightCollider);

            Debug.Log("right High");
        }

        else if (Physics.Raycast(rMidRaycastPos, -rSphere.transform.forward, out rightHandHit, .5f, climbing.whatIsGrabbable) && !rightGrabbing)
        {
            rightCollider = rightHandHit.collider;

            Debug.DrawRay(rMidRaycastPos, -rSphere.transform.forward, Color.white, 200);

            climbing.StartClimbingRight(rightHandHit, rightCollider);

            Debug.Log("right mid");
        }

        else if (Physics.Raycast(rLowRaycastPos, -rSphere.transform.forward, out rightHandHit, .5f, climbing.whatIsGrabbable) && !rightGrabbing)
        {
            rightCollider = rightHandHit.collider;

            Debug.DrawRay(rLowRaycastPos, -rSphere.transform.forward, Color.blue, 200);

            climbing.StartClimbingRight(rightHandHit, rightCollider);

            Debug.Log("right low");
        }

        else if (Physics.Raycast(rLeftRaycastPos, -rSphere.transform.right, out rightHandHit, 1.25f, climbing.whatIsGrabbable) && !rightGrabbing)
        {
            rightCollider = rightHandHit.collider;

            Debug.DrawRay(rLeftRaycastPos, -rSphere.transform.right, Color.yellow, 200);

            climbing.StartClimbingRight(rightHandHit, rightCollider);

            Debug.Log("right left");
        }
        
        else if (Physics.Raycast(rRightRaycastPos, rSphere.transform.right, out rightHandHit, 1.25f, climbing.whatIsGrabbable) && !rightGrabbing)
        {
            rightCollider = rightHandHit.collider;

            Debug.DrawRay(rRightRaycastPos, rSphere.transform.right, Color.green, 200);

            climbing.StartClimbingRight(rightHandHit, rightCollider);

            Debug.Log("right right");
        }

        else if (Physics.Raycast(rCamRaycastPos, mainCamera.forward, out rightHandHit, .5f, climbing.whatIsGrabbable) && !rightGrabbing)
        {
            rightCollider = rightHandHit.collider;

            Debug.DrawRay(rCamRaycastPos, mainCamera.forward, Color.white, 200);

            climbing.StartClimbingRight(rightHandHit, rightCollider);

            Debug.Log("right cam");
        }

        else if (Physics.Raycast(rBackUpRaycastPos, -rSphere.transform.forward, out rightHandHit, 1.25f, climbing.whatIsGrabbable) && !rightGrabbing)
        {
            rightCollider = rightHandHit.collider;

            Debug.DrawRay(rBackUpRaycastPos, -rSphere.transform.forward, Color.yellow, 200);

            climbing.StartClimbingRight(rightHandHit, rightCollider);

            Debug.Log("right backup");
        }

        if (!rightGrabbing)
        {
            //Set hold bools to false
            climbing.rightFlakeHold = false;
            climbing.rightPinchHold = false;
            climbing.rightUnderclingHold = false;
            climbing.rightJugHold = false;
            climbing.rightCrimpHold = false;
            climbing.rightLedgeHold = false;

            //Update hand rotation
            rSphere.transform.rotation = Quaternion.Euler(0, mainCamera.transform.eulerAngles.y - 180f, 0);

            //Move hand from helper (Shoulder) to goal position
            rSphere.transform.position = Vector3.Lerp(rSphere.transform.position, (rGoalPosition + GetMouseWorldPos(true)), armMoveSpeed * Time.deltaTime);
        }
    }


    private Vector3 currentLeftHandGrabbingPosition;
    private Vector3 currentRightHandGrabbingPosition;

    void DrawRope()
    {
        //If not grappling, don't draw rope
        if (!leftGrabbing && !rightGrabbing)
        {
            climbing.isClimbing = false;
            isSwinging = false;
            climbing.grabbingLedge = false;
            playerForceWarning.Warning(0f);
            return;
        }

        if (lArmJoint)
        {
            currentLeftHandGrabbingPosition = Vector3.Lerp(currentLeftHandGrabbingPosition, leftJointGrabbingPoint, Time.deltaTime * 8f);
        }
        if (rArmJoint)
        {
            currentRightHandGrabbingPosition = Vector3.Lerp(currentRightHandGrabbingPosition, rightJointGrabbingPoint, Time.deltaTime * 8f);
        }
    }

    /// <summary>
    /// Call whenever we want to stop grabbing to climb
    /// </summary>
    void StopGrabbing(float mouseButton)
    {
        if (mouseButton == 0)
        {
            lrL.positionCount = 0;
            climbing.leftHand = false;
            
            DeleteHand(true);
        }
        else if (mouseButton == 1)
        {
            lrR.positionCount = 0;
            climbing.rightHand = false;

            DeleteHand(false);
        }
    }

    public void DeleteHand(bool l)
    {
        if (l)
        {
            //No longer moveable
            leftHandMade = false;
            leftGrabbing = false;

            //Destroy joint
            Destroy(climbing.lArmJoint);
            
            //Destroy hand    
            lSphere.SetActive(false);

            //Set hold bools to false
            climbing.leftFlakeHold = false;
            climbing.leftPinchHold = false;
            climbing.leftUnderclingHold = false;
            climbing.leftJugHold = false;
            climbing.leftCrimpHold = false;
            climbing.brokeOffHold = false;
            climbing.leftLedgeHold = false;
        }

        if (!l)
        {
            //No longer moveable
            rightHandmade = false;
            rightGrabbing = false;            

            //Destroy joint
            Destroy(climbing.rArmJoint);

            //Destroy hand
            rSphere.SetActive(false);

            //Set hold bools to false
            climbing.rightFlakeHold = false;
            climbing.rightPinchHold = false;
            climbing.rightUnderclingHold = false;
            climbing.rightJugHold = false;
            climbing.rightCrimpHold = false;
            climbing.brokeOffHold = false;
            climbing.rightLedgeHold = false;
        }
    }

    

    private void UpdateHandRotation()
    {
        if (!leftGrabbing && lSphere)
        {
            lSphere.transform.rotation = Quaternion.Euler(0, mainCamera.transform.eulerAngles.y - 180f, lSphere.transform.rotation.z);
        }

        if (!rightGrabbing && rSphere)
        {
            rSphere.transform.rotation = Quaternion.Euler(0, mainCamera.transform.eulerAngles.y - 180f, rSphere.transform.rotation.z);
        }

    }

    /// <summary>
    /// Function to check collision between the hands.
    /// TODO:
    /// To Develop further when custom hands have been added
    /// Add boxcolliders to custom hands
    /// Check for collisions
    /// </summary>
    LayerMask l_LayerMask = 12;
    LayerMask r_LayerMask = 14;
    private void HandsDontTouch()
    {
        //// Use the OverlapBox to detect if there are any other colliders within this box area.
        ////Use the GameObject's centre, half the size (as a radius) and rotation. This creates an invisible box around your GameObject.
        Collider[] lSphereColliders = Physics.OverlapSphere(lSphere.GetComponent<SphereCollider>().transform.position, 1, l_LayerMask);
        ////Check when there is a new collider coming into contact with the box
        foreach (Collider lSphereCollider in lSphereColliders)
        {
            Debug.Log(lSphereCollider.gameObject.name);

            if (lSphereCollider.gameObject.name == "MaleHand_R")
            {

            }
        }

        //// Use the OverlapBox to detect if there are any other colliders within this box area.
        ////Use the GameObject's centre, half the size (as a radius) and rotation. This creates an invisible box around your GameObject.
        Collider[] rSphereColliders = Physics.OverlapSphere(rSphere.GetComponent<SphereCollider>().transform.position, 1, r_LayerMask);
        ////Check when there is a new collider coming into contact with the box
        foreach (Collider rSphereCollider in rSphereColliders)
        {
            Debug.Log(rSphereCollider.gameObject.name);

            if (rSphereCollider.gameObject.name == "MaleHand_L")
            {
                Debug.Log(rSphereCollider.gameObject.name);
            }

        }
    }

    //Draw the Box Overlap as a gizmo to show where it currently is testing. Click the Gizmos button to see this
    //void OnDrawGizmos()
    //{
    //    Gizmos.color = Color.red;
    //    if (lSphere)
    //        //Draw a cube where the OverlapBox is (positioned where your GameObject is as well as a size)
    //        Gizmos.DrawWireCube(lSphere.transform.position, lSphere.transform.localScale / 6);
    //    if (rSphere)
    //        //Draw a cube where the OverlapBox is (positioned where your GameObject is as well as a size)
    //        Gizmos.DrawWireCube(rSphere.transform.position, rSphere.transform.localScale / 6);
    //}
}
