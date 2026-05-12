using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.Profiling;

public class CloudData
{
    public Vector3 pos;
    public Vector3 scale;
    public Quaternion rot;

    private bool _isActive;

    //This prevents other classes from directly setting our isActive var.
    public bool isActive
    {
        get
        {
            return _isActive;
        }
    }

    public int x;
    public int y;
    public float distFromCam;

    //Returns the matrix 4x4 of our cloud
    public Matrix4x4 matrix
    {
        get
        {
            return Matrix4x4.TRS(pos, rot, scale);
        }
    }

    //Used to instanciate the clouds
    public CloudData(Vector3 pos, Vector3 scale, Quaternion rot, int x, int y, float distFromCam)
    {
        this.pos = pos;
        this.scale = scale;
        this.rot = rot;

        SetActive(true);

        this.x = x;
        this.y = y;
        this.distFromCam = distFromCam;        
    }

    //Sets our private isActive state since other classes can't set it directly
    public void SetActive(bool desState)
    {
        _isActive = desState;
    }
}

public class GenerateClouds : MonoBehaviour
{
    //Meshes
    public Mesh cloudMesh;
    public Material cloudMat;
    public Transform cloudInitPos;

    //Cloud data
    public float cloudSize = 250;
    public float maxScale = 1;

    //Noise generation
    public float timeScale = 1;
    public float texScale = 1;

    //Cloud scaling info
    public float minNoiseSize = .5f;
    public float sizeScale = .25f;

    //Culling data
    public Camera cam;
    public int maxDist;

    //Number of batches
    public int batchesToCreate;

    private Vector3 prevPos;    
    private float offsetX = 1;
    private float offsetY = 1;
    private List<(Matrix4x4[] matrices, List<CloudData> clouds)> batches = new List<(Matrix4x4[] matrices, List<CloudData> clouds)>();
    private List<(Matrix4x4[] matrices, List<CloudData> clouds)> batchesToUpdate = new List<(Matrix4x4[] matrices, List<CloudData> clouds)>();

    private void Start()
    {
        cloudInitPos = GetComponent<Transform>();

        for (int batchesX = 0; batchesX < batchesToCreate; batchesX++)
        {
            for (int batchesY = 0; batchesY < batchesToCreate; batchesY++)
            {
                BuildCloudBatch(batchesX, batchesY);
            }
        }
    }

    /// <summary>
    /// Loop through x and y values to generate a batch that's 31x31 clouds
    /// Limited due to 1024 max of Graphics.DrawMeshInstanciated
    /// </summary>
    /// <param name="xLoop"></param>
    /// <param name="yLoop"></param>
    private void BuildCloudBatch(int xLoop, int yLoop)
    {
        //Mark a batch if it's within range of our camera
        bool markBatch = false;
        //This is our current cloud batch that we're brewing
        List<CloudData> currBatch = new List<CloudData>();

        for (int x = 0; x < 31; x++)
        {
            for (int y = 0; y < 31; y++)
            {
                //Add a cloud for each loop
                AddCloud(currBatch, x + xLoop * 31, y + yLoop * 31);
            }
        }

        //Check if the batch should be marked
        markBatch = CheckForActiveBatch(currBatch);

        //Add the newest batch to the batches list
        var addTuple = (new Matrix4x4[currBatch.Count], currBatch);
        batches.Add(addTuple);

        //If the batch is marked add it to the batchesToUpdate list
        if (markBatch)
        {
            batchesToUpdate.Add(addTuple);
        }
    }

    /// <summary>
    /// Check to see if the current batch has a cloud that is within our camera's range
    /// Return true if there is a cloud within range
    /// Return false if there isn't any cloud within range
    /// </summary>
    /// <param name="batch"></param>
    /// <returns></returns>
    private bool CheckForActiveBatch(List<CloudData> batch)
    {
        foreach (var cloud in batch)
        {
            cloud.distFromCam = Vector3.Distance(cloud.pos, cam.transform.position);
            if (cloud.distFromCam < maxDist) return true;
        }

        return false;
    }
    
