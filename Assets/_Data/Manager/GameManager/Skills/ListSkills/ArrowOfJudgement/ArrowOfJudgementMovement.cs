using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowOfJudgementMovement : ArrowOfJudgementCtrlAbstract
{
    
    [SerializeField] protected Transform pointMove;

    [Header("index")]
    [SerializeField] protected float limitTime = 10f;
    [SerializeField] protected float timer = 0;
    [SerializeField] protected float speed = 4f;

    protected virtual void FixedUpdate()
    {
        this.Moving();
        this.EndMovement();
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        this.GetEndPoint();
    }
    protected virtual void Moving()
    {
        if (this.pointMove == null) return;
        Vector3 distance = Vector3.MoveTowards(transform.position, pointMove.position, speed);
        transform.parent.parent.position = distance;
    }
    protected virtual void EndMovement()
    {
        this.timer += Time.deltaTime;
        if (this.timer < this.limitTime) return;
        this.timer = 0;
        this.arrowOfJudgementCtrl.ArrowOfJudgementManager.OnFinish();
    }

    protected virtual void GetEndPoint()
    {
        this.pointMove = this.arrowOfJudgementCtrl.EndPoint;
    }
}
