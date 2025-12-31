using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeSkillManager : UpgradeButtonBase
{
    protected override void OnEnable()
    {
        base.OnEnable();
        this.LoadNoteStart();
    }
    protected virtual void Upgrade(string name)
    {
        SkillCtrl skillCtrl = GameManager.Instance.SkillCtrl;
        skillCtrl.SkillManager.SetActiveObj(transform.name);
        int levelCurrent = skillCtrl.SkillManager.GetLevel("LevelCurrent", name);
        int levelMax = skillCtrl.SkillManager.GetLevel("LevelMax", name);
        if (levelCurrent >= levelMax) return;
        levelCurrent++;
        skillCtrl.SkillManager.SetLevels(levelCurrent, name);
        this.UpgradeIndex(skillCtrl, levelCurrent, name);
        this.GetNameSkillForPanel();
        this.uIButtonKey.CtrlHotKey.FinishEvent();
    }
    protected virtual void UpgradeIndex(SkillCtrl skillCtrl, int levelCurrent, string name)
    {
        SkillsStat skillsStat = skillCtrl.SkillManager.GetSkillsStat(levelCurrent, name);

        skillCtrl.SkillManager.SetIndex(skillsStat, name);
        this.LoadNoteSkill(skillCtrl, levelCurrent, name);

    }
    protected virtual void LoadNoteSkill(SkillCtrl skillCtrl, int levelCurrent, string name)
    {
        int nextLevelIndex = levelCurrent;

        if (nextLevelIndex < skillCtrl.SkillManager.GetListUpgradeCount(name))
        {
            SkillsStat skillsStat = skillCtrl.SkillManager.GetNextStat(nextLevelIndex, name);
            this.tMPro.SetText(skillsStat.noteSkill);
        }
        else
        {
            this.tMPro.SetText("Max level reached");
        }
    }
    protected virtual void LoadNoteStart()
    {
        SkillCtrl skillCtrl = GameManager.Instance.SkillCtrl;
        int levelCurrent = skillCtrl.SkillManager.GetLevel("LevelCurrent", transform.name);
        this.LoadNoteSkill(skillCtrl, levelCurrent, transform.name);
    }

    protected override void Onclick()
    {
        this.Upgrade(transform.name);
        Debug.Log("Upgraded");
    }
}
