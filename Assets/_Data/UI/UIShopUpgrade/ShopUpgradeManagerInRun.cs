using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopUpgradeManagerInRun : SingletonCtrl<ShopUpgradeManagerInRun>
{
    [SerializeField] protected ShopUpgradeData data;
    public ShopUpgradeData Data => data;
    protected override void Awake()
    {
        base.Awake();
        this.LoadShopUpgrade();
    }
    protected virtual void LoadShopUpgrade()
    {
        ShopUpgradeData shopUpgradeData = SaveManager.Loads<ShopUpgradeData>("ShopUpgradeData");
        this.data.coins = shopUpgradeData.coins;
        for (int i = 0; i < data.stats.Count; i++)
        {
            data.stats[i].level = shopUpgradeData.stats[i].level;
        }
    }

    public virtual int GetLevel(string name)
    {
        foreach (var stat in data.stats)
        {
            if (stat.name != name) continue;
            return stat.level;
        }
        return 0;
    }
}
