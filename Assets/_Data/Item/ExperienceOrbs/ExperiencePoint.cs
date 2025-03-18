using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExperiencePoint : MonoBehaviourCtrl
{
    [SerializeField] protected ExperienceOrbsCtrl experienceOrbsCtrl;
    public ExperienceOrbsCtrl ExperienceOrbsCtrl => experienceOrbsCtrl;

    protected override void LoadComponent()
    {
        base.LoadComponent();
        this.LoadExperienceOrbsCtrl();
    }

    protected virtual void LoadExperienceOrbsCtrl()
    {
        if (this.experienceOrbsCtrl != null) return;
        this.experienceOrbsCtrl = transform.parent.GetComponent<ExperienceOrbsCtrl>();
        Debug.Log(transform.name + "LoadExperienceOrbsCtrl", gameObject);
    }

    public virtual void EXPAdd()
    {
        float pointEXP = experienceOrbsCtrl.ItemSo.ExperienceNumber;
        GameManager.Instance.Level.GainExperience(pointEXP);
        ItemSpawner.Instance.Despawn(transform.parent);
    }
}
