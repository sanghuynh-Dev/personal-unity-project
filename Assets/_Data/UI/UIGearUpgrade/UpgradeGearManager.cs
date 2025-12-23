using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeGearManager : UpgradeButtonBase
{
    protected override void Start()
    {
        base.Start();
        this.LoadNoteStart();
    }
    protected virtual void Upgrade(string name)
    {
        GearCtrl gearCtrl = GameManager.Instance.GearCtrl;
        gearCtrl.GearManager.SetActiveObj(transform.name);
        int levelCurrent = gearCtrl.GearManager.GetLevel("LevelCurrent", name);
        int levelMax = gearCtrl.GearManager.GetLevel("LevelMax", name);
        if (levelCurrent >= levelMax) return;
        levelCurrent++;
        gearCtrl.GearManager.SetLevels(levelCurrent, name);
        this.UpgradeIndex(gearCtrl, levelCurrent, name);
        this.GetNameSkillForPanel();
        this.uIButtonKey.CtrlHotKey.FinishEvent();
    }
    protected virtual void UpgradeIndex(GearCtrl gearCtrl, int levelCurrent, string name)
    {
        SkillsStat skillsStat = gearCtrl.GearManager.GetSkillsStat(levelCurrent, name);

        gearCtrl.GearManager.SetIndex(skillsStat, name);
        this.LoadNoteSkill(gearCtrl, levelCurrent, name);

    }
    protected virtual void LoadNoteSkill(GearCtrl gearCtrl, int levelCurrent, string name)
    {
        int nextLevelIndex = levelCurrent;

        if (nextLevelIndex < gearCtrl.GearManager.GetListUpgradeCount(name))
        {
            SkillsStat skillsStat = gearCtrl.GearManager.GetNextStat(nextLevelIndex, name);
            this.tMPro.SetText(skillsStat.noteSkill);
        }
        else
        {
            this.tMPro.SetText("Max level reached");
        }
    }
    protected virtual void LoadNoteStart()
    {
        GearCtrl gearCtrl = GameManager.Instance.GearCtrl;
        int levelCurrent = gearCtrl.GearManager.GetLevel("LevelCurrent", transform.name);
        this.LoadNoteSkill(gearCtrl, levelCurrent, transform.name);
    }
    protected override void Onclick()
    {
        this.Upgrade(transform.name);
        Debug.Log("Upgraded");
    }
}
