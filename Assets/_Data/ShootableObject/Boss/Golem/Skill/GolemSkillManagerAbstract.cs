using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GolemSkillManagerAbstract : MonoBehaviourCtrl
{
    [SerializeField] protected GolemSkillManager golemSkillManager;
    public GolemSkillManager GolemSkillManager => golemSkillManager;
    public int phase;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadGolemSkillManager();
    }

    protected virtual void LoadGolemSkillManager()
    {
        if (this.golemSkillManager != null) return;
        this.golemSkillManager = transform.parent.GetComponent<GolemSkillManager>();
        Debug.Log(transform.name + ": LoadGolemSkillManager", gameObject);
    }
}
