using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpecialEnemyDespawn : DespawnByDistance
{
    [SerializeField] protected SpecialEnemyCtrl specialEnemyCtrl;
    public SpecialEnemyCtrl SpecialEnemyCtrl => specialEnemyCtrl;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSpecialEnemyCtrl();
    }
    protected virtual void LoadSpecialEnemyCtrl()
    {
        if (this.specialEnemyCtrl != null) return;
        this.specialEnemyCtrl = transform.parent.GetComponent<SpecialEnemyCtrl>();
        Debug.Log(transform.name + ": LoadSpecialEnemyCtrl", gameObject);
    }
    public override void DespawnObj()
    {
        StartCoroutine(this.CoroutineDespawnObj());
    }

    protected virtual IEnumerator CoroutineDespawnObj()
    {
        StartCoroutine(this.DespawnWhenDisable());
        yield return null;
        SpecialEnemySpawner.Instance.Despawn(transform.parent);

    }
    protected virtual IEnumerator DespawnWhenDisable()
    {
        Transform obj = this.specialEnemyCtrl.Holder;
        foreach (Transform child in obj)
        {
            this.HandleComponent(child);
            child.GetComponent<EnemyCtrl>().EnemyDespawn.DespawnerWhenDisable();
        }
        yield break;
    }

    protected virtual void HandleComponent(Transform prefabObj)
    {
        
        prefabObj.GetComponent<EnemyCtrl>().EnemyFollowPlayer.enabled = true;
        prefabObj.GetComponent<EnemyCtrl>().AnglePlayer.enabled = true;
        prefabObj.GetComponent<EnemyCtrl>().EnemyPhysicCollider.OnOffCollider(true);
        prefabObj.GetComponent<EnemyCtrl>().FlipEnemy.enabled = true;
    }
}
