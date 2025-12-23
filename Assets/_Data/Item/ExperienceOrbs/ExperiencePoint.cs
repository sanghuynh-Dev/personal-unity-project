using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExperiencePoint : MonoBehaviourCtrl
{
    [SerializeField] protected ExperienceOrbsCtrl experienceOrbsCtrl;
    public ExperienceOrbsCtrl ExperienceOrbsCtrl => experienceOrbsCtrl;
    [SerializeField] protected int typeExp;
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

    public virtual void IncreaseEXP()
    {
        ExperienceSo experienceSo = this.GetTypeEXP();
        float pointEXP = experienceSo.experienceNumber;
        GameManager.Instance.Level.GainExperience(pointEXP);
        this.experienceOrbsCtrl.HandleComponent(false);
        this.experienceOrbsCtrl.ItemDespawn.Despawn();
    }

    public virtual void LoadTypeEXP(int type)
    {
        this.typeExp = type;
        ExperienceSo experienceSo = this.GetTypeEXP();
        this.experienceOrbsCtrl.ExperienceModel.ChangeModel(experienceSo.sprite);
    }

    protected virtual ExperienceSo GetTypeEXP()
    {
        ItemSo itemSo = this.experienceOrbsCtrl.BaseSO as ItemSo;
        foreach (ExperienceSo EXP in itemSo.listTypes)
        {
            if (EXP.type != this.typeExp) continue;
            return EXP;
        }
        return null;
    }
}
