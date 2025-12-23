using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterEyeDamageSender : DamageSender
{
    [SerializeField] protected MonsterEyeCtrl monsterEyeCtrl;
    public MonsterEyeCtrl MonsterEyeCtrl => monsterEyeCtrl;
    public float calculator;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadMonsterEyeCtrl();
    }
    protected virtual void LoadMonsterEyeCtrl()
    {
        if (this.monsterEyeCtrl != null) return;
        this.monsterEyeCtrl = transform.parent.GetComponent<MonsterEyeCtrl>();
        Debug.Log(transform.name + ": LoadMonsterEyeCtrl", gameObject);
    }
    protected override void Send(DamageReceiver damageReceiver)
    {
        Debug.LogWarning("RUNNNNNNNNNNNNNNNN");

        //float baseDamage = this.monsterEyeCtrl.MonsterEye.Damage;
        //float damageFromChar = this.monsterEyeCtrl.CharCtrl.CalculateDamage.GetDamage();
        //this.calculator = Mathf.FloorToInt(damageFromChar * 0.5f);
        //this.damage = baseDamage + calculator;
        //damageReceiver.Deduct(this.damage);

    }
}
