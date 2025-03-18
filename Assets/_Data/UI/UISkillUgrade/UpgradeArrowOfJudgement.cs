using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeArrowOfJudgement : UpgradeButtonBase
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
        int levelCurrent = skillCtrl.ArrowOfJudgement.LevelCurrent;
        int levelMax = skillCtrl.ArrowOfJudgement.LevelMax;
        if (levelCurrent >= levelMax) return;
        levelCurrent++;
        GameManager.Instance.SkillCtrl.ArrowOfJudgement.SetLevel(levelCurrent);
        this.UpgradeIndex(skillCtrl, levelCurrent);
        this.GetNameSkillForPanel();
        this.uIButtonKey.CtrlHotKey.FinishEvent();
    }
    protected virtual void UpgradeIndex(SkillCtrl skillCtrl, int levelCurrent)
    {
        //SkillCtrl skillCtrl = GameManager.Instance.SkillCtrl;
        //int levelCurrent = skillCtrl.ArrowOfJudgement.LevelCurrent;
        SkillsIndex skillsIndex = skillCtrl.ArrowOfJudgement.SkillSo.listUpgrade[levelCurrent - 1];

        skillCtrl.ArrowOfJudgement.SetIndex(skillsIndex);
        this.LoadNoteSkill();

    }
    protected virtual void LoadNoteSkill()
    {
        ArrowOfJudgement arrowOfJudgement = GameManager.Instance.SkillCtrl.ArrowOfJudgement;
        int levelCurrent = arrowOfJudgement.LevelCurrent;
        int nextLevelIndex = levelCurrent;

        if (nextLevelIndex < arrowOfJudgement.SkillSo.listUpgrade.Count)
        {
            SkillsIndex skillsIndex = arrowOfJudgement.SkillSo.listUpgrade[nextLevelIndex];
            this.tMPro.SetText(skillsIndex.noteSkill);
        }
        else
        {
            this.tMPro.SetText("Max level reached");
        }
    }
}
