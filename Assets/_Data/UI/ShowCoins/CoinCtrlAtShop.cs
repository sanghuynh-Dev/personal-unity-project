using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinCtrlAtShop : SingletonCtrl<CoinCtrlAtShop>
{
    [SerializeField] protected CoinTextAtShop coinTextAtShop;
    public CoinTextAtShop CoinTextAtShop => coinTextAtShop;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCoinTextAtShop();
    }
    protected virtual void LoadCoinTextAtShop()
    {
        if (this.coinTextAtShop != null) return;
        this.coinTextAtShop = transform.GetComponentInChildren<CoinTextAtShop>();
        Debug.Log(transform.name + ": LoadCoinTextAtShop", gameObject);
    }
}
