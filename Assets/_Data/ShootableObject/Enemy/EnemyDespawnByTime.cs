using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDespawnByTime : DespawnByTime
{
    public override void DespawnObj()
    {
        EnemySpawner.Instance.Despawn(transform.parent.parent);
    }
}
