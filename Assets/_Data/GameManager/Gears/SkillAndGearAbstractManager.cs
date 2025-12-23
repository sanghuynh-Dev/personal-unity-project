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
}
