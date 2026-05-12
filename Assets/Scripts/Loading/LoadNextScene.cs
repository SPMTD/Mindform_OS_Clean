using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LoadNextScene : MonoBehaviour
{
    public Button iUnderStandButton;
    public Image loadIcon;

    GameObject player;

    float rotationSpeed = 350;

    private void Awake()
    {
        player = GameObject.Find("Player").GetComponent<GameObject>();
    }

    public void ReturnToMenu()
    {
        int nextSceneIndex = 0;

        StartCoroutine(LoadYourAsyncScene(nextSceneIndex));

    }

    public void NextScene()
    {
        if (loadIcon != null)
        {
            loadIcon.gameObject.SetActive(true);
        }

        if (iUnderStandButton !=null)
        {
            iUnderStandButton.enabled = false;
        }

        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

        StartCoroutine(LoadYourAsyncScene(nextSceneIndex));
        
    }

    IEnumerator LoadYourAsyncScene(int index)
    {

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(index);

        // yield to other processes until the scene is loaded
        while (!asyncLoad.isDone)
        {
            loadIcon.transform.Rotate(0, 0, -rotationSpeed * Time.deltaTime);
            yield return null;
        }

        // Do something here like enabling the play button or closing the splash/loading screen
        /*Destroy(player);*/
    }
}
