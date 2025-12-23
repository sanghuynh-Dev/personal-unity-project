using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinFollowPlayer : ItemFollowPlayer
{
    [SerializeField] protected CoinCtrl coinCtrl;
    public CoinCtrl CoinCtrl => coinCtrl;
    protected override void OnEnable()
    {
        base.OnEnable();
        this.alreadyAdded = false;
    }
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
    protected override void Event()
    {
        this.coinCtrl.CoinPoint.AddCoin();
    }
}
