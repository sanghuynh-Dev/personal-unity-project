using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonReset : OnClickButtons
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

        int levelCurrent = ShopUpgradeManager.Instance.GetLevel(buttonUpgradeSo.upgradeName);
        if (levelCurrent == 0) return;

        ShopUpgradeManager.Instance.AddCoinAndUpdateCoin(this.RefundCoins(levelCurrent));
        ShopUpgradeManager.Instance.ResetLevel(buttonUpgradeSo.upgradeName);

        this.CheckSetDataWhenUpLevel(buttonUpgradeSo.upgradeName);
        this.showInfoCtrl.SetButtonUpgradeSo(buttonUpgradeSo);
    }
    protected virtual void CheckSetDataWhenUpLevel(string name)
    {
        Transform obj = transform.parent.parent.parent.Find("SelectUpgrade");
        if (obj == null) Debug.LogWarning("errorrrrrrrrrrrrrrrrrrrrrr");
        foreach (Transform child in obj)
        {
            if (child.name != name) continue;
            UIButtonShopUpgradeCtrl uIButtonShopUpgradeCtrl = child.GetComponent<UIButtonShopUpgradeCtrl>();
            uIButtonShopUpgradeCtrl.ShopUpgradeButton.SetDataWhenUpLevel();
        }
    }
    protected virtual int RefundCoins(int levelCurrent)
    {
        int totalCoin = 0;
        for(int i = 0; i < levelCurrent; i++)
        {
            int price = int.Parse(this.showInfoCtrl.ButtonUpgradeSo.prices[i]);
            totalCoin += price;
        }
        return totalCoin;
    }
}
