using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    public static InputManager IM;

    public float mouseSensitivity = 50f;

    //Create keycodes
    public KeyCode jump { get; set; }
    public KeyCode forward { get; set; }
    public KeyCode backward { get; set; }
    public KeyCode left { get; set; }
    public KeyCode right { get; set; }
    public KeyCode goalSettingMenu { get; set; }
    public KeyCode escape { get; set; }
    public KeyCode placeObject { get; set; }
    public KeyCode showMap { get; set; }
    public KeyCode highlightHoldAbility { get; set; }

    //MENU KEYCODES
    public KeyCode nextSetting { get; set; }
    public KeyCode prevSetting { get; set; }
    public KeyCode noClip { get; set; }

    private void Awake()
    {
        //Singleton pattern
        if(IM == null)
        {
            DontDestroyOnLoad(gameObject);
            IM = this;
        }
        else if (IM != this)
        {
            Destroy(gameObject);
        }

        /*Assign each keycode when the game starts.
         * Loads data from PlayerPrefs so if a user quits the game,
         * their bindings are loaded next time. Default values
         * are assigned to each Keycode via the second parameter
         * of the GetString() function
         */
        jump = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("jumpKey", "Space"));
        forward = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("forwardKey", "W"));
        backward = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("backwardKey", "S"));
        left = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("leftKey", "A"));
        right = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("rightKey", "D"));
        escape = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("escapeKey", "Escape"));
        placeObject = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("placeObjectKey", "P"));
        showMap = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("showMapKey", "M"));
        highlightHoldAbility = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("highlightHoldAbilityKey", "H"));
        nextSetting = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("nextSettingKey", "E"));
        prevSetting = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("prevSettingKey", "Q"));
        noClip = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("noClipKey", "Tab"));

    }
}
