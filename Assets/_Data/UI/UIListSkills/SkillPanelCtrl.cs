using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillPanelCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected SkillAttackPanelCtrl skillAttackPanelCtrl;
    public SkillAttackPanelCtrl SkillAttackPanelCtrl => skillAttackPanelCtrl;
    protected override void LoadComponent()
    {
        base.LoadComponent();
        this.LoadSkillAttackPanelCtrl();
    }
    protected virtual void LoadSkillAttackPanelCtrl()
    {
        if (this.skillAttackPanelCtrl != null) return;
        this.skillAttackPanelCtrl = transform.GetComponentInChildren<SkillAttackPanelCtrl>();
        Debug.Log(transform.name + ": LoadSkillAttackPanelCtrl", gameObject);
    }
}
