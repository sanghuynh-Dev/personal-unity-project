using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BreadCtrl : ItemSOCtrl
{
    [SerializeField] protected BreadEvent breadEvent;
    public BreadEvent BreadEvent => breadEvent;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadBreadEvent();
    }
    protected virtual void LoadBreadEvent()
    {
        if (this.breadEvent != null) return;
        this.breadEvent = transform.GetComponentInChildren<BreadEvent>();
        Debug.Log(transform.name + ": LoadBreadEvent", gameObject);
    }
}
