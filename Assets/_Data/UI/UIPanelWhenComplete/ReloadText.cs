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
        int text = GameManager.Instance.CoinManager.Coin;
        this.textMeshProUGUI.SetText("Coin : " + text);
    }
}
