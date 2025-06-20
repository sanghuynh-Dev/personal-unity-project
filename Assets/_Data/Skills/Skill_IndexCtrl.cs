using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Skill_IndexCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected SkillSo skillSo;
    public SkillSo SkillSo => skillSo;
    [SerializeField] protected int levelCurrent = 0;
    public int LevelCurrent => levelCurrent;
    [SerializeField] protected int levelMax = 5;
    public int LevelMax => levelMax;
    [SerializeField] protected float damage = 0;
    public float Damage => damage;
    [SerializeField] protected float countDownSkill = 6f;
    [SerializeField] protected float timer = 0;
    [SerializeField] protected bool isReady;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSkillSo();
    }
    protected virtual void LoadSkillSo()
    {
        if (this.skillSo != null) return;
        string resPath = ("Skills/" + this.GetNameRes());
        this.skillSo = Resources.Load<SkillSo>(resPath);
        Debug.Log(transform.name + ": LoadSkillSo", gameObject);
    }

    public virtual bool IsMaxLevel()
    {
        return this.levelCurrent >= this.levelMax;
    }

    public virtual void SkillLevelUp()
    {
        this.levelCurrent++;
    }
    public virtual void SetLevel(int levelCurrent)
    {
        this.levelCurrent = levelCurrent;
    }

    public abstract string GetNameRes();
    public abstract void SetIndex(SkillsIndex skillsIndex);
}
