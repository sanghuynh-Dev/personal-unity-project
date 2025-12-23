using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillManager : SkillAndGearAbstractManager
{
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSkillsList();
    }
    protected virtual void LoadSkillsList()
    {
        if (this.listSkills.Count > 0) return; 
        foreach (Transform child in transform)
        {
            this.listSkills.Add(child);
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
