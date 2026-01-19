using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skill_IndexCtrl : StatsAbstractCtrl
{
    protected override void LoadSkillSo()
    {
        if (this.skillSo != null) return;
        string resPath = ("Skills/" + this.GetNameRes());
        this.skillSo = Resources.Load<SkillSo>(resPath);
        Debug.Log(transform.name + ": LoadSkillSo", gameObject);
    }
    protected override string GetNameRes()
    {
        return transform.name;
    }
}
