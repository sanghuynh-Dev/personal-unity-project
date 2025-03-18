using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyFollowPlayer : FollowTarget
{
    [SerializeField] protected EnemyCtrl enemyCtrl;
    protected override void Reset()
    {
        base.Reset();
        this.speed = 0.01f;
    }
    protected override void LoadComponent()
    {
        base.LoadComponent();
        this.LoadEnemyCtrl();
    }
    protected virtual void LoadEnemyCtrl()
    {
        if (this.enemyCtrl != null) return;
        this.enemyCtrl = transform.parent.GetComponent<EnemyCtrl>();
        Debug.Log(transform.name + ": LoadEnemyCtrl", gameObject);
    }
    protected override void Follow()
    {
        Rigidbody2D rb = this.enemyCtrl.Rigidbody2D;
        if (rb == null) return;
        Transform target = PlayerPos.Instance.Target;
        Vector3 objPos = Vector3.MoveTowards(rb.position, target.position, this.speed);
        rb.MovePosition(objPos);
    }
}
