using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReloadText : BaseTMPro
{
    protected override void OnEnable()
    {
        base.OnEnable();
        this.GetCoin();
    }
    protected virtual void GetCoin()
    {
        int coin = GameManager.Instance.CoinManager.Coin;
        int coinFromLootBelt = GameManager.Instance.CoinManager.coinLootBetl;
        if(coinFromLootBelt <= 0)
        {
            this.textMeshProUGUI.fontSize = 36;
            this.textMeshProUGUI.SetText("Coin : " + coin);
        }
        else
        {
            this.textMeshProUGUI.fontSize = 20;
            int total = coin + coinFromLootBelt;
            this.textMeshProUGUI.SetText($"{coin} + {coinFromLootBelt} (LootBelt) = {total}");
        }
    }
}
