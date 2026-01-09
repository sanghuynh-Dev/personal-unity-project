using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScrollMagicSlotItem : SlotCtrl
{
    [SerializeField] protected PushToPanelScrollMagic pushToPanelScrollMagic;
    public PushToPanelScrollMagic PushToPanelScrollMagic => pushToPanelScrollMagic;
    [SerializeField] protected UpgradeMagicScroll upgradeMagicScroll;
    public UpgradeMagicScroll UpgradeMagicScroll => upgradeMagicScroll;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadPushToPanelScrollMagic();
        this.LoadUpgradeMagicScroll();
    }
    protected virtual void LoadUpgradeMagicScroll()
    {
        if (this.upgradeMagicScroll != null) return;
        this.upgradeMagicScroll = transform.GetComponentInChildren<UpgradeMagicScroll>();
        Debug.Log(transform.name + ": LoadUpgradeMagicScroll", gameObject);
    }
    protected virtual void LoadPushToPanelScrollMagic()
    {
        if (this.pushToPanelScrollMagic != null) return;
        this.pushToPanelScrollMagic = transform.parent.GetComponent<PushToPanelScrollMagic>();
        Debug.Log(transform.name + ": LoadPushToPanelScrollMagic", gameObject);
    }
}
