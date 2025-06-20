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
        this.damage = this.bulletCtrl.CharCtrl.DamageCalculation.CalculateDamage();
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
