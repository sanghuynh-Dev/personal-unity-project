using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveDataWhenRunCompleted : OnClickButtons
{
    protected override void Onclick()
    {
        throw new System.NotImplementedException();
    }

    protected virtual void SaveData()
    {
        ShopUpgradeData shopUpgradeData = SaveManager.Loads<ShopUpgradeData>("ShopUpgradeData");
        int coin = GameManager.Instance.CoinManager.TotalCoins();
        shopUpgradeData.coins += coin;
        SaveManager.Saves(shopUpgradeData, "ShopUpgradeData");
    }
}
