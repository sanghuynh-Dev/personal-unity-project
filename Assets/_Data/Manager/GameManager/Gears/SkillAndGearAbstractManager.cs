using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillAndGearAbstractManager : MonoBehaviourCtrl
{
    [SerializeField] protected List<Transform> listSkills;
    public List<Transform> ListSkills => listSkills;
    public virtual bool IsMaxUpgrade(Transform obj)
    {
        foreach (Transform child in transform)
        {
            if (child.name != obj.name) continue;
            StatsAbstractCtrl statsAbstractCtrl = child.GetComponent<StatsAbstractCtrl>();
            return statsAbstractCtrl.IsMaxLevel();
        }
        return false;
    }

    public virtual (int level, Sprite sprite) GetSkillInfo(string nameSkill)
    {
        foreach (Transform child in transform)
        {
            if (child.name != nameSkill) continue;

            StatsAbstractCtrl statsAbstractCtrl = child.GetComponent<StatsAbstractCtrl>();
            if (statsAbstractCtrl == null) return (0, null);

            return (statsAbstractCtrl.LevelCurrent, statsAbstractCtrl.SkillSo?.image);
        }
        return (0, null);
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
    public virtual void SetActiveObj(string name)
    {
        foreach (Transform child in this.listSkills)
        {
            if (child.name == name) child.gameObject.SetActive(true);
        }
    }
    public virtual int GetLevel(string type, string nameObj)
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
    public virtual SkillsStat GetNextStat(int level, string nameObj)
    {
        StatsAbstractCtrl statsAbstractCtrl = this.GetStatsAbstractCtrl(nameObj);
        return statsAbstractCtrl.SkillSo.listUpgrade[level];
    }

    public virtual SkillAndGearAbstractManager GetSkillAndGearAbstractManager()
    {
        return this;
    }
}
