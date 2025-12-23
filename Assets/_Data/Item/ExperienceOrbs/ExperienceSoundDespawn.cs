using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExperienceSoundDespawn : DespawnByTime
{
    public override void DespawnObj()
    {
        SoundSpawner.Instance.Despawn(transform.parent);
    }
}
