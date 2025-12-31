using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDespawn : Despawn
{
    [SerializeField] protected EnemyCtrl enemyCtrl;
    public EnemyCtrl EnemyCtrl => enemyCtrl;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadEnemyCtrl();
    }

    protected virtual void LoadEnemyCtrl()
    {
        if (this.enemyCtrl != null) return;
        this.enemyCtrl = transform.parent.GetComponent<EnemyCtrl>();
        Debug.Log(transform.name + ": LoadEnemyCtrl", gameObject);
    }
    protected override bool CanDespawnObj()
    {
        float hp = this.enemyCtrl.DamageReceiver.Hp;
        if (hp < 0) return true;
        return false;
    }
    public override void DespawnObj()
    {
        GameManager.Instance.PointKillEnemy.AddKills(1);
        EnemySpawner.Instance.Despawn(transform.parent);
    }
    
    public virtual void DespawnerWhenDisable()
    {
        EnemySpawner.Instance.Despawn(transform.parent);
    }
}
