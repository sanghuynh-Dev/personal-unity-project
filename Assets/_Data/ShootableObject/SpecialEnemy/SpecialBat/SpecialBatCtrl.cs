using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpecialBatCtrl : SpecialEnemyCtrl
{
    [SerializeField] protected SpecialBat specialBat;
    public SpecialBat SpecialBat => specialBat;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSpecialBat();
    }
    protected virtual void LoadSpecialBat()
    {
        if (this.specialBat != null) return;
        this.specialBat = transform.GetComponentInChildren<SpecialBat>();
        Debug.Log(transform.name + ": LoadSpecialBat", gameObject);
    }
}
