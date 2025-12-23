using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinTextAtShop : BaseTMPro
{
    public virtual void LoadCoin(int coin)
    {
        this.textMeshProUGUI.SetText(coin.ToString());
    }
}
