using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExperienceDespawn : MonoBehaviourCtrl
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

    public virtual void Despawn()
    {
        ItemSpawner.Instance.Despawn(transform.parent);
        this.experienceOrbsCtrl.ExperienceSpawnPos.canMove();
    }
}
