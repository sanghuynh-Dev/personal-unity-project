using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyFollowPlayer : FollowTarget
{
    [SerializeField] protected EnemyCtrl enemyCtrl;
    Vector2 lastPos;
    public float stuckTimer = 0f;
    protected override void Reset()
    {
        base.Reset();
        this.speed = 0.01f;
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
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

        Transform target = PlayerHolder.Instance.GetObj();
        Vector2 direction = ((Vector2)target.position - rb.position).normalized;
        this.MoveWhenStuck(direction);

        Vector3 objPos = Vector3.MoveTowards(rb.position, target.position, this.speed);
        rb.MovePosition(objPos);
        this.IncreaseSpeedByTime();
    }
    protected virtual void IncreaseSpeedByTime()
    {
        float timer = GameManager.Instance.TimerCtrl.timer;
        if (timer >= 150f) this.speed = 0.02f;
        if (timer >= 300f) this.speed = 0.03f;
        if (timer >= 400f) this.speed = 0.04f;
    }
    // Check if the enemy is trapped.
    protected virtual bool IsStuck()
    {
        return this.enemyCtrl.Rigidbody2D.velocity.magnitude < 0.1f;
    }

    protected virtual void MoveWhenStuck(Vector2 dir)
    {
        Vector2 move = dir * speed * Time.fixedDeltaTime;
        if (Vector2.Distance(this.enemyCtrl.Rigidbody2D.position, lastPos) < 0.01f)
            stuckTimer += Time.fixedDeltaTime;
        else
            stuckTimer = 0f;

        lastPos = this.enemyCtrl.Rigidbody2D.position;

        if (stuckTimer > 0.2f)
        {
            Vector2 perpendicular = Vector2.Perpendicular(dir);
            Vector2 jitter = perpendicular * Random.Range(-2f,2f);
            move += jitter * Time.fixedDeltaTime;
            //Debug.Log("ismove");
        }

        this.enemyCtrl.Rigidbody2D.MovePosition(this.enemyCtrl.Rigidbody2D.position + move);
    }
}
