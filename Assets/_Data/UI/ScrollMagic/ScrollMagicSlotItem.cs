using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScrollMagicSlotItem : SlotCtrl
{
    [SerializeField] protected PushToPanelScrollMagic pushToPanelScrollMagic;
    public PushToPanelScrollMagic PushToPanelScrollMagic => pushToPanelScrollMagic;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadPushToPanelScrollMagic();
    }
    protected virtual void LoadPushToPanelScrollMagic()
    {
        if (this.pushToPanelScrollMagic != null) return;
        this.pushToPanelScrollMagic = transform.parent.GetComponent<PushToPanelScrollMagic>();
        Debug.Log(transform.name + ": LoadPushToPanelScrollMagic", gameObject);
    }
}
