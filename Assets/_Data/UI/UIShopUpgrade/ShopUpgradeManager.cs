using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopUpgradeManager : SingletonCtrl<ShopUpgradeManager>
{
    [SerializeField] protected int maxUpgradeLevel = 5;
    public int MaxUpgradeLevel => maxUpgradeLevel;
    [SerializeField] protected ShopUpgradeData data;
    public ShopUpgradeData Data => data;

    protected override void Awake()
    {
        base.Awake();
        //this.ResetData();
        this.LoadData();
    }
    protected override void Reset()
    {
        base.Reset();
        this.ResetData();
    }
    protected override void Start()
    {
        base.Start();
        //data.coins = 50000;
        this.DeductCoinAndUpdateCoin(0);
    }

    protected virtual void ResetData()
    {
        SaveManager.ResetSaveData("ShopUpgradeData");
    }
    public virtual void SaveData()
    {
        SaveManager.Saves(data, "ShopUpgradeData");
    }
    protected virtual void LoadData()
    {
        ShopUpgradeData shopUpgradeData = SaveManager.Loads<ShopUpgradeData>("ShopUpgradeData");
        this.data.coins = shopUpgradeData.coins;
        for (int i = 0; i < data.stats.Count; i++)
        {
            data.stats[i].level = shopUpgradeData.stats[i].level;
        }
    }
    public virtual void BuyUpgrade(string type)
    {
        foreach(var stat in data.stats)
        {
            if (stat.name != type) continue;
            stat.level++;
            break;
        }
    }
    public virtual bool HaveEnoughMoney(ButtonUpgradeSo buttonUpgradeSo, string name)
    {
        int coin = data.coins;
        int level = this.GetLevel(name);
        int price;
        if (int.TryParse(buttonUpgradeSo.prices[level] , out price)){
            Debug.Log("Complete: " + price);
        }
        else
        {
            price = 0;
        }

        if (coin < price) return false;
        this.DeductCoinAndUpdateCoin(price);
        return true;
    }

    protected virtual void DeductCoinAndUpdateCoin(int price)
    {
        this.data.coins -= price;
        CoinCtrlAtShop.Instance.CoinTextAtShop.LoadCoin(data.coins);
    }
    public virtual void AddCoinAndUpdateCoin(int price)
    {
        this.data.coins += price;
        CoinCtrlAtShop.Instance.CoinTextAtShop.LoadCoin(data.coins);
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

    public virtual void ResetLevel(string name)
    {
        foreach (var stat in data.stats)
        {
            if (stat.name != name) continue;
            stat.level = 0;
        }
    }
}
