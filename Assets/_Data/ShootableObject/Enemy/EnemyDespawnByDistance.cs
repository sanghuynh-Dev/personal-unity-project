using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDespawnByDistance : DespawnByDistance
{
    public override void DespawnObj()
    {
        EnemySpawner.Instance.Despawn(transform.parent.parent);
    }
}
