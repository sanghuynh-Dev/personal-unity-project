using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrailSpawner : Spawner
{
    protected static TrailSpawner instance;
    public static TrailSpawner Instance => instance;

    public string objName = "TrailObj";
    protected override void Awake()
    {
        base.Awake();
        if (TrailSpawner.instance != null) Debug.Log("only one singleton");
        TrailSpawner.instance = this;
    }
}
