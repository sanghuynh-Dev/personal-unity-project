using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExperienceOrbsCtrl : ItemSOCtrl
{
    [SerializeField] protected ExperienceDespawn experienceDespawn;
    public ExperienceDespawn ExperienceDespawn => experienceDespawn;
    [SerializeField] protected ExperienceSpawnPos experienceSpawnPos;
    public ExperienceSpawnPos ExperienceSpawnPos => experienceSpawnPos;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadExperienceDespawn();
        this.LoadExperienceSpawnPos();
    }

    protected virtual void LoadExperienceSpawnPos()
    {
        if (this.experienceSpawnPos != null) return;
        this.experienceSpawnPos = transform.GetComponentInChildren<ExperienceSpawnPos>();
        Debug.Log(transform.name + ": LoadExperienceSpawnPos", gameObject);
    }
    protected virtual void LoadExperienceDespawn()
    {
        if (this.experienceDespawn != null) return;
        this.experienceDespawn = transform.GetComponentInChildren<ExperienceDespawn>();
        Debug.Log(transform.name + ": LoadExperienceDespawn", gameObject);
    }
}
