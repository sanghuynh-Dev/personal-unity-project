using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class DamageReceiver : MonoBehaviourCtrl
{
    [SerializeField] protected float hp;
    public float Hp => hp;
    [SerializeField] protected float maxHp;
    public float MaxHp => maxHp;

    protected bool isDead = false;

    protected override void Reset()
    {
        base.Reset();
        this.ReBorn();
    }
    protected override void OnEnable()
    {
        this.ReBorn();
    }
    public virtual void ReBorn()
    {
        this.hp = this.maxHp;
    }
    public virtual void AddHp(float add)
    {
        if (this.isDead) return;

        this.maxHp += add;
        this.hp += add;
        if (this.hp >= this.maxHp) this.hp = this.maxHp;
    }
    public virtual void Deduct(float deduct)
    {
        if (this.isDead) return;

        this.hp -= deduct;
        if (this.hp <= 0) this.hp = 0;
        this.CheckIsDead();
    }
    public virtual void Heal(float add)
    {
        if (this.hp >= this.maxHp) this.hp = this.maxHp;
        this.hp += add;
    }
    public virtual bool IsDead()
    {
        return this.hp <= 0;
    } 

    protected virtual void CheckIsDead()
    {
        if (!this.IsDead()) return;
        this.isDead = true;
        StartCoroutine(this.OnDeadStartCoroutine());
    }

    protected abstract IEnumerator OnDeadStartCoroutine();

}
