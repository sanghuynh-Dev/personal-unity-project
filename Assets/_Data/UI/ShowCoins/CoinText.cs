using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinText : BaseTMProAndUpdate
{
    public override void OnUpdate()
    {
        base.OnUpdate();
        this.UpdateTextCoin();
    }
    protected virtual void UpdateTextCoin()
    {
        int coins = GameManager.Instance.CoinManager.Coin;

        this.textMeshProUGUI.SetText(coins.ToString());
    }
}
