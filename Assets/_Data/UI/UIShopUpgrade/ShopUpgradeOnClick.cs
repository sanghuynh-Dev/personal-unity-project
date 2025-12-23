using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopUpgradeOnClick : OnClickButtons
{
    [SerializeField] protected UIButtonShopUpgradeCtrl uIButtonShopUpgradeCtrl;
    public UIButtonShopUpgradeCtrl UIButtonShopUpgradeCtrl => uIButtonShopUpgradeCtrl;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadUIButtonShopUpgradeCtrl();
    }
    protected virtual void LoadUIButtonShopUpgradeCtrl()
    {
        if (this.uIButtonShopUpgradeCtrl != null) return;
        this.uIButtonShopUpgradeCtrl = transform.GetComponent<UIButtonShopUpgradeCtrl>();
        Debug.Log(transform.name + ": LoadUIButtonShopUpgradeCtrl", gameObject);

    }
    protected override void Onclick()
    {
        ButtonUpgradeSo buttonUpgradeSo = this.uIButtonShopUpgradeCtrl.ButtonUpgradeSo;
        ShowInfoCtrl.Instance.SetButtonUpgradeSo(buttonUpgradeSo);

        //if (!ShopUpgradeManager.Instance.HaveEnoughMoney(buttonUpgradeSo,transform.name)) return;

        //int levelCurrent = ShopUpgradeManager.Instance.GetLevel(transform.name);
        //int limitLevel = ShopUpgradeManager.Instance.MaxUpgradeLevel;

        //if (levelCurrent >= limitLevel) return;
        //ShopUpgradeManager.Instance.BuyUpgrade(transform.name);
        //this.uIButtonShopUpgradeCtrl.ShopUpgradeButton.SetDataWhenUpLevel();
    }

    
}
