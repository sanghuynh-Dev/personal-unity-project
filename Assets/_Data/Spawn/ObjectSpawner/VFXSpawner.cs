using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VFXSpawner : SpawnerSingleton<VFXSpawner>
{
    public string nameVFX = "VFXJadeStaff";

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
