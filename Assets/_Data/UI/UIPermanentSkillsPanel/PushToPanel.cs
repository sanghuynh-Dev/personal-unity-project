using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class PushToPanel : MonoBehaviourCtrl
{
    public static List<Transform> currentSkillsList = new();
    [SerializeField] protected List<Transform> _currentSkillsList = new();
    public SkillCode skillCode;
    protected virtual void Update()
    {
        _currentSkillsList = currentSkillsList;
    }
    public virtual void GetListSkills(Transform nameSkill, SkillCode skillCode)
    {
        this.UpdatePanel(nameSkill, skillCode);
        //foreach (Transform child in PushToPanel.currentSkillsList)
        //{
        //    this.UpdatePanel(child);
        //}
    }
    public virtual void UpdatePanel(Transform skill, SkillCode skillCode)
    {
        foreach (Transform child in transform)
        {
            ScrollMagicSlotItem scrollMagicSlotItem = child.GetComponent<ScrollMagicSlotItem>();
            scrollMagicSlotItem.SetNameSkill(skill);
            if (scrollMagicSlotItem.CheckIsSkillOverlap(skill))
            {
                scrollMagicSlotItem.UpgradeMagicScroll.SkillFilter(skill, skillCode);
                scrollMagicSlotItem.UpgradeMagicScroll.ChangeTextWhenMaxLevel();
                return;
            }
        }
    }
    public virtual void ChangeIndex(Transform skillName, SkillCode type)
    {
        //if (!this.CheckEnum(type)) return;
        if (!this.CheckIsGearOrSkill(skillName, type)) return;
        foreach (Transform child in transform)
        {
            PermanentSkillPanel permanentSkillPanel = child.GetComponent<PermanentSkillPanel>();
            permanentSkillPanel.SetNameSkill(skillName);

            if (permanentSkillPanel.CheckIsSkillOverlap(skillName))
            {
                permanentSkillPanel.SwitchObjActive();

                permanentSkillPanel.ModelSkillCtrl.SkillFilter(skillName, type);
                if (this.CheckSkillstoAdd(skillName)) return;
                PushToPanel.currentSkillsList.Add(skillName);
                return;
            }
            if (permanentSkillPanel.skillNameInSlot.name != skillName.name) continue;
        }
    }
    protected virtual bool CheckEnum(SkillCode type)
    {
        Transform parent = transform.parent;
        foreach (Transform child in parent)
        {
            PushSkillPermanent pushToPanelPermanent = child.GetComponent<PushSkillPermanent>();
            if (pushToPanelPermanent.skillCode != type) continue;
            return true;
        }
        return false;
    }
    protected virtual bool CheckSkillstoAdd(Transform nameSkill)
    {
        if (nameSkill == null) return false;
        foreach (Transform child in PushToPanel.currentSkillsList)
        {
            if (child == null) continue;
            if (child.name == nameSkill.name) return true;
        }
        return false;
    }
    protected virtual bool CheckIsGearOrSkill(Transform nameSkill, SkillCode type)
    {
        Transform gameManager = GameManager.Instance.transform;
        foreach (Transform child in gameManager)
        {
            if (child.name != type.ToString()) continue;
            return this.CheckNameSkill(nameSkill, child);
        }
        return false;
    }
    protected virtual bool CheckNameSkill(Transform nameSkill, Transform objSkill)
    {
        List<Transform> availableSkills = objSkill.GetComponent<SkillAndGearAbstractManager>().ListSkills;
        foreach (Transform child in availableSkills)
        {
            if (child.name == nameSkill.name) return true;
        }
        return false;
    }
}
