using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : Spawner
{
    protected static EnemySpawner instance;
    public static EnemySpawner Instance => instance;

    public string objName = "Enemy_1";
    protected override void Awake()
    {
        base.Awake();
        if (EnemySpawner.instance != null) Debug.Log("only one singleton");
        EnemySpawner.instance = this;
    }
}
