using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopUpgradeButton : UIButtonShopUpgradeAbstract
{
    [SerializeField] protected Image buttonImage;
    [SerializeField] protected TextMeshProUGUI text;
    [SerializeField] protected string nameObj;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadModel();
        this.LoadText();
    }

    protected virtual void LoadModel()
    {
        if (this.buttonImage != null) return;
        this.buttonImage = transform.Find("Model").GetComponent<Image>();
        Debug.Log(transform.name + "LoadModel", gameObject);
    }
    protected virtual void LoadText()
    {
        if (this.text != null) return;
        this.text = transform.Find("CoinText").GetComponentInChildren<TextMeshProUGUI>();
        Debug.Log(transform.name + "LoadText", gameObject);
    }
    public void SetDataWhenSpawn(ButtonUpgradeSo data)
    {
        transform.name = data.upgradeName;
        this.buttonImage.sprite = data.icon;
        int level = ShopUpgradeManager.Instance.GetLevel(transform.name);
        this.text.SetText(data.prices[level]);
        this.ChangeValueByLevel(level);
    }
    public virtual void SetDataWhenUpLevel()
    {
        int level = ShopUpgradeManager.Instance.GetLevel(transform.name);
        ButtonUpgradeSo data = uIButtonShopUpgradeCtrl.ButtonUpgradeSo;
        this.text.SetText(data.prices[level]);
        this.ChangeValueByLevel(level);
    }

    protected virtual void ChangeValueByLevel(int level)
    {
        Slider slider = uIButtonShopUpgradeCtrl.UpgradeProgressBar.Slider;
        float value = Mathf.Round((level * 0.2f) * 10f) / 10f;
        slider.value = value;
    }
   

}
