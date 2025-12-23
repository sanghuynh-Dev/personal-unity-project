using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpecialFitCtrl : SpecialEnemyCtrl
{
    [SerializeField] protected SpecialFit specialFit;
    public SpecialFit SpecialFit => specialFit;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSpecialFit();
    }
    protected virtual void LoadSpecialFit()
    {
        if (this.specialFit != null) return;
        this.specialFit = transform.GetComponentInChildren<SpecialFit>();
        Debug.Log(transform.name + ": LoadSpecialFit", gameObject);
    }
}
