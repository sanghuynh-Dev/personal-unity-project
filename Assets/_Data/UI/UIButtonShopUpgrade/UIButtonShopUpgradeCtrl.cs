using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIButtonShopUpgradeCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected Image background;
    public Image Background => background;
    [SerializeField] protected ShopUpgradeButton shopUpgradeButton;
    public ShopUpgradeButton ShopUpgradeButton => shopUpgradeButton;
    [SerializeField] protected ButtonUpgradeSo buttonUpgradeSo;
    public ButtonUpgradeSo ButtonUpgradeSo => buttonUpgradeSo;
    [SerializeField] protected UpgradeProgressBar upgradeProgressBar;
    public UpgradeProgressBar UpgradeProgressBar => upgradeProgressBar;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadImage();
        this.LoadShopUpgradeButton();
        this.LoadButtonUpgradeSo();
        this.LoadUpgradeProgressBar();
    }
    protected virtual void LoadButtonUpgradeSo()
    {
        if (this.buttonUpgradeSo != null) return;
        string resPath = "UpgradeData/" + transform.name;
        this.buttonUpgradeSo = Resources.Load<ButtonUpgradeSo>(resPath);
        Debug.Log(transform.name + ": LoadButtonUpgradeSo", gameObject);
    }
    protected virtual void LoadImage()
    {
        if (this.background == null)
            this.background = transform.Find("Background").GetComponent<Image>();
    }
    protected virtual void LoadUpgradeProgressBar()
    {
        if (this.upgradeProgressBar != null) return;
        this.upgradeProgressBar = transform.GetComponentInChildren<UpgradeProgressBar>();
        Debug.Log(transform.name + ": LoadUpgradeProgressBar", gameObject);
    }
    protected virtual void LoadShopUpgradeButton()
    {
        if (this.shopUpgradeButton != null) return;
        this.shopUpgradeButton = transform.GetComponent<ShopUpgradeButton>();
        Debug.Log(transform.name + ": LoadShopUpgradeButton" , gameObject);

    }
}
