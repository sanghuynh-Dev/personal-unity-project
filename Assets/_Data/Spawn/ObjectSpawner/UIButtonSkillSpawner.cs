using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIButtonSkillSpawner : SpawnerSingleton<UIButtonSkillSpawner>
{
    public virtual Transform GetSkill(string name)
    {
        foreach (Transform prefab in this.prefabs)
        {
            if (prefab.name != name) continue;
            return prefab;
        }
        return null;
    }
}
