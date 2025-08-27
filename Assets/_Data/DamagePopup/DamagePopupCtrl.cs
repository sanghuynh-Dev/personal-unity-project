using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamagePopupCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected DamagePopupDespawn damagePopupDespawn;
    public DamagePopupDespawn DamagePopupDespawn => damagePopupDespawn;

   
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadDamagePopupDespawn();
    }
    public virtual void LoadDamagePopupDespawn()
    {
        if (this.damagePopupDespawn != null) return;
        this.damagePopupDespawn = transform.GetComponentInChildren<DamagePopupDespawn>();
        Debug.Log(transform.name + ": LoadDamagePopupDespawn", gameObject);
    }
}
