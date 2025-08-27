using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicAttack : Skill_IndexCtrl
{
    [SerializeField] protected float countDown = 3f;

    protected override void Start()
    {
        base.Start();
        this.StatsOnStart();
    }

    protected override void LoadSkillSo()
    {
        if (this.skillSo != null) return;
        string resPath = ("BasicAttack/" + this.GetNameRes() + "_BasicAttack");
        this.skillSo = Resources.Load<SkillSo>(resPath);
        Debug.Log(transform.name + ": LoadSkillSo", gameObject);
    }

    public override string GetNameRes()
    {
        string name = PlayerHolder.Instance.nameChar;
        if (name == null) return null;
        return name;
    }

    public override void SetIndex(SkillsIndex skillsIndex)
    {
        this.countDownSkill = skillsIndex.speedlimit;
        this.damage = skillsIndex.damage;
    }

    public virtual void StatsOnStart()
    {
        this.levelCurrent = 1;
        this.countDownSkill = this.skillSo.listUpgrade[0].speedlimit;
        this.damage = this.skillSo.listUpgrade[0].damage;
        PushToPanelPermanent.Instance.ChangeIndex(transform.name);
    }
}
