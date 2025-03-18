using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeJadeStaff : UpgradeButtonBase
{
    protected override void OnEnable()
    {
        base.OnEnable();
        //this.LoadNoteSkill();
    }

    protected override void OnClick()
    {
        this.Upgrade();
        Debug.Log("Upgraded");
    }
    protected virtual void Upgrade()
    {
        SkillCtrl skillCtrl = GameManager.Instance.SkillCtrl;
        skillCtrl.SkillManager.SetActiveObj(transform.name);
        int levelCurrent = skillCtrl.JadeStaff.LevelCurrent;
        int levelMax = skillCtrl.JadeStaff.LevelMax;
        if (levelCurrent >= levelMax) return;
        levelCurrent++;
        GameManager.Instance.SkillCtrl.JadeStaff.SetLevel(levelCurrent);
        this.UpgradeIndex(skillCtrl, levelCurrent);
        this.GetNameSkillForPanel();
        this.uIButtonKey.CtrlHotKey.FinishEvent();
    }
    protected virtual void UpgradeIndex(SkillCtrl skillCtrl, int levelCurrent)
    {
        //SkillCtrl skillCtrl = GameManager.Instance.SkillCtrl;
        //int levelCurrent = skillCtrl.JadeStaff.LevelCurrent;
        SkillsIndex skillsIndex = skillCtrl.JadeStaff.SkillSo.listUpgrade[levelCurrent - 1];

        skillCtrl.JadeStaff.SetIndex(skillsIndex);
        this.LoadNoteSkill();

    }
    protected virtual void LoadNoteSkill()
    {
        JadeStaff jadeStaff = GameManager.Instance.SkillCtrl.JadeStaff;
        int levelCurrent = jadeStaff.LevelCurrent;
        int nextLevelIndex = levelCurrent;

        if (nextLevelIndex < jadeStaff.SkillSo.listUpgrade.Count)
        {
            SkillsIndex skillsIndex = jadeStaff.SkillSo.listUpgrade[nextLevelIndex];
            this.tMPro.SetText(skillsIndex.noteSkill);
        }
        else
        {
            this.tMPro.SetText("Max level reached");
        }
    }
}
