using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowOfJudgementDespawn : DespawnByDistance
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
        Debug.Log(transform.name + ": LoadTestCtrl", gameObject);
    }
    public override void DespawnObj()
    {
        this.arrowOfJudgementCtrl.ArrowOfJudgementManager.OnStart();
        SkillSpawner.Instance.Despawn(transform.parent);
    }
}
