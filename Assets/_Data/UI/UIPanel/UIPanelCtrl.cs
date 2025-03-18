using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIPanelCtrl : MonoBehaviourCtrl
{
    protected static UIPanelCtrl instance;
    public static UIPanelCtrl Instance => instance;
    [SerializeField] protected UpgradeIndexBasic upgradeIndexBasic;
    public UpgradeIndexBasic UpgradeIndexBasic => upgradeIndexBasic;
    [SerializeField] protected UpgradeBulletPiercing upgradeBulletPiercing;
    public UpgradeBulletPiercing UpgradeBulletPiercing => upgradeBulletPiercing;

    protected override void Awake()
    {
        base.Awake();
        if (UIPanelCtrl.instance != null) Debug.LogError("only one singleton");
        UIPanelCtrl.instance = this;
    }
   
    protected override void LoadComponent()
    {
        base.LoadComponent();
        this.LoadUpgradeIndexBasic();
        this.LoadUpgradeBulletPiercing();
    }

    protected virtual void LoadUpgradeIndexBasic()
    {
        if (this.upgradeIndexBasic != null) return;
        this.upgradeIndexBasic = transform.GetComponentInChildren<UpgradeIndexBasic>();
        Debug.Log(transform.name + ": LoadUpgradeIndexBasic", gameObject);
    }
    protected virtual void LoadUpgradeBulletPiercing()
    {
        if (this.upgradeBulletPiercing != null) return;
        this.upgradeBulletPiercing = transform.GetComponentInChildren<UpgradeBulletPiercing>();
        Debug.Log(transform.name + ": LoadUpgradeBulletPiercing", gameObject);
    }
}
