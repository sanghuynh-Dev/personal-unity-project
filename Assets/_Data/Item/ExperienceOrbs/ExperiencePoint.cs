using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExperiencePoint : EventItemPickUp
{
    [SerializeField] protected ExperienceOrbsCtrl experienceOrbsCtrl;
    public ExperienceOrbsCtrl ExperienceOrbsCtrl => experienceOrbsCtrl;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadExperienceOrbsCtrl();
    }

    protected virtual void LoadExperienceOrbsCtrl()
    {
        if (this.experienceOrbsCtrl != null) return;
        this.experienceOrbsCtrl = transform.parent.GetComponent<ExperienceOrbsCtrl>();
        Debug.Log(transform.name + ": LoadExperienceOrbsCtrl", gameObject);
    }

public override void EventPickUp()
    {
        float pointEXP = itemSOCtrl.ItemSo.ExperienceNumber;
        GameManager.Instance.Level.GainExperience(pointEXP);
        this.experienceOrbsCtrl.ExperienceDespawn.Despawn();
    }
}
