using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public abstract class SkillsCtrlAbstract : MonoBehaviourCtrl
{
    [SerializeField] protected SkillsCtrl skillsCtrl;
    public SkillsCtrl SkillsCtrl => skillsCtrl;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSkillsCtrl();
    }
    protected virtual void LoadSkillsCtrl()
    {
        if (this.skillsCtrl != null) return;
        this.skillsCtrl = transform.parent.GetComponent<SkillsCtrl>();
        Debug.Log(transform.name + ": LoadSkillsCtrl", gameObject);
    }
}
