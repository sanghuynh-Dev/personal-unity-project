using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonUpgrade : OnClickButtons
{
    [SerializeField] protected ShowInfoCtrl showInfoCtrl;
    public ShowInfoCtrl ShowInfoCtrl => showInfoCtrl;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadShowInfoCtrl();
    }
    protected virtual void LoadShowInfoCtrl()
    {
        if (this.showInfoCtrl != null) return;
        this.showInfoCtrl = transform.parent.parent.GetComponent<ShowInfoCtrl>();
        Debug.Log(transform.name + ": LoadShowInfoCtrl", gameObject);

    }
    protected override void Onclick()
    {
        base.Onclick();
        ButtonUpgradeSo buttonUpgradeSo = this.showInfoCtrl.ButtonUpgradeSo;
        if (!ShopUpgradeManager.Instance.HaveEnoughMoney(buttonUpgradeSo, buttonUpgradeSo.upgradeName)) return;

        int levelCurrent = ShopUpgradeManager.Instance.GetLevel(buttonUpgradeSo.upgradeName);
        int limitLevel = ShopUpgradeManager.Instance.MaxUpgradeLevel;

        if (levelCurrent >= limitLevel) return;
        ShopUpgradeManager.Instance.BuyUpgrade(buttonUpgradeSo.upgradeName);
        this.CheckSetDataWhenUpLevel(buttonUpgradeSo.upgradeName);
        this.showInfoCtrl.SetButtonUpgradeSo(buttonUpgradeSo);
    }

    protected virtual void CheckSetDataWhenUpLevel(string name)
    {
        Transform obj = transform.parent.parent.parent.Find("SelectUpgrade");
        if (obj == null) Debug.LogWarning("errorrrrrrrrrrrrrrrrrrrrrr");
        foreach(Transform child in obj)
        {
            if (child.name != name) continue;
            UIButtonShopUpgradeCtrl uIButtonShopUpgradeCtrl = child.GetComponent<UIButtonShopUpgradeCtrl>();
            uIButtonShopUpgradeCtrl.ShopUpgradeButton.SetDataWhenUpLevel();
        }
    }
}
