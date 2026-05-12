using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    /*public InputManager inputManager;*/
    public GenerateClouds generateClouds;

    public GameObject player;
    public GameObject neuronCloud;
    public GameObject smallerCloud;
    public ParticleSystem[] fogWalls;
    public List<GameObject> smallerCloudList;
    public Renderer smallerCloudRenderer;
    public List<Renderer> smallerCloudRendererList;

    public Camera playerCam;
    public Camera mapCam;    
    
    public Vector3 mapCamPos;
    Color oldColor;
    Color newColor;

    bool mapView;
    bool movingCam;

    float cloudsMinNoiseScale;

    private void Awake()
    {
        //Save initial mapCam position
        mapCamPos = mapCam.gameObject.transform.position;
    }

    // Start is called before the first frame update
    void Start()
    {
        //Initialize inputmanager
        /*inputManager = GameObject.Find("Player").GetComponent<InputManager>();*/
        //Initialize cloud generator
        generateClouds = GameObject.Find("Clouds").GetComponent<GenerateClouds>();


        //Initialize objects and cameras
        /*player = GameObject.Find("Player");
        playerCam = player.GetComponentInChildren<Camera>();*/
        neuronCloud = GameObject.Find("SmallerClouds");



        for (int i = 0; i < 5; i++)
        {
            //Find the smaller clouds (object that has mesh renderer attached)
            //Add it to the smallerCloud list
            /*smallerCloud = GameObject.Find("smallerCloud" + i);
            smallerCloudList.Add(smallerCloud);

            //Do the same for the renderers attached
            smallerCloudRenderer = smallerCloud.GetComponent<Renderer>();
            smallerCloudRendererList.Add(smallerCloudRenderer);*/
        }

        oldColor = smallerCloudRenderer.material.GetColor("_Color");
        newColor = new Color(oldColor.r + 0.2f, oldColor.g + 0.2f, oldColor.b + 0.2f, oldColor.a);

        
        
        //Disable the mapCam
        mapCam.enabled = false;

        //Set the clouds min noise scale
        cloudsMinNoiseScale = generateClouds.minNoiseSize;
    }

    // Update is called once per frame
    void Update()
    {
        //Check wether player presses "M"
        if (Input.GetKeyDown(InputManager.IM.showMap))
        {
            ShowMap();
        }

        //Check wether the mapcam needs to be moved
        if (mapView && mapCam.transform.position != mapCamPos)
        {
            mapCam.transform.position = Vector3.Lerp(mapCam.transform.position, mapCamPos, 2 * Time.deltaTime);
        }
        else if (!mapView && mapCam.transform.position != playerCam.transform.position)
        {
            mapCam.transform.position = Vector3.Lerp(mapCam.transform.position, playerCam.transform.position, 4 * Time.deltaTime);
        }
        //Check wether the mapcam needs to be moved
        if (mapView && mapCam.transform.position != mapCamPos)
        {
            mapCam.transform.position = Vector3.Lerp(mapCam.transform.position, mapCamPos, .85f * Time.deltaTime);
        }  
    }

    public void ShowMap()
    {
        if (!mapView)
        {
            mapView = true;

            StartCoroutine(SwitchCamera());
        }
        else
        {
            mapView = false;

            StartCoroutine(SwitchCameraBack());
        }
    }

    IEnumerator SwitchCamera()
    {        
        //Set the pos of the mapCam to the playerCam
        mapCam.transform.position = player.transform.position;

        //Change main camera from playerCam to mapCam
        mapCam.gameObject.SetActive(true);
        mapCam.enabled = true;
        playerCam.enabled = false;

        //Set player object inactive
        player.SetActive(false);

        mapCam.transform.position = Vector3.Lerp(mapCam.transform.position, mapCamPos, 2 * Time.deltaTime);

        foreach (ParticleSystem fogWall in fogWalls)
        {
            fogWall.gameObject.SetActive(false);
        }

        //Up the min noise size to see the neurons better
        generateClouds.minNoiseSize = .6f;

        foreach (Renderer cloud in smallerCloudRendererList)
        {
            cloud.material.SetColor("_Color", newColor);
        }

        yield return new WaitForSeconds(0f);
    }

    IEnumerator SwitchCameraBack()
    {
        yield return new WaitForSeconds(1.5f);
        //Change main camera from playerCam to mapCam
        playerCam.enabled = true;
        mapCam.enabled = false;
        mapCam.gameObject.SetActive(false);
        //Set player object inactive
        player.SetActive(true);

        foreach (ParticleSystem fogWall in fogWalls)
        {
            fogWall.gameObject.SetActive(true);
        }

        //Reset cloud noise size
        generateClouds.minNoiseSize = cloudsMinNoiseScale;

        foreach (Renderer cloud in smallerCloudRendererList)
        {
            cloud.material.SetColor("_Color", oldColor);
        }
    }

    IEnumerator HighlightObjects()
    {
        yield return new WaitForSeconds(.1f);        
    }

    /*private Color oldColor;
   
    void OnMouseEnter() {
        Renderer r = GetComponent(typeof(Renderer)) as Renderer;
        oldColor = r.material.GetColor("_Color");
        Color newColor = new Color(oldColor.r + 0.2f, oldColor.g + 0.2f, oldColor.b + 0.2f, oldColor.a);
        r.material.SetColor("_Color", newColor);
    }
 
    void OnMouseExit() {
        Renderer r = GetComponent(typeof(Renderer)) as Renderer;
        r.material.SetColor("_Color", oldColor);
    }*/
}
