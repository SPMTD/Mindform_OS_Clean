using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SkipTutorial : MonoBehaviour
{
    //Skip the tutorial
    public void Skip()
    {
        SceneManager.LoadScene("TestLevel");
    }    
}
