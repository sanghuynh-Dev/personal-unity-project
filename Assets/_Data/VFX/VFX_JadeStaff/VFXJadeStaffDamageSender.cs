using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VFXJadeStaffDamageSender : DamageSender
{
    [SerializeField] protected VFXJadeStaffCtrl _VFXJadeStaffCtrl;
    public VFXJadeStaffCtrl VFXJadeStaffCtrl => _VFXJadeStaffCtrl;
    public float calculator;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadVFXJadeStaffCtrl();
    }
    protected virtual void LoadVFXJadeStaffCtrl()
    {
        if (this._VFXJadeStaffCtrl != null) return;
        this._VFXJadeStaffCtrl = transform.parent.GetComponent<VFXJadeStaffCtrl>();
        Debug.Log(transform.name + ": LoadVFXJadeStaffCtrl", gameObject);
    }
    protected override void Send(DamageReceiver damageReceiver)
    {
        //float baseDamage = GameManager.Instance.SkillCtrl.JadeStaff.Damage;
        //float damageFromChar = this._VFXJadeStaffCtrl.CharCtrl.CalculateDamage.GetDamage();
        //this.calculator = Mathf.FloorToInt(damageFromChar * 0.5f);
        //this.damage = baseDamage + calculator;
        //damageReceiver.Deduct(this.damage);
    }

   
   
}
