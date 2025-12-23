using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIButtonShopUpgradeAbstract : MonoBehaviourCtrl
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
}
