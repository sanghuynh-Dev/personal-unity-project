using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagicBookDamageSender : DamageSender
{
    [SerializeField] protected MagicBookCtrl magicBookCtrl;
    public MagicBookCtrl MagicBookCtrl => magicBookCtrl;
    public float calculator;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadMagicBookCtrl();
    }
    protected virtual void LoadMagicBookCtrl()
    {
        if (this.magicBookCtrl != null) return;
        this.magicBookCtrl = transform.parent.GetComponent<MagicBookCtrl>();
        Debug.Log(transform.name + ": LoadMagicBookCtrl", gameObject);
    }
    protected override void Send(DamageReceiver damageReceiver)
    {
        float baseDamage = GameManager.Instance.SkillCtrl.MagicBook.Damage;
        float damageFromChar = this.magicBookCtrl.CharCtrl.DamageCalculation.GetDamage();
        this.calculator = Mathf.FloorToInt(damageFromChar * 0.5f);
        this.damage = baseDamage + calculator;
        damageReceiver.Deduct(this.damage);
        
    }
}
