using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicAttack : Skill_IndexCtrl
{
    [SerializeField] protected float countDown = 3f;
    public SkillCode skillCode;
    protected override void Start()
    {
        base.Start();
        this.StatsOnStart();
    }

    protected override void LoadSkillSo()
    {
        if (this.skillSo != null) return;
        string resPath = ("BasicAttack/" + this.GetNameRes() + "_BasicAttack");
        if (resPath == null) return;
        this.skillSo = Resources.Load<SkillSo>(resPath);
        Debug.Log(transform.name + ": LoadSkillSo", gameObject);
    }

    protected override string GetNameRes()
    {
        string name = PlayerHolder.Instance.nameChar;
        if (name == null) return null;
        return name;
    }

    protected override void LoadLevelMax()
    {
        return;
    }
    public override void SetIndex(SkillsStat skillsIndex)
    {
        this.countDownSkill = skillsIndex.speedlimit;
        this.damage = skillsIndex.damage;
    }

    public virtual void StatsOnStart()
    {

        this.levelCurrent = 1;
        this.countDownSkill = this.skillSo.listUpgrade[0].speedlimit;
        this.damage = this.skillSo.listUpgrade[0].damage;
        Transform prefabButton = UIButtonSkillSpawner.Instance.GetSkill(transform.name);
        PermanentSkillPanelCtrl.Instance.CheckSkillAndChangeStat(prefabButton, skillCode);
    }
}
