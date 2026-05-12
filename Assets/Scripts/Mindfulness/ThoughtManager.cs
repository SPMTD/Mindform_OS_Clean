using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ThoughtManager : MonoBehaviour
{
    public Text text;
    float aantalGedachten;

    // Start is called before the first frame update
    public void Begin()
    {
        text = GetComponent<Text>();
    }

    // Update is called once per frame
    void Update()
    {
        bool gedachtenSpace = Input.GetKeyUp(KeyCode.Space);
        bool gedachtenMuis = Input.GetKeyUp(KeyCode.Mouse0);
        if (gedachtenSpace || gedachtenMuis)
        {
            aantalGedachten += 1;
            return;
        }

        text.text = "Number of Thoughts: " + aantalGedachten;
    }
}
