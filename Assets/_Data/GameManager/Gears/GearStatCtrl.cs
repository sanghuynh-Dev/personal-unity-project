using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GearStatCtrl : StatsAbstractCtrl
{
    [SerializeField] protected GearCtrl gearCtrl;
    public GearCtrl GearCtrl => gearCtrl;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadGearCtrl();
    }
    protected virtual void LoadGearCtrl()
    {
        if (this.gearCtrl != null) return;
        this.gearCtrl = transform.parent.GetComponent<GearCtrl>();
        Debug.Log(transform.name + ": LoadGearCtrl", gameObject);
    }
    protected override void LoadSkillSo()
    {
        if (this.skillSo != null) return;
        string resPath = ("Gears/" + this.GetNameRes());
        this.skillSo = Resources.Load<SkillSo>(resPath);
        Debug.Log(transform.name + ": LoadSkillSo", gameObject);
    }
    protected override string GetNameRes()
    {
        return transform.name;
    }
}
