using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GearManager : SkillAndGearAbstractManager
{
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadListGears();
    }

    protected virtual void LoadListGears()
    {
        if (this.listSkills.Count > 0) return;
        foreach (Transform child in transform)
        {
            this.listSkills.Add(child);
            child.gameObject.SetActive(false);
        }
    }
    public virtual void SetActiveObj(string name)
    {
        foreach (Transform child in this.listSkills)
        {
            if (child.name == name) child.gameObject.SetActive(true);
        }
    }
    protected virtual StatsAbstractCtrl GetStatsAbstractCtrl(string nameObj)
    {
        foreach (Transform child in this.listSkills)
        {
            if (child.name != nameObj) continue;
            StatsAbstractCtrl statsAbstractCtrl = child.GetComponent<StatsAbstractCtrl>();
            return statsAbstractCtrl;
        }
        return null;
    }
    public virtual int GetLevel(string type,string nameObj)
    {
        StatsAbstractCtrl statsAbstractCtrl = this.GetStatsAbstractCtrl(nameObj);
        if (type == "LevelCurrent") return statsAbstractCtrl.LevelCurrent;
        else return statsAbstractCtrl.LevelMax;
    }
    public virtual void SetLevels(int level, string nameObj)
    {
        StatsAbstractCtrl statsAbstractCtrl = this.GetStatsAbstractCtrl(nameObj);
        statsAbstractCtrl.SetLevel(level);
    }
    public virtual SkillsStat GetSkillsStat(int level, string nameObj)
    {
        StatsAbstractCtrl statsAbstractCtrl = this.GetStatsAbstractCtrl(nameObj);
        return statsAbstractCtrl.SkillSo.listUpgrade[level - 1];
    }
    public virtual void SetIndex(SkillsStat skillsStat, string nameObj)
    {
        StatsAbstractCtrl statsAbstractCtrl = this.GetStatsAbstractCtrl(nameObj);
        statsAbstractCtrl.SetIndex(skillsStat);
    }
    public virtual int GetListUpgradeCount(string nameObj)
    {
        StatsAbstractCtrl statsAbstractCtrl = this.GetStatsAbstractCtrl(nameObj);
        return statsAbstractCtrl.SkillSo.listUpgrade.Count;
    }
    public virtual SkillsStat GetNextStat(int level,string nameObj)
    {
        StatsAbstractCtrl statsAbstractCtrl = this.GetStatsAbstractCtrl(nameObj);
        return statsAbstractCtrl.SkillSo.listUpgrade[level];
    }
}
