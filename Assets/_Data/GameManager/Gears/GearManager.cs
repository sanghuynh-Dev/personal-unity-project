using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GearManager : SkillAndGearAbstractManager
{
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadListGears();
    }

    protected virtual void LoadListGears()
    {
        if (this.listSkills.Count > 0) return;
        foreach (Transform child in transform)
        {
            this.listSkills.Add(child);
            child.gameObject.SetActive(false);
        }
    }
    public virtual void SetActiveObj(string name)
    {
        foreach (Transform child in this.listSkills)
        {
            if (child.name == name) child.gameObject.SetActive(true);
        }
    }
}
