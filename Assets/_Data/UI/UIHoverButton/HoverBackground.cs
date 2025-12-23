using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HoverBackground : HoverButton
{
    [SerializeField] protected Color hoverBackground = new Color(159, 168, 101);
    [SerializeField] protected Color originalColor = new Color(118, 115, 77);
    [SerializeField] protected UIButtonShopUpgradeCtrl uIButtonShopUpgradeCtrl;

    protected override void Start()
    {
        base.Start();
        this.originalColor = uIButtonShopUpgradeCtrl.Background.color;
    }
    protected override void OnHover()
    {
        this.uIButtonShopUpgradeCtrl.Background.color = this.hoverBackground;
    }

    protected override void ExitHover()
    {
        this.uIButtonShopUpgradeCtrl.Background.color = this.originalColor;
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadUIButtonShopUpgradeCtrl();
    }

    protected virtual void LoadUIButtonShopUpgradeCtrl()
    {
        if (this.uIButtonShopUpgradeCtrl == null)
            this.uIButtonShopUpgradeCtrl = transform.GetComponent<UIButtonShopUpgradeCtrl>();
    }
   
}
