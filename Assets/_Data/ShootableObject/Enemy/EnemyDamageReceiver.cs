using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDamageReceiver : DamageReceiver
{
    [SerializeField] protected EnemyCtrl enemyCtrl;
    public EnemyCtrl EnemyCtrl => enemyCtrl;

    //[SerializeField] protected SphereCollider sphereCollider;
    //public SphereCollider SphereCollider => sphereCollider;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadEnemyCtrl();
        //this.LoadSphereCollider();
    }

    protected virtual void LoadEnemyCtrl()
    {
        if (this.enemyCtrl != null) return;
        this.enemyCtrl = transform.parent.GetComponent<EnemyCtrl>();
        Debug.Log(transform.name + ": LoadEnemyCtrl", gameObject);
    }
    //protected virtual void LoadSphereCollider()
    //{
    //    if (this.sphereCollider != null) return;
    //    this.sphereCollider = transform.GetComponent<SphereCollider>();
    //    Debug.Log(transform.name + ": LoadSphereCollider", gameObject);
    //}
    protected override void ReBorn()
    {
        this.hp = this.enemyCtrl.ShootableObjectSO.maxHp;
        this.maxHp = this.enemyCtrl.ShootableObjectSO.maxHp;
    }
    protected override IEnumerator OnDeadStartCoroutine()
    {
        this.ImpactEnable();
        this.OnDeadDrop();
        yield return StartCoroutine(this.Fading());
        this.Despawn();
    }
    protected virtual void ImpactEnable()
    {
        bool condition = this.IsDead();
        if (!condition) return;
        this.enemyCtrl.EnemyImpact.enabled = false;
    }
    public virtual void OnDeadDrop()
    {
        Vector3 pos = transform.position;
        Quaternion rot = transform.rotation;
        ItemSpawner.Instance.Drop(enemyCtrl.ShootableObjectSO.dropList, pos, rot);
    }
    protected virtual IEnumerator Fading()
    {
        this.enemyCtrl.ObjDeathEffectCtrl.IsDead();
        float time = 0.6f  /*this.enemyCtrl.FadeAway.Duration*/;
        yield return new WaitForSeconds(time);
    }

    protected virtual void Despawn()
    {
        EnemySpawner.Instance.Despawn(transform.parent);
        this.isDead = false;
        this.enemyCtrl.ObjDeathEffectCtrl.FinishEvent();
    }

    public override void Deduct(float deduct)
    {
        base.Deduct(deduct);
        //Debug.LogWarning(transform.name);
    }
}
