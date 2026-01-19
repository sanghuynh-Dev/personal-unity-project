using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AOJLookAtTarget : ObjLookAtEnemy
{
    [SerializeField] protected ArrowOfJudgementCtrl arrowOfJudgementCtrl;
    public ArrowOfJudgementCtrl ArrowOfJudgementCtrl => arrowOfJudgementCtrl;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadArrowOfJudgementCtrl();
    }
    protected virtual void LoadArrowOfJudgementCtrl()
    {
        if (this.arrowOfJudgementCtrl != null) return;
        this.arrowOfJudgementCtrl = transform.parent.GetComponent<ArrowOfJudgementCtrl>();
        Debug.Log(transform.name + ": LoadArrowOfJudgementCtrl", gameObject);
    }
    protected override void SetRotation(Quaternion rot)
    {
        transform.parent.parent.rotation = rot;
    }
}
