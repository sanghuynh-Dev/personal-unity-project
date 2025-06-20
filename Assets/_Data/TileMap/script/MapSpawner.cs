using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapSpawner : Spawner
{
    protected static MapSpawner instance;
    public static MapSpawner Instance => instance;

    protected override void Awake()
    {
        base.Awake();
        if (MapSpawner.instance != null) Debug.Log("only 1 Singleton");
        MapSpawner.instance = this;
    }

}
