using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeBulletPiercing : UpgradeButtonBase
{
    protected override void OnEnable()
    {
        base.OnEnable();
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
        int levelCurrent = skillCtrl.BulletPiercing.LevelCurrent;
        int levelMax = skillCtrl.BulletPiercing.LevelMax;
        if (levelCurrent >= levelMax) return;
        levelCurrent++;
        GameManager.Instance.SkillCtrl.BulletPiercing.SetLevel(levelCurrent);
        this.UpgradeIndex(skillCtrl, levelCurrent);
        this.GetNameSkillForPanel();
        this.uIButtonKey.CtrlHotKey.FinishEvent();
    }

    protected virtual void UpgradeIndex(SkillCtrl skillCtrl, int levelCurrent)
    {
        SkillsIndex skillsIndex = skillCtrl.BulletPiercing.SkillSo.listUpgrade[levelCurrent - 1];

        skillCtrl.BulletPiercing.SetIndex(skillsIndex);
        this.LoadNoteSkill(skillCtrl, levelCurrent);
    }

    protected virtual void LoadNoteSkill(SkillCtrl skillCtrl, int levelCurrent)
    {
        int nextLevelIndex = levelCurrent;

        if (nextLevelIndex < skillCtrl.BulletPiercing.SkillSo.listUpgrade.Count)
        {
            SkillsIndex skillsIndex = skillCtrl.BulletPiercing.SkillSo.listUpgrade[nextLevelIndex];
            this.tMPro.SetText(skillsIndex.noteSkill); 
        }
        else
        {
            this.tMPro.SetText("Max level reached");
        }
    }
}
