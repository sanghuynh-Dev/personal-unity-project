using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletPiercingDamageSender : DamageSender
{
    [SerializeField] protected BulletPiercingCtrl bulletPiercingCtrl;
    public BulletPiercingCtrl BulletPiercingCtrl => bulletPiercingCtrl;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadBulletCtrl();
    }

    protected virtual void LoadBulletCtrl()
    {
        if (this.bulletPiercingCtrl != null) return;
        this.bulletPiercingCtrl = transform.parent.GetComponent<BulletPiercingCtrl>();
        Debug.Log(transform.name + ": LoadBulletCtrl", gameObject);
    }
    protected override void Send(DamageReceiver damageReceiver)
    {
        this.damage = this.bulletPiercingCtrl.CharCtrl.DamageCalculation.CalculateDamage();
        damageReceiver.Deduct(this.damage);
        this.DespawnBullet();
    }


    protected virtual void DespawnBullet()
    {
        BulletPiercing bulletPiercing = GameManager.Instance.SkillCtrl.BulletPiercing;
        if (bulletPiercing.CheckIsMax()) return;
        this.bulletPiercingCtrl.BulletPiercingDespawn.DespawnObj();
    }
}
