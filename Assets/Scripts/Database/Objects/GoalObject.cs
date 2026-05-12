using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GoalObjectWithRelations
{
    public int id;
    public string text;
    public MissionObject mission;
    public bool finished;
}

[System.Serializable]
public class GoalObjectWithoutRelations
{
    public int id;
    public string text;
    public string mission;
    public bool finished;
}
