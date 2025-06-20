using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SlotCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected ModelSkillCtrl modelSkillCtrl;
    public ModelSkillCtrl ModelSkillCtrl => modelSkillCtrl;
   
    public string skillNameInSlot;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadModelSkillCtrl();
        //this.CheckSwitchObjActive();
    }

    protected virtual void LoadModelSkillCtrl()
    {
        if (this.modelSkillCtrl != null) return;
        this.modelSkillCtrl = transform.GetComponentInChildren<ModelSkillCtrl>();
        Debug.Log(transform.name + ": LoadModelSkillCtrl", gameObject);
    }
    public virtual void SetNameSkill(string nameSkill)
    {
        if (!string.IsNullOrEmpty(this.skillNameInSlot)) return;
        this.skillNameInSlot = nameSkill;
    }
    public virtual bool CheckIsSkillOverlap(string nameSkill)
    {
        if (this.skillNameInSlot == nameSkill) return true;
        return false;
    }
}
