using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GolemDamageReceiver : EnemyDamageReceiver
{
    [SerializeField] protected GolemCtrl golemCtrl;
    public GolemCtrl GolemCtrl => golemCtrl;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadGolemCtrl();
    }
    protected virtual void LoadGolemCtrl()
    {
        if (this.golemCtrl != null) return;
        this.golemCtrl = transform.parent.GetComponent<GolemCtrl>();
        Debug.Log(transform.name + ": LoadGolemCtrl", gameObject);
    }
    protected override IEnumerator OnDeadStartCoroutine()
    {
        this.ImpactEnable();
        this.OnDeadDrop();
        this.golemCtrl.SeparateYourself.Spawner();
        yield return StartCoroutine(this.Fading());
        this.Despawn();
    }
}
