using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VFXJadeStaffDespawn : DespawnByTime
{
   public override void DespawnObj()
    {
        VFXSpawner.Instance.Despawn(transform.parent);
    }
}
