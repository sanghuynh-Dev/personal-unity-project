using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterEyeCtrl : SkillsCtrl
{
    [SerializeField] protected MonsterEye monsterEye;
    public MonsterEye MonsterEye => monsterEye;
   
    [SerializeField] protected MonsterImpact monsterImpact;
    public MonsterImpact MonsterImpact => monsterImpact;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadMonsterEye();
        this.LoadMonsterImpact();
    }
    protected virtual void LoadMonsterEye()
    {
        if (this.monsterEye != null) return;
        this.monsterEye = transform.GetComponent<MonsterEye>();
        Debug.Log(transform.name + ": LoadMonsterEye", gameObject);
    }
   
    protected virtual void LoadMonsterImpact()
    {
        if (this.monsterImpact != null) return;
        this.monsterImpact = transform.GetComponentInChildren<MonsterImpact>();
        Debug.Log(transform.name + ": LoadMonsterImpact", gameObject);
    }
}
