using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GraphicsValues
{
    public static float Quality = 8;
    public static float Brightness = 70;
    public static float FieldofView = 90;
    public static int AntiAliasing = 8;

    public static void SetQuality(float value)
    {
        Quality = value;
    }

    public static void SetBrightness(float value)
    {
        Brightness = value;
    }

    public static void SetFieldOfView(float value)
    {
        FieldofView = value;
    }

    public static void SetAntiAliasing(int value)
    {
        AntiAliasing = value;
    }
}
