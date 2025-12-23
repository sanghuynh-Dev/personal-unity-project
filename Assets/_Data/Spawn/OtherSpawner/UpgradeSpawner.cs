using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UpgradeSpawner : SingletonCtrl<UpgradeSpawner>
{
    public GameObject upgradeButtonPrefab;
    public Transform parent;
    public List<ButtonUpgradeSo> buttonUpgradeSo;
    protected override void Start()
    {
        base.Start();
        this.SpawnUpgrades();
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadButtonUpgradeSo();
    }
    protected virtual void LoadButtonUpgradeSo()
    {
        if (this.buttonUpgradeSo.Count > 0) return;
        string resPath = "UpgradeData";
        this.buttonUpgradeSo = Resources.LoadAll<ButtonUpgradeSo>(resPath).ToList();
    }
    protected virtual void SpawnUpgrades()
    {
        foreach (var data in buttonUpgradeSo)
        {
            GameObject buttonObj = Instantiate(upgradeButtonPrefab, parent);
            ShopUpgradeButton button = buttonObj.GetComponent<ShopUpgradeButton>();
            button.SetDataWhenSpawn(data);
        }
    }
}
