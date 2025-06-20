using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamagePopupabstract : MonoBehaviourCtrl
{
    [SerializeField] protected DamagePopupCtrl damagePopupCtrl;
    public DamagePopupCtrl DamagePopupCtrl => damagePopupCtrl;

   
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadDamagePopupCtrl();
    }
    public virtual void LoadDamagePopupCtrl()
    {
        if (this.damagePopupCtrl != null) return;
        this.damagePopupCtrl = transform.parent.GetComponent<DamagePopupCtrl>();
        Debug.Log(transform.name + ": LoadDamagePopupCtrl", gameObject);
    }
}
