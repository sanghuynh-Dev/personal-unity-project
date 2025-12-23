using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LuckyBreadDespawn : ItemDespawn
{
    public override void Despawn()
    {
        this.itemSOCtrl.ItemSpawnPos.canMove();
        GameManager.Instance.GearCtrl.LuckyBread.currentPrefab--;
        ItemSpawner.Instance.Despawn(transform.parent);
    }
}
