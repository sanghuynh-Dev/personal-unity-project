using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpecialFitDespawn : SpecialEnemyDespawn
{
    [SerializeField] protected Vector3 player;
    protected override void OnEnable()
    {
        base.OnEnable();
        this.player = PlayerHolder.Instance.GetObj().position;
    }
    protected override bool CanDespawnObj()
    {
        this.distance = Vector3.Distance(transform.position, this.player);
        if (this.distance <= this.disLimit) return true;
        return false;
    }
}
