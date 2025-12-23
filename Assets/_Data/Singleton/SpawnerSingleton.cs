using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnerSingleton<T> : Spawner where T: MonoBehaviour
{
    public static T Instance { get; private set; }

    protected override void Awake()
    {
        if (Instance == null)
        {
            Instance = this as T;
        }
    }
}
