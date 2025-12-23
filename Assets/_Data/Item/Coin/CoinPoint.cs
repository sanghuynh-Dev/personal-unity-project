using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinPoint : MonoBehaviourCtrl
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
    public virtual void AddCoin()
    {
        CoinSO coinSO = this.coinCtrl.BaseSO as CoinSO;
        int baseCoin = coinSO.coins;
        GameManager.Instance.CoinManager.AddCoins(baseCoin);
        this.coinCtrl.HandleComponent(false);
        this.coinCtrl.ItemDespawn.Despawn();
    }
}
