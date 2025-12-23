using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExperienceOrbsCtrl : ItemSOCtrl
{
    [SerializeField] protected ExperiencePoint experiencePoint;
    public ExperiencePoint ExperiencePoint => experiencePoint;
    [SerializeField] protected ExperienceModel experienceModel;
    public ExperienceModel ExperienceModel => experienceModel;
   
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadExperiencePoint();
        this.LoadExperienceModel();
    }
    protected virtual void LoadExperienceModel()
    {
        if (this.experienceModel != null) return;
        this.experienceModel = transform.GetComponentInChildren<ExperienceModel>();
        Debug.Log(transform.name + ": LoadExperienceModel", gameObject);
    }
    protected virtual void LoadExperiencePoint()
    {
        if (this.experiencePoint != null) return;
        this.experiencePoint = transform.GetComponentInChildren<ExperiencePoint>();
        Debug.Log(transform.name + ": LoadExperiencePoint", gameObject);
    }
}
