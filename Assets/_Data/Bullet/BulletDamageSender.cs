using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletDamageSender : DamageSender
{
    [SerializeField] protected BulletCtrl bulletCtrl;
    public BulletCtrl BulletCtrl => bulletCtrl;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadBulletCtrl();
    }

    protected virtual void LoadBulletCtrl()
    {
        if (this.bulletCtrl != null) return;
        this.bulletCtrl = transform.parent.GetComponent<BulletCtrl>();
        Debug.Log(transform.name + ": LoadBulletCtrl", gameObject);
    }
    protected override void Send(DamageReceiver damageReceiver)
    {
        float damageBonus = this.bulletCtrl.CharCtrl.CalculateDamage._CalculateDamage();
        float BaseDamage = GameManager.Instance.SkillCtrl.BasicAttack.Damage;
        this.damage = damageBonus + BaseDamage;
        damageReceiver.Deduct(this.damage);
        this.DespawnBullet();
    }

   
    protected virtual void DespawnBullet()
    {
        BulletPiercing bulletPiercing = GameManager.Instance.SkillCtrl.BulletPiercing;
        if (bulletPiercing.CheckIsMax()) return;
        this.bulletCtrl.BulletDespawn.DespawnObj();
    }
}
