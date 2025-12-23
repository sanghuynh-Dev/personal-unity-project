using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BreadFollowPlayer : ItemFollowPlayer
{
    [SerializeField] protected BreadCtrl breadCtrl;
    public BreadCtrl BreadCtrl => breadCtrl;
    protected override void OnEnable()
    {
        base.OnEnable();
        this.alreadyAdded = false;
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadBreadCtrl();
    }
    protected virtual void LoadBreadCtrl()
    {
        if (this.breadCtrl != null) return;
        this.breadCtrl = transform.parent.GetComponent<BreadCtrl>();
        Debug.Log(transform.name + ": LoadBreadCtrl", gameObject);
    }
    protected override void Event()
    {
        this.breadCtrl.BreadEvent.Heal();
    }
}
