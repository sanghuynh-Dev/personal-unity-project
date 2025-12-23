using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class SkillsStat
{
    public int objNumber;
    public float speedlimit;
    public float damage;
    [TextArea]
    public string noteSkill = "";
    public float radius; 
    public float distance; 
    public float percentExp; 
}
