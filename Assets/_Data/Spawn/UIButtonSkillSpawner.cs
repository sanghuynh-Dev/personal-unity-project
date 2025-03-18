using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIButtonSkillSpawner : Spawner
{
    protected static UIButtonSkillSpawner instance;
    public static UIButtonSkillSpawner Instance => instance;

    protected override void Awake()
    {
        base.Awake();
        if (UIButtonSkillSpawner.instance != null) Debug.Log("only one singleton");
        UIButtonSkillSpawner.instance = this;
    }

}
