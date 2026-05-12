using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HeightController : MonoBehaviour
{
    //Canvas
    public Canvas canvas;
    public Text heightText;
    public TMP_Text freeHeightText;
    public TMP_Text blueHeightText;
    public TMP_Text redHeightText;
    public TMP_Text yellowHeightText;

    //Variables
    public float height = 0;
    public float heighestHeight = 0;
    public float freeHeight;
    public float blueHeight;
    public float redHeight;
    public float yellowHeight;

    [HideInInspector]
    public float lowestHeight = 1000f;
    private float fallenHeight = 0;

    private bool failed = false;
    private bool newHeighestHeight = false;
    private bool newLowestHeight = false;

    //Assignables                
    ///Scripts
    public GameObject player;
    public PlayerMove pm;
    public Arms arms;
    public Climbing climbing;
    public GameModeManager gmm;
    public GamemodeTimer oneMinuteTimer;

    ///Follower
    /*public GameObject follower;*/

    //Full Neuronfield
    public List<GameObject> neuronField = new List<GameObject>();
    public List<List<Transform>> neuronList = new List<List<Transform>>();
    public List<Material[]> materialList = new List<Material[]>();
    public List<ParticleSystem> lightning = new List<ParticleSystem>();


    //Neuronfield batches (2 singular batches per batch)
    public List<Transform> neuronBatch0 = new List<Transform>();

    //Singular neuron batch
    public GameObject singleNeuronBatch;
    public Transform smallerNeuronBatch;
    public ParticleSystem singleLighting;
    public MeshRenderer neuronMesh;
    public Material[] neuronMaterial;

    //Colors
    private Color neuronAlpha;
    private Color neuronNormal;


    private void Awake()
    {
        //TODO: Load in heighest height so far
        freeHeightText.text = UserSession.playerFreeHeight.ToString("F1") + "m";
        blueHeightText.text = UserSession.playerBlueHeight.ToString("F1") + "m";
        redHeightText.text = UserSession.playerRedHeight.ToString("F1") + "m";
        yellowHeightText.text = UserSession.playerYellowHeight.ToString("F1") + "m";
    }

    string route;
    void Update()
    {       
        //Make sure player isn't in negative values 
        if (pm.transform.position.y > 1.51f)
        {
            //Set height to player.y
            height = player.transform.position.y - 1.52f;

            UserSession.playerHeight = height;

            if (gmm.routeOneBool && !oneMinuteTimer.gamemodeActive)
            {
                route = "free";

                //If player goes over the heighest height set height to new heighest
                if (height > UserSession.playerFreeHeight)
                {
                    freeHeight = height;
                    newHeighestHeight = true;

                    UserSession.playerFreeHeight = height;
                    freeHeightText.text = UserSession.playerFreeHeight.ToString("F1") + "m";
                }
                else
                {
                    freeHeightText.text = UserSession.playerFreeHeight.ToString("F1") + "m";
                }
            }                
            if (gmm.routeOneBool && oneMinuteTimer.gamemodeActive)
            {
                route = "blue";

                //If player goes over the heighest height set height to new heighest
                if (height > UserSession.playerBlueHeight)
                {
                    blueHeight = height;
                    newHeighestHeight = true;

                    UserSession.playerBlueHeight = height;
                    blueHeightText.text = UserSession.playerBlueHeight.ToString("F1") + "m";
                }
                else
                {
                    blueHeightText.text = UserSession.playerBlueHeight.ToString("F1") + "m";
                }
            }                
            if (gmm.routeTwoBool)
            {
                route = "red";

                //If player goes over the heighest height set height to new heighest
                if (height > UserSession.playerRedHeight)
                {
                    redHeight = height;
                    newHeighestHeight = true;

                    UserSession.playerRedHeight = height;
                    redHeightText.text = UserSession.playerRedHeight.ToString("F1") + "m";
                }
                else
                {
                    redHeightText.text = UserSession.playerRedHeight.ToString("F1") + "m";
                }
            }                
            if (gmm.routeThreeBool)
            {
                route = "yellow";

                //If player goes over the heighest height set height to new heighest
                if (height > UserSession.playerYellowHeight)
                {
                    yellowHeight = height;
                    newHeighestHeight = true;

                    UserSession.playerYellowHeight = height;
                    yellowHeightText.text = UserSession.playerYellowHeight.ToString("F1") + "m";
                }
                else
                {
                    yellowHeightText.text = UserSession.playerYellowHeight.ToString("F1") + "m";
                }
            }                

            

            //If the player goes under the lowest height set the height to the new lowest height
            if (height < lowestHeight - 1.51f && !pm.grounded)
            {
                lowestHeight = height;
            }            
        }       

       //Won't function until player spawns in properly
       if (height != 0)
       {
            SetHeightText(heighestHeight);
       }

    }

    private void LateUpdate()
    {
        /*CheckProgressionForNeurons();*/
    }

    private void SetHighscores(string r)
    {

    }

    //Set the height text in canvas
    private void SetHeightText(float h)
    {   
        //One player.y unit == 1m            
        heightText.text = "Current: " + height.ToString("F1") + "m" /*+ "Highscore: " + h.ToString("F1") + " m"*/;
    }

    /// <summary>
    /// Checks the fallLength of the player and changes the size of the follower accordingly
    /// </summary>
    /// <param name="fL">fallLength</param>
    /*public void FollowerSize(float fL)
    {
        follower.transform.localScale *= fL;
    }   */

    public void CheckProgressionForNeurons()
    {
        int x = ((int)heighestHeight);

        //If the player spawns in not on height = 0.
        if (lowestHeight > 2)
        {
            for (int i = 0; i < x; i++)
            {
                lightning[i].Play();

                neuronMesh = neuronBatch0[i].GetComponent<MeshRenderer>();
                neuronMaterial = neuronMesh.materials;

                foreach (Material material in neuronMaterial)
                {
                    material.color = neuronNormal;
                }
            }
        }

        //Turn off all the particle systems associated with the neurons
        foreach (ParticleSystem ps in lightning)
        {
            lightning[x].Play();
        }

        //Set the alpha of all neuron materials to 0
        foreach (Transform smallCloud in neuronBatch0)
        {
            neuronMesh = neuronBatch0[x].GetComponent<MeshRenderer>();
            neuronMaterial = neuronMesh.materials;

            foreach (Material material in neuronMaterial)
            {
                material.color = neuronNormal;
            }            
        }

        /*for (int i = 0; i < 10; i++)
        {
            if (i == 0)
                singleNeuronBatch = GameObject.Find("SmallerClouds");
            else
                singleNeuronBatch = GameObject.Find("SmallerClouds" + i);

            for (int j = 0; j < 12; j++)
            {
                smallerNeuronBatch = singleNeuronBatch.transform.GetChild(j);
                singleLighting = smallerNeuronBatch.GetComponentInChildren<ParticleSystem>();
                neuronBatch0.Add(smallerNeuronBatch);
                lightning.Add(singleLighting);
            }

            //Add to full field list
            neuronField.Add(singleNeuronBatch);

            //Add neuronbatch to the list
            neuronList.Add(neuronBatch0);

            //Turn off all the particle systems associated with the neurons
            foreach (ParticleSystem ps in lightning)
            {
                ps.Stop();
            }

            //Set the alpha of all neruon materials to 0
            foreach (Transform smallCloud in neuronBatch0)
            {
                neuronMesh = smallCloud.GetComponent<MeshRenderer>();
                neuronMaterial = neuronMesh.materials;

                foreach (Material material in neuronMaterial)
                {
                    neuronNormal = material.color;
                    neuronAlpha = neuronNormal;
                    neuronAlpha.a = 0f;

                    material.color = neuronAlpha;
                }
            }
        }*/
    }
}
