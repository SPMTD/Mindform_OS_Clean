using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class UserObject
{
    public int id;
    public int authId;
    public string displayName;
    public string password;
    public string email;
    public string role = "generic";
    public string coach;
    /*public string fk = "FK_39e1cddf38590b9158a5149781f";*/
    /*public string smoothgoal;*/
    public SmoothGoalObject smoothgoal;

}
