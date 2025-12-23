using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillPanelCtrl : SingletonCtrl<SkillPanelCtrl>
{
    [SerializeField] protected PushSkillPermanent pushSkillPermanent;
    public PushSkillPermanent PushSkillPermanent => pushSkillPermanent;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadPushSkillPermanent();
    }
    protected virtual void LoadPushSkillPermanent()
    {
        if (this.pushSkillPermanent != null) return;
        this.pushSkillPermanent = transform.GetComponentInChildren<PushSkillPermanent>();
        Debug.Log(transform.name + ": LoadPushSkillPermanent", gameObject);
    }

    public virtual void CheckSkillAndChangeStat(Transform nameSkill, SkillCode type)
    {
        foreach (Transform child in transform)
        {
            PushToPanel pushToPanel = child.GetComponent<PushToPanel>();
            if (pushToPanel.skillCode != type) continue;
            pushToPanel.ChangeIndex(nameSkill, type);
        }
    }
}
