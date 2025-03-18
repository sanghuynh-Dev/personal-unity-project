using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeMagicBook : UpgradeButtonBase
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
        int levelCurrent = skillCtrl.MagicBook.LevelCurrent;
        int levelMax = skillCtrl.MagicBook.LevelMax;
        if (levelCurrent >= levelMax) return;
        levelCurrent++;
        GameManager.Instance.SkillCtrl.MagicBook.SetLevel(levelCurrent);
        this.UpgradeIndex(skillCtrl, levelCurrent);
        this.GetNameSkillForPanel();
        this.uIButtonKey.CtrlHotKey.FinishEvent();
    }
    protected virtual void UpgradeIndex(SkillCtrl skillCtrl, int levelCurrent)
    {
        //SkillCtrl skillCtrl = GameManager.Instance.SkillCtrl;
        //int levelCurrent = skillCtrl.MagicBook.LevelCurrent;
        SkillsIndex skillsIndex = skillCtrl.MagicBook.SkillSo.listUpgrade[levelCurrent - 1];

        skillCtrl.MagicBook.SetIndex(skillsIndex);
        this.LoadNoteSkill();

    }
    protected virtual void LoadNoteSkill()
    {
        MagicBook magicBook = GameManager.Instance.SkillCtrl.MagicBook;
        int levelCurrent = magicBook.LevelCurrent;
        int nextLevelIndex = levelCurrent;

        if (nextLevelIndex < magicBook.SkillSo.listUpgrade.Count)
        {
            SkillsIndex skillsIndex = magicBook.SkillSo.listUpgrade[nextLevelIndex];
            this.tMPro.SetText(skillsIndex.noteSkill);
        }
        else
        {
            this.tMPro.SetText("Max level reached");
        }
    }
}
