using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RotateBrain : MonoBehaviour
{
    GameObject cam;
    GameObject brain;
    GameObject loadIcon1;

    float timer;
    int nextSceneIndex;
    float xAngle;
    float yAngle;
    float zAngle;

    bool loading;

    // Start is called before the first frame update
    void Start()
    {
        cam = GameObject.Find("Main Camera");
        brain = GameObject.Find("Brain");
        loadIcon1 = GameObject.Find("Spinner_indicator");       

        nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
    }

    // Update is called once per frame
    void Update()
    {
        xAngle = brain.transform.rotation.x + Time.deltaTime * 5;
        yAngle = Time.deltaTime * 5f;
        zAngle = brain.transform.rotation.z + Time.deltaTime * 5;

        if (brain.activeSelf)
            brain.transform.Rotate(brain.transform.rotation.x, yAngle, brain.transform.rotation.z);

        loadIcon1.transform.Rotate(0, 0, -250f * Time.deltaTime);

        timer += Time.deltaTime;

        if (timer > 2f)
        {
            cam.transform.position = new Vector3(cam.transform.position.x, cam.transform.position.y, cam.transform.position.z + Time.deltaTime * 35);

            if (cam.transform.position.z >= 100 && !loading)
            {
                loading = true;
                StartCoroutine(LoadYourAsyncScene(nextSceneIndex));
            }
        }
    }

    IEnumerator LoadYourAsyncScene(int index)
    {
        Debug.Log("loading...");
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(index);

        // Do something here like enabling the play button or closing the splash/loading screen
        // yield to other processes until the scene is loaded
        // yield to other processes until the scene is loaded
        while (!asyncLoad.isDone)
        {           
            
            yield return null;
        }
    }
}
