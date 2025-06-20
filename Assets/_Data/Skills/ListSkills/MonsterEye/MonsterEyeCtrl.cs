using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterEyeCtrl : SkillCtrlAbstract
{
    [SerializeField] protected MonsterEye monsterEye;
    public MonsterEye MonsterEye => monsterEye;
    [SerializeField] protected MonsterEyeDamageSender monsterEyeDamageSender;
    public MonsterEyeDamageSender MonsterEyeDamageSender => monsterEyeDamageSender;
    [SerializeField] protected MonsterImpact monsterImpact;
    public MonsterImpact MonsterImpact => monsterImpact;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadMonsterEye();
        this.LoadMonsterEyeDamageSender();
        this.LoadMonsterImpact();
    }
    protected virtual void LoadMonsterEye()
    {
        if (this.monsterEye != null) return;
        this.monsterEye = transform.GetComponent<MonsterEye>();
        Debug.Log(transform.name + ": LoadMonsterEye", gameObject);
    }

    protected virtual void LoadMonsterEyeDamageSender()
    {
        if (this.monsterEyeDamageSender != null) return;
        this.monsterEyeDamageSender = transform.GetComponentInChildren<MonsterEyeDamageSender>();
        Debug.Log(transform.name + ": LoadMonsterEyeDamageSender", gameObject);
    }
    protected virtual void LoadMonsterImpact()
    {
        if (this.monsterImpact != null) return;
        this.monsterImpact = transform.GetComponentInChildren<MonsterImpact>();
        Debug.Log(transform.name + ": LoadMonsterImpact", gameObject);
    }
}
