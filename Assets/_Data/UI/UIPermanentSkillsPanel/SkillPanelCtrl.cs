using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillPanelCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected PushToPanel skillAttackPanelCtrl;
    public PushToPanel SkillAttackPanelCtrl => skillAttackPanelCtrl;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSkillAttackPanelCtrl();
    }
    protected virtual void LoadSkillAttackPanelCtrl()
    {
        if (this.skillAttackPanelCtrl != null) return;
        this.skillAttackPanelCtrl = transform.GetComponentInChildren<PushToPanel>();
        Debug.Log(transform.name + ": LoadSkillAttackPanelCtrl", gameObject);
    }

  
}
