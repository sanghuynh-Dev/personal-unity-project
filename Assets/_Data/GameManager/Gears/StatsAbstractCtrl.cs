using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class StatsAbstractCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected SkillSo skillSo;
    public SkillSo SkillSo => skillSo;
    [SerializeField] protected int levelCurrent = 0;
    public int LevelCurrent => levelCurrent;
    [SerializeField] protected int levelMax = 5;
    public int LevelMax => levelMax;
    [SerializeField] protected float damage = 0;
    public int objNumber;
    public float Damage => damage;
    public float countDownSkill = 6f;
    [SerializeField] protected float timer = 0;
    [SerializeField] protected bool isReady;
    [SerializeField] protected bool isMaxLevel;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSkillSo();
        this.LoadLevelMax();
    }
    public virtual bool IsMaxLevel()
    {
        return this.isMaxLevel = this.levelCurrent >= this.levelMax;
    }

    protected virtual void LoadLevelMax()
    {
        this.levelMax = this.skillSo.levelMax;
    }
    public virtual void SkillLevelUp()
    {
        this.levelCurrent += 1;
    }
    public virtual void SetLevel(int levelCurrent)
    {
        this.levelCurrent = levelCurrent;
    }
    public virtual void SetIndex(SkillsStat skillsIndex)
    {
        this.objNumber = skillsIndex.objNumber;
        this.damage = skillsIndex.damage;
        this.countDownSkill = skillsIndex.speedlimit;
    }
    protected virtual string GetNameRes() { return null; }
    protected abstract void LoadSkillSo();
}
