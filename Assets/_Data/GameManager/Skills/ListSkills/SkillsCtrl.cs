using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillsCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected CharCtrl charCtrl;
    public CharCtrl CharCtrl => charCtrl;
    [SerializeField] protected SkillDamageSender skillDamageSender;
    public SkillDamageSender SkillDamageSender => skillDamageSender;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCharCtrl();
        this.LoadSkillDamageSender();

    }
    protected virtual void LoadCharCtrl()
    {
        if (this.charCtrl != null) return;
        this.charCtrl = GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<CharCtrl>();
        Debug.Log(transform.name + ": LoadCharCtrl", gameObject);
    }
    protected virtual void LoadSkillDamageSender()
    {
        if (this.skillDamageSender != null) return;
        this.skillDamageSender = transform.GetComponentInChildren<SkillDamageSender>();
        Debug.Log(transform.name + ": LoadSkillDamageSender", gameObject);
    }
}
