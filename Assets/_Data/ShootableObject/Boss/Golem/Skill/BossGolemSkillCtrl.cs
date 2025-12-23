using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossGolemSkillCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected SkillSummonMonster skillSummonMonster;
    public SkillSummonMonster SkillSummonMonster => skillSummonMonster;
    [SerializeField] protected SkillShockWave skillShockWave;
    public SkillShockWave SkillShockWave => skillShockWave;
    [SerializeField] protected SummonStonePillar summonStonePillar;
    public SummonStonePillar SummonStonePillar => summonStonePillar;
    [SerializeField] protected FireBullet fireBullet;
    public FireBullet FireBullet => fireBullet;
    [SerializeField] protected BossCtrl bossCtrl;
    public BossCtrl BossCtrl => bossCtrl;
    protected override void OnEnable()
    {
        base.OnEnable();
        this.LoadComponents();
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSkillSummonMonster();
        this.LoadSkillShockWave();
        this.LoadSummonStonePillar();
        this.LoadBossCtrl();
        this.LoadFireBullet();

    }
    protected virtual void LoadBossCtrl()
    {
        if (this.bossCtrl != null) return;
        this.bossCtrl = transform.parent.GetComponent<BossCtrl>();
        Debug.Log(transform.name + ": LoadBossCtrl", gameObject);
    }
    protected virtual void LoadFireBullet()
    {
        if (this.fireBullet != null) return;
        this.fireBullet = transform.GetComponentInChildren<FireBullet>();
        Debug.Log(transform.name + ": LoadFireBullet", gameObject);
    }
    protected virtual void LoadSummonStonePillar()
    {
        if (this.summonStonePillar != null) return;
        this.summonStonePillar = transform.GetComponentInChildren<SummonStonePillar>();
        Debug.Log(transform.name + ": LoadSummonStonePillar", gameObject);
    }
    protected virtual void LoadSkillSummonMonster()
    {
        if (this.skillSummonMonster != null) return;
        this.skillSummonMonster = transform.GetComponentInChildren<SkillSummonMonster>();
        Debug.Log(transform.name + ": LoadSkillSummonMonster", gameObject);
    }
    protected virtual void LoadSkillShockWave()
    {
        if (this.skillShockWave != null) return;
        this.skillShockWave = transform.GetComponentInChildren<SkillShockWave>();
        Debug.Log(transform.name + ": LoadSkillShockWave", gameObject);
    }
}
