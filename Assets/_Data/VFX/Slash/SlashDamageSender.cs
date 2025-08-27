using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlashDamageSender : DamageSender
{
    [SerializeField] protected SlashCtrl slashCtrl;
    public SlashCtrl SlashCtrl => slashCtrl;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSlashCtrl();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        
    }
    protected virtual void LoadSlashCtrl()
    {
        if (this.slashCtrl != null) return;
        this.slashCtrl = transform.parent.GetComponent<SlashCtrl>();
        Debug.Log(transform.name + ": LoadSlashCtrl", gameObject);
    }
    protected override void Send(DamageReceiver damageReceiver)
    {
        float damageBonus = this.slashCtrl.CharCtrl.CalculateDamage._CalculateDamage();
        float BaseDamage = GameManager.Instance.SkillCtrl.BasicAttack.Damage;
        this.damage = damageBonus + BaseDamage;
        damageReceiver.Deduct(this.damage);
    }

}
