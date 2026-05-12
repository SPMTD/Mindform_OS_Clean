using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SmoothGoalObject
{
    public int id;
    public string text;
    public string user;
    public bool finished;
}

[System.Serializable]
public class SmoothGoalObjectWithoutRelation
{
    public int id;
    public string text;
    public bool finished;
}
