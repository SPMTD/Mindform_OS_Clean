using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundPlacementController : MonoBehaviour
{

    /// <summary>
    /// --------------------- OBSOLETE --------------------
    /// </summary>


    UIManager uIManager;
    PlayerPlaceObject playerPlaceObject;

    public LayerMask flagArea;

    [SerializeField]
    private GameObject[] placeableObjectPrefabs;

    private GameObject currentPlaceableObject;
    private GameObject player;
    private Camera playerCam;

    private float mouseWheelRotation;
    private int currentPrefabIndex = -1;

    private void Start()
    {
        uIManager = GetComponent<UIManager>();
        player = GameObject.Find("Player");
        playerPlaceObject = player.GetComponent<PlayerPlaceObject>();
        playerCam = player.GetComponentInChildren<Camera>();
    }

    private void Update()
    {
        if (currentPlaceableObject != null)
        {
            
            MoveCurrentObjectToMouse();
            RotateFromMouseWheel();
            ReleaseIfClicked();
        }
    }

    public void HandleNewObjectHotkey()
    {
        /*RaycastHit hit;
        if (Physics.Raycast(player.transform.position, playerCam.transform.forward, out hit, flagArea))
        {*/
        for (int i = 0; i < placeableObjectPrefabs.Length; i++)
        {
            if (PressedKeyOfCurrentPrefab(i))
            {
                Destroy(currentPlaceableObject);
                currentPrefabIndex = -1;
            }
            else
            {
                if (currentPlaceableObject != null)
                {
                    Destroy(currentPlaceableObject);
                }

                currentPlaceableObject = Instantiate(placeableObjectPrefabs[i]);
                /*currentPlaceableObject.transform.localScale = new Vector3(.01f, .01f, .01f);*/
                currentPrefabIndex = i;
            }
            break;
        }
        /*}*/
    }

    private bool PressedKeyOfCurrentPrefab(int i)
    {
        return currentPlaceableObject != null && currentPrefabIndex == i;
    }

    private void MoveCurrentObjectToMouse()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        RaycastHit hitInfo;
        if (Physics.Raycast(ray, out hitInfo))
        {
            currentPlaceableObject.transform.position = hitInfo.point;
            currentPlaceableObject.transform.rotation = Quaternion.FromToRotation(Vector3.up, hitInfo.normal);
        }
    }

    private void RotateFromMouseWheel()
    {
        /*Debug.Log(Input.mouseScrollDelta);*/
        mouseWheelRotation += Input.mouseScrollDelta.y;
        currentPlaceableObject.transform.Rotate(Vector3.up, mouseWheelRotation * 10f);
    }

    private void ReleaseIfClicked()
    {
        if (Input.GetMouseButtonDown(0))
        {
            uIManager.CloseUi();
            currentPlaceableObject = null;

            //Reset collider
            playerPlaceObject.SetCollider();
            uIManager.isPlayerPlaceObjectActive = false;                              
        }
    }
}
