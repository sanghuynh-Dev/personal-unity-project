using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlashSpawner : Spawner
{
    protected static SlashSpawner instance;
    public static SlashSpawner Instance => instance;

    protected override void Awake()
    {
        base.Awake();
        if (SlashSpawner.instance != null) Debug.Log("only one singleton");
        SlashSpawner.instance = this;
    }
    
}
