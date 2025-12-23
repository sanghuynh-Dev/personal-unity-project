using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeBasicAttack : UpgradeButtonBase
{
    protected virtual void Upgrade()
    {
        SkillCtrl skillCtrl = GameManager.Instance.SkillCtrl;
        skillCtrl.SkillManager.SetActiveObj(transform.name);
        int levelCurrent = skillCtrl.BasicAttack.LevelCurrent;
        int levelMax = skillCtrl.BasicAttack.LevelMax;
        if (levelCurrent >= levelMax) return;
        levelCurrent++;
        GameManager.Instance.SkillCtrl.BasicAttack.SetLevel(levelCurrent);
        this.UpgradeIndex(skillCtrl, levelCurrent);
        this.GetNameSkillForPanel();
        this.uIButtonKey.CtrlHotKey.FinishEvent();
    }
    protected virtual void UpgradeIndex(SkillCtrl skillCtrl, int levelCurrent)
    {
        SkillsStat skillsIndex = skillCtrl.BasicAttack.SkillSo.listUpgrade[levelCurrent - 1];

        skillCtrl.BasicAttack.SetIndex(skillsIndex);
        this.LoadNoteSkill();

    }
    protected virtual void LoadNoteSkill()
    {
        BasicAttack basicAttack = GameManager.Instance.SkillCtrl.BasicAttack;
        int levelCurrent = basicAttack.LevelCurrent;
        int nextLevelIndex = levelCurrent;

        if (nextLevelIndex < basicAttack.SkillSo.listUpgrade.Count)
        {
            SkillsStat skillsIndex = basicAttack.SkillSo.listUpgrade[nextLevelIndex];
            this.tMPro.SetText(skillsIndex.noteSkill);
        }
        else
        {
            this.tMPro.SetText("Max level reached");
        }
    }
    protected override void Onclick()
    {
        this.Upgrade();
        Debug.Log("Upgraded");
    }
}
