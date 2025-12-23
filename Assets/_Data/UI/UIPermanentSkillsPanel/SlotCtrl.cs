using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SlotCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected ModelSkillCtrl modelSkillCtrl;
    public ModelSkillCtrl ModelSkillCtrl => modelSkillCtrl;
   
    public Transform skillNameInSlot;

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
    public virtual void SetNameSkill(Transform nameSkill)
    {
        if (this.skillNameInSlot != null) return;
        this.skillNameInSlot = nameSkill;
    }
    public virtual bool CheckIsSkillOverlap(Transform nameSkill)
    {
        if (this.skillNameInSlot == null) Debug.LogError("Not have");

        if (this.skillNameInSlot.name == nameSkill.name) return true;
        return false;
    }
}