    /// <summary>
    /// Create clouds as CloudData object
    /// </summary>
    /// <param name="currBranch"></param>
    /// <param name="x"></param>
    /// <param name="y"></param>
    private void AddCloud(List<CloudData> currBatch, int x, int y)
    {
        //Set new clouds pos
        Vector3 position = new Vector3(transform.position.x + x * cloudSize, transform.position.y, transform.position.z + y * cloudSize);

        //Set new clouds distance to the camera
        float disToCam = Vector3.Distance(new Vector3(x, transform.position.y, y), cam.transform.position);

        //Add new CloudData cloud to currBatch
        currBatch.Add(new CloudData(position, Vector3.zero, Quaternion.identity, x, y, disToCam));
    }

    /// <summary>
    /// Generate noise
    /// Update offsets to the noise 'rolls' through the cloud objects
    /// </summary>
    private void Update()
    {
        MakeNoise();
        offsetX += Time.deltaTime * timeScale;
        offsetY += Time.deltaTime * timeScale;
    }

    /// <summary>
    /// Update noise/clouds
    /// Check if camera moved
    /// If it hasn't moved update the batches
    /// If it has moved reset the prevCamPos along with update batch list before updating batches
    /// TODO: set allowed movement range to camera so the player can move a small amount without causing a full batch list reset
    /// TODO: Change it from just cloud object pos to more sensible long term solution
    /// </summary>
    private void MakeNoise()
    {
        if (cam.transform.position != prevPos)
        {
            prevPos = cam.transform.position;
            UpdateBatchList();
        }

        UpdateBatches();
        RenderBatches();
    }

    private void UpdateBatches()
    {
        Profiler.BeginSample("UpdateBatches");
        foreach (var (matrices, clouds) in batchesToUpdate)
        {
            for (int i = 0; i < clouds.Count; i++)
            {
                CloudData cloud = clouds[i];
                //Get noise size based on clouds pos, noise tex scale, and offset amount
                float size = Mathf.PerlinNoise(cloud.x * texScale + offsetX, cloud.y * texScale + offsetY);

                //If cloud has a size that's above our visible cloud threshold, show it.
                if (size > minNoiseSize)
                {
                    //Get the current scale of the cloud
                    float localScaleX = cloud.scale.x;

                    //Activate any clouds
                    if (!cloud.isActive)
                    {
                        cloud.SetActive(true);
                        cloud.scale = Vector3.zero;
                    }

                    //If it's not max size, scale it up
                    if (localScaleX < maxScale)
                    {
                        ScaleCloud(cloud, 1);

                        //Limit max size
                        if (cloud.scale.x > maxScale)
                        {
                            cloud.scale = new Vector3(maxScale, maxScale, maxScale);
                        }
                    }
                }
                //Active and it shouldn't be, scale it down
                else if (size < minNoiseSize)
                {
                    float localScaleX = cloud.scale.x;
                    ScaleCloud(cloud, -1);

                    //When the cloud is really small, set it to zero to hide
                    if (localScaleX <= .1)
                    {
                        cloud.SetActive(false);
                        cloud.scale = Vector3.zero;
                    }
                }

                matrices[i] = cloud.matrix;
            }
        }
        Profiler.EndSample();
    }

    /// <summary>
    /// Set cloud size
    /// </summary>
    /// <param name="cloud"></param>
    /// <param name="direction"></param>
    private void ScaleCloud(CloudData cloud, int direction)
    {
        float scale = sizeScale * Time.deltaTime * direction;
        cloud.scale += new Vector3(scale, scale, scale);
    }

    /// <summary>
    /// Clears batchesToUpdate because you only want visible batches within this list
    /// </summary>
    private void UpdateBatchList()
    {
        Profiler.BeginSample("UpdateBatchList");
        //Clears the list
        batchesToUpdate.Clear();

        //loop through all the generated batches
        foreach (var tuple in batches)
        {
            //If a single cloud is within range we need to add the batch to the update list
            if (CheckForActiveBatch(tuple.clouds))
            {
                batchesToUpdate.Add(tuple);
            }
        }
        Profiler.EndSample();
    }

    /// <summary>
    /// Loops through batches to update and draw their meshes to screen
    /// </summary>
    private void RenderBatches()
    {
        Profiler.BeginSample("RenderBatches");
        foreach (var (matrices, clouds) in batchesToUpdate)
        {
            Graphics.DrawMeshInstanced(cloudMesh, 0, cloudMat, matrices, clouds.Count);
        }
        Profiler.EndSample();
    }
}
