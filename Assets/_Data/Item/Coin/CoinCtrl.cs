using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinCtrl : ItemSOCtrl
{
    [SerializeField] protected CoinPoint coinPoint;
    public CoinPoint CoinPoint => coinPoint;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCoinPoint();
    }
    protected virtual void LoadCoinPoint()
    {
        if (this.coinPoint != null) return;
        this.coinPoint = transform.GetComponentInChildren<CoinPoint>();
        Debug.Log(transform.name + ": LoadCoinPoint", gameObject);
    }
   
}
