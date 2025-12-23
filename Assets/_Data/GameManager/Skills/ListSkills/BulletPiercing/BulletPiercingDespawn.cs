using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletPiercingDespawn : DespawnByDistance
{
    public override void DespawnObj()
    {
        SkillSpawner.Instance.Despawn(transform.parent);
    }
}
