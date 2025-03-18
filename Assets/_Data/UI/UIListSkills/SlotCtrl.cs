using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlotCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected ModelSkillCtrl modelSkillCtrl;
    public ModelSkillCtrl ModelSkillCtrl => modelSkillCtrl;

    public int count;
    public string nameSkillInSlot;

    protected override void LoadComponent()
    {
        base.LoadComponent();
        this.LoadModelSkillCtrl();
        //this.CheckSwitchObjActive();
    }
    protected virtual void LoadModelSkillCtrl()
    {
        if (this.modelSkillCtrl != null) return;
        this.modelSkillCtrl = transform.GetComponentInChildren<ModelSkillCtrl>();
        Debug.Log(transform.name + ": LoadModelSkillCtrl", gameObject);
    }
    public virtual void SwitchObjActive()
    {
        foreach (Transform child in transform)
        {
            //Debug.LogWarning("ERROR");

            if (this.count >= 2) return;
            bool isActive = child.gameObject.activeSelf;
            child.gameObject.SetActive(!isActive);
            this.count++;
        }
    }
    public virtual void SetNameSkill(string nameSkill)
    {
        if (!string.IsNullOrEmpty(this.nameSkillInSlot)) return;
        this.nameSkillInSlot = nameSkill;
    }
    public virtual bool CheckIsSkillOverlap(string nameSkill)
    {
        if (this.nameSkillInSlot == nameSkill) return true;
        return false;
    }
    public virtual bool CheckSwitchObjActive()
    {
        foreach (Transform child in transform)
        {
            if (child.gameObject.activeSelf == false ) return true;
        }
        return false;
    }

   
}
