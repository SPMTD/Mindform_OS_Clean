using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class TodoObjectWithRelations
{
    public int id;
    public string text;
    public GoalObjectWithoutRelations goal;
    public bool finished;
}

[System.Serializable]
public class TodoObjectWithoutRelations
{
    public int id;
    public string text;
    public string goal;
    public bool finished;
}
