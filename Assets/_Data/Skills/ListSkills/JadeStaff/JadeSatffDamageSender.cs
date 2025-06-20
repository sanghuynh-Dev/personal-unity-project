using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JadeSatffDamageSender : DamageSender
{
    [SerializeField] protected JadeStaffCtrl jadeStaffCtrl;
    public JadeStaffCtrl JadeStaffCtrl => jadeStaffCtrl;
    public float calculator;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadJadeStaffCtrl();
    }
    protected virtual void LoadJadeStaffCtrl()
    {
        if (this.jadeStaffCtrl != null) return;
        this.jadeStaffCtrl = transform.parent.GetComponent<JadeStaffCtrl>();
        Debug.Log(transform.name + ": LoadJadeStaffCtrl", gameObject);
    }
    protected override void Send(DamageReceiver damageReceiver)
    {
        Debug.LogWarning(transform.name + " Impact: " + damageReceiver.name);

        float baseDamage = GameManager.Instance.SkillCtrl.JadeStaff.Damage;
        float damageFromChar = this.jadeStaffCtrl.CharCtrl.DamageCalculation.GetDamage();
        this.calculator = Mathf.FloorToInt(damageFromChar * 0.5f);
        this.damage = baseDamage + calculator;
        damageReceiver.Deduct(this.damage);
        //this.jadeStaffCtrl.JadeStaffDamageReceiver.Deduct(1f);
    }
     
}
