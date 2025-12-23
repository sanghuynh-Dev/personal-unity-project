using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillDamageSender : DamageSender
{
    [SerializeField] protected SkillsCtrl skillsCtrl;
    public SkillsCtrl SkillsCtrl => skillsCtrl;
    public float calculator;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSkillsCtrl();
    }
    protected virtual void LoadSkillsCtrl()
    {
        if (this.skillsCtrl != null) return;
        this.skillsCtrl = transform.parent.GetComponent<SkillsCtrl>();
        Debug.Log(transform.name + ": LoadSkillsCtrl", gameObject);
    }
    protected override void Send(DamageReceiver damageReceiver)
    {
        float baseDamage = GameManager.Instance.SkillCtrl.GetDamage(transform.parent.name);
        float damageFromChar = this.skillsCtrl.CharCtrl.CalculateDamage.GetDamage();
        this.calculator = Mathf.FloorToInt(damageFromChar * 0.5f);
        this.damage = baseDamage + calculator;
        damageReceiver.Deduct(this.damage);
        
    }
}
