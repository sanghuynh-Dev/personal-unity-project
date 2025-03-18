using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillAttackPanelCtrl : MonoBehaviourCtrl
{
    protected static SkillAttackPanelCtrl instance;
    public static SkillAttackPanelCtrl Instance => instance;

    [SerializeField] protected List<Transform> listSkills;
    protected override void Awake()
    {
        base.Awake();
        if (SkillAttackPanelCtrl.instance != null) Debug.Log("only one singleton");
        SkillAttackPanelCtrl.instance = this;
    }


    protected override void Start()
    {
        base.Start();
        this.listSkills = GameManager.Instance.SkillCtrl.SkillManager.ListSkills;
    }
    public virtual void ChangeIndex(string nameSkill)
    {
        if (!this.CheckNameSkill(nameSkill)) return;
        foreach(Transform child in transform)
        {
            SlotCtrl slotCtrl = child.GetComponent<SlotCtrl>();
            slotCtrl.SetNameSkill(nameSkill);

            if (slotCtrl.CheckIsSkillOverlap(nameSkill))
            {
                slotCtrl.SwitchObjActive();

                slotCtrl.ModelSkillCtrl.ChangeModel(nameSkill);
                return;
            }
            if (slotCtrl.nameSkillInSlot != nameSkill) continue;
            //slotCtrl.SwitchObjActive();
            //slotCtrl.ModelSkillCtrl.ChangeModel(nameSkill);
            //return;

            //if (slotCtrl.CheckSwitchObjActive()) continue;
        }
    }

    
    protected virtual bool CheckNameSkill(string nameSkill)
    {
        foreach(Transform child in this.listSkills)
        {
            if (child.name != nameSkill) continue;
            return true;
        }
        return false;
    }
}
