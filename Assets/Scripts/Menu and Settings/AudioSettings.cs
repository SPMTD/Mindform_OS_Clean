using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class AudioSettings
{
    [SerializeField]
    static Menu menu;

    public static float masterVolume = 1, effectsVolume = 1, dialogVolume = 1, bgmVolume = 1;
    

    public static void SetMasterVolume(float value)
    {
        masterVolume = value;
    }

    public static void SetEffectsVolume(float value)
    {
        effectsVolume = value;
    }

    public static void SetCoachVolume(float value)
    {
        dialogVolume = value;
    }

    public static void SetBGMVolume(float value)
    {
        bgmVolume = value;
    }

    /*   [SerializeField]
    static AudioManager audioManager;

    public static GameObject player;
    public static GameObject playerBody;

    public static AudioSource footsteps;
    public static AudioSource coach;
    public static AudioSource tutorial;
    public static AudioSource Mindful1;
    public static AudioSource Mindful2;
    public static AudioSource Mindful3;
    public static AudioSource Mindful4;
    public static AudioSource value;
    public static AudioSource final1;
    public static AudioSource final2;*/
}
