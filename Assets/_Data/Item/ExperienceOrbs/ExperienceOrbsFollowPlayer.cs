using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExperienceOrbsFollowPlayer : ItemFollowPlayer
{
    [SerializeField] protected ExperienceOrbsCtrl experienceOrbsCtrl;
    public ExperienceOrbsCtrl ExperienceOrbsCtrl => experienceOrbsCtrl;
    protected override void OnEnable()
    {
        base.OnEnable();
        this.alreadyAdded = false;
    }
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

    protected override void Event()
    {
        this.experienceOrbsCtrl.ExperiencePoint.IncreaseEXP();
    }
}
