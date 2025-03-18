using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VFXSpawner : Spawner
{
    protected static VFXSpawner instance;
    public static VFXSpawner Instance => instance;

    public string nameVFX = "VFXJadeStaff";
    protected override void Awake()
    {
        base.Awake();
        if (VFXSpawner.instance != null) Debug.Log("only one singleton");
        VFXSpawner.instance = this;
    }

    public virtual string SelectNamePrefab(string namePrefab)
    {
        Transform prefab = transform.Find("Prefabs");
        string fullName = "VFX" + namePrefab;
        foreach(Transform child in prefab)
        {
            if (child.name != fullName) continue;
            return child.name;
        }
        return null;
    }
}
