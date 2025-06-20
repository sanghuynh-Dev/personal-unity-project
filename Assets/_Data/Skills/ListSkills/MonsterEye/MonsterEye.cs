using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterEye : Skill_IndexCtrl
{
    [Header("MonsterEye")]
    [SerializeField] protected MonsterEyeCtrl monsterEyeCtrl;
    public MonsterEyeCtrl MonsterEyeCtrl => monsterEyeCtrl;
    protected override void Start()
    {
        base.Start();
        gameObject.SetActive(false);
    }

    protected virtual void Update()
    {
        this.TimeDuration();
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadMonsterEyeCtrl();
    }
    protected virtual void LoadMonsterEyeCtrl()
    {
        if (this.monsterEyeCtrl != null) return;
        this.monsterEyeCtrl = transform.GetComponent<MonsterEyeCtrl>();
        Debug.Log(transform.name + ": LoadMonsterEyeCtrl", gameObject);
    }
    protected virtual void TimeDuration()
    {
        this.timer += Time.deltaTime;
        if (this.timer < this.countDownSkill) return;
        this.monsterEyeCtrl.MonsterImpact.SetActiveCollider();
        this.timer = 0f;
    }
   
    public override string GetNameRes()
    {
        return transform.name;
    }

    public override void SetIndex(SkillsIndex skillsIndex)
    {
        this.damage = skillsIndex.damage;
        this.countDownSkill = skillsIndex.speedlimit;
        this.transform.localScale = skillsIndex.scaleSkills;
    }
}
