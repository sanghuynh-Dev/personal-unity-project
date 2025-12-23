using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinDespawn : MonoBehaviourCtrl
{
    [SerializeField] protected CoinCtrl coinCtrl;
    public CoinCtrl CoinCtrl => coinCtrl;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCoinCtrl();
    }
    protected virtual void LoadCoinCtrl()
    {
        if (this.coinCtrl != null) return;
        this.coinCtrl = transform.parent.GetComponent<CoinCtrl>();
        Debug.Log(transform.name + ": LoadCoinCtrl", gameObject);
    }
    public virtual void Despawn()
    {
        ItemSpawner.Instance.Despawn(transform.parent);
        this.coinCtrl.ItemSpawnPos.canMove();
    }
}
