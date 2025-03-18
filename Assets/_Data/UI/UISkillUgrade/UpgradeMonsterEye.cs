using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeMonsterEye : UpgradeButtonBase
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
        int levelCurrent = skillCtrl.MonsterEye.LevelCurrent;
        int levelMax = skillCtrl.MonsterEye.LevelMax;
        if (levelCurrent >= levelMax) return;
        levelCurrent++;
        GameManager.Instance.SkillCtrl.MonsterEye.SetLevel(levelCurrent);
        this.UpgradeIndex(skillCtrl, levelCurrent);
        this.GetNameSkillForPanel();
        this.uIButtonKey.CtrlHotKey.FinishEvent();
    }
    protected virtual void UpgradeIndex(SkillCtrl skillCtrl, int levelCurrent)
    {
        //SkillCtrl skillCtrl = GameManager.Instance.SkillCtrl;
        //int levelCurrent = skillCtrl.MonsterEye.LevelCurrent;
        SkillsIndex skillsIndex = skillCtrl.MonsterEye.SkillSo.listUpgrade[levelCurrent - 1];

        skillCtrl.MonsterEye.SetIndex(skillsIndex);
        this.LoadNoteSkill();

    }
    protected virtual void LoadNoteSkill()
    {
        MonsterEye monsterEye = GameManager.Instance.SkillCtrl.MonsterEye;
        int levelCurrent = monsterEye.LevelCurrent;
        int nextLevelIndex = levelCurrent;

        if (nextLevelIndex < monsterEye.SkillSo.listUpgrade.Count)
        {
            SkillsIndex skillsIndex = monsterEye.SkillSo.listUpgrade[nextLevelIndex];
            this.tMPro.SetText(skillsIndex.noteSkill);
        }
        else
        {
            this.tMPro.SetText("Max level reached");
        }
    }
}
