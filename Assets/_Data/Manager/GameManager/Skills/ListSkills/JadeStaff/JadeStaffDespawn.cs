using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JadeStaffDespawn : DespawnByDistance
{
    [SerializeField] protected JadeStaffCtrl jadeStaffCtrl;
    public JadeStaffCtrl JadeStaffCtrl => jadeStaffCtrl;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadArrowOfJudgementCtrl();
    }
    protected virtual void LoadArrowOfJudgementCtrl()
    {
        if (this.jadeStaffCtrl != null) return;
        this.jadeStaffCtrl = transform.parent.GetComponent<JadeStaffCtrl>();
        Debug.Log(transform.name + ": LoadTestCtrl", gameObject);
    }
    public override void DespawnObj()
    {
        //this.arrowOfJudgementCtrl.ArrowOfJudgementManager.OnStart();
        SkillSpawner.Instance.Despawn(transform.parent);
    }
}
