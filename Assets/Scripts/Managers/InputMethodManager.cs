using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputMethodManager : MonoBehaviour
{
    public enum InputType { Keyboard, Gamepad }
    public InputType lastInputType;    

    void Update()
    {
        var lastDevice = InputSystem.devices[0]; // Track devices
        foreach (var device in InputSystem.devices)
        {
            if (device.wasUpdatedThisFrame)
            {
                lastDevice = device;
                break;
            }
        }

        if (lastDevice is Keyboard)
            lastInputType = InputType.Keyboard;
        else if (lastDevice is Gamepad)
            lastInputType = InputType.Gamepad;

        /*Debug.Log("Last Input Type: " + lastInputType);*/
    }
}

