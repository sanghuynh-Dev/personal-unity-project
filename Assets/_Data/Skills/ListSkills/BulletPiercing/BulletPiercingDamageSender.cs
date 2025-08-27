using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletPiercingDamageSender : DamageSender
{
    [SerializeField] protected BulletPiercingCtrl bulletPiercingCtrl;
    public BulletPiercingCtrl BulletPiercingCtrl => bulletPiercingCtrl;
    public float calculator;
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
        float baseDamage = GameManager.Instance.SkillCtrl.BulletPiercing.Damage;
        float damageFromChar = this.bulletPiercingCtrl.CharCtrl.CalculateDamage.GetDamage();
        this.calculator = Mathf.FloorToInt(damageFromChar * 0.5f);
        this.damage = baseDamage + calculator;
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
