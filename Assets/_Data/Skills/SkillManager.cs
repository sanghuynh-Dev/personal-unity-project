using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillManager : MonoBehaviourCtrl
{
    [SerializeField] protected List<Transform> listSkills;

    public List<Transform> ListSkills => listSkills;


    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSkillsList();
        SetActiveObj("MagicBook");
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
    public virtual Transform GetSkillByString(string name)
    {

        foreach (Transform child in this.listSkills)
        {
            if (child.name == name) return child;
        }
        return null;
    }

    public virtual List<Transform> ListSkillActivateSkills()
    {
        List<Transform> listSkill = new();
        foreach (Transform child in transform)
        {
            if (!child.gameObject.activeSelf) continue;
            listSkill.Add(child);
        }
        return listSkill;
    }

    public virtual (int level, Sprite sprite) GetSkillInfo(string nameSkill)
    {
        foreach (Transform child in transform)
        {
            if (child.name != nameSkill) continue;

            Skill_IndexCtrl skill_IndexCtrl = child.GetComponent<Skill_IndexCtrl>();
            if (skill_IndexCtrl == null) return (0, null);

            return (skill_IndexCtrl.LevelCurrent, skill_IndexCtrl.SkillSo?.image);
        }
        return (0, null);
    }
}
