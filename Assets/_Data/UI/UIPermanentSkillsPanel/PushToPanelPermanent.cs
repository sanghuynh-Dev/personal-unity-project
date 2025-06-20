using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PushToPanelPermanent : PushToPanel
{
    protected static PushToPanelPermanent instance;
    public static PushToPanelPermanent Instance => instance;

    protected override void Awake()
    {
        base.Awake();
        if (PushToPanelPermanent.instance != null) Debug.Log("only one singleton");
        PushToPanelPermanent.instance = this;
    }
    public virtual void ChangeIndex(string nameSkill)
    {
        if (!this.CheckNameSkill(nameSkill)) return;
        foreach (Transform child in transform)
        {
            PermanentSkillPanel permanentSkillPanel = child.GetComponent<PermanentSkillPanel>();
            permanentSkillPanel.SetNameSkill(nameSkill);

            if (permanentSkillPanel.CheckIsSkillOverlap(nameSkill))
            {
                permanentSkillPanel.SwitchObjActive();

                permanentSkillPanel.ModelSkillCtrl.ChangeModel(nameSkill);
                if (this.CheckSkillstoAdd(nameSkill)) return;
                PushToPanel.currentSkillsList.Add(nameSkill);
                return;
            }
            if (permanentSkillPanel.skillNameInSlot != nameSkill) continue;
        }
    }

    protected virtual bool CheckSkillstoAdd(string nameSkill)
    {
        foreach (string child in PushToPanel.currentSkillsList)
        {
            if (child == nameSkill) return true;
        }
        return false;
    }
    protected virtual bool CheckNameSkill(string nameSkill)
    {
        List<Transform> availableSkills = GameManager.Instance.SkillCtrl.SkillManager.ListSkills;
        foreach (Transform child in availableSkills)
        {
            if (child.name != nameSkill) continue;
            return true;
        }
        return false;
    }
}
