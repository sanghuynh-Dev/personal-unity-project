using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected BulletPiercing bulletPiercing;
    public BulletPiercing BulletPiercing => bulletPiercing;
    [SerializeField] protected MagicBook magicBook;
    public MagicBook MagicBook => magicBook;
    [SerializeField] protected ArrowOfJudgement arrowOfJudgement;
    public ArrowOfJudgement ArrowOfJudgement => arrowOfJudgement;
    [SerializeField] protected MonsterEye monsterEye;
    public MonsterEye MonsterEye => monsterEye;
    [SerializeField] protected JadeStaff jadeStaff;
    public JadeStaff JadeStaff => jadeStaff;
    [SerializeField] protected BasicAttack basicAttack;
    public BasicAttack BasicAttack => basicAttack;
    [SerializeField] protected SkillManager skillManager;
    public SkillManager SkillManager => skillManager;

    protected override void OnEnable()
    {
        base.OnEnable();
        this.LoadMagicBook();
        this.LoadArrowOfJudgement();
        this.LoadMonsterEye();
        this.LoadJadeStaff();
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadMonsterEye();
        this.LoadBulletPiercing();
        this.LoadSkillManager();
        this.LoadJadeStaff();
        this.LoadBasicAttack();
    }
    protected virtual void LoadBasicAttack()
    {
        if (this.basicAttack != null) return;
        this.basicAttack = transform.GetComponentInChildren<BasicAttack>();
        Debug.Log(transform.name + ": LoadBasicAttack", gameObject);
    }
    protected virtual void LoadSkillManager()
    {
        if (this.skillManager != null) return;
        this.skillManager = transform.GetComponentInChildren<SkillManager>();
        Debug.Log(transform.name + ": LoadSkillManager", gameObject);
    }
    protected virtual void LoadJadeStaff()
    {
        if (this.jadeStaff != null) return;
        this.jadeStaff = transform.GetComponentInChildren<JadeStaff>();
        Debug.Log(transform.name + ": LoadJadeStaff", gameObject);
    }
    protected virtual void LoadMagicBook()
    {
        if (this.magicBook != null) return;
        this.magicBook = transform.GetComponentInChildren<MagicBook>();
        Debug.Log(transform.name + ": LoadMagicBook", gameObject);
    }
    protected virtual void LoadArrowOfJudgement()
    {
        if (this.arrowOfJudgement != null) return;
        this.arrowOfJudgement = transform.GetComponentInChildren<ArrowOfJudgement>();
        Debug.Log(transform.name + ": LoadArrowOfJudgement", gameObject);
    }
    protected virtual void LoadBulletPiercing()
    {
        if (this.bulletPiercing != null) return;
        this.bulletPiercing = transform.GetComponentInChildren<BulletPiercing>();
        Debug.Log(transform.name + ": LoadBulletPiercing", gameObject);
    }

    protected virtual void LoadMonsterEye()
    {
        if (this.monsterEye != null) return;
        this.monsterEye = transform.GetComponentInChildren<MonsterEye>();
        Debug.Log(transform.name + ": LoadMonsterEye", gameObject);
    }

    public virtual bool IsMaxUpgrade(Transform obj)
    {
        foreach(Transform child in transform)
        {
            if (child.name != obj.name) continue;
            Skill_IndexCtrl skill_IndexCtrl = child.GetComponent<Skill_IndexCtrl>();
            return skill_IndexCtrl.IsMaxLevel();
        }
        return false;
    }
}
