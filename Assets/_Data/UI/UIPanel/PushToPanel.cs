using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class PushToPanel : MonoBehaviourCtrl
{
    [SerializeField] protected static List<string> currentSkillsList = new();
    [SerializeField] protected List<string> _currentSkillsList = new();
    protected virtual void Update()
    {
        _currentSkillsList = currentSkillsList;
    }
    public virtual void GetListSkills()
    {
        foreach (string child in PushToPanel.currentSkillsList)
        {
            this.UpdatePanel(child);
        }

    }

    public virtual void UpdatePanel(string nameSkill)
    {
        foreach (Transform child in transform)
        {
            SlotCtrl slotCtrl = child.GetComponent<SlotCtrl>();
            slotCtrl.SetNameSkill(nameSkill);
            if (slotCtrl.CheckIsSkillOverlap(nameSkill))
            {
                slotCtrl.ModelSkillCtrl.ChangeModel(nameSkill);
                return;
            }
        }
    }
}
