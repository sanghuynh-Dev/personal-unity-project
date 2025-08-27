using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlashCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected CharCtrl charCtrl;
    public CharCtrl CharCtrl => charCtrl;
    [SerializeField] protected SlashDespawn slashDespawn;
    public SlashDespawn SlashDespawn => slashDespawn;
    [SerializeField] protected SlashDamageSender slashDamageSender;
    public SlashDamageSender SlashDamageSender => slashDamageSender;
    [SerializeField] protected SkillSo skillSO;
    public SkillSo SkillSo => skillSO;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCharCtrl();
        this.LoadSlashDespawn();
        this.LoadSlashDamageSender();
        this.LoadSkillSo();
    }
    protected virtual void LoadSkillSo()
    {
        if (this.skillSO != null) return;
        string resPath = "BasicAttack/" + transform.name + "_Attack";
        this.skillSO = Resources.Load<SkillSo>(resPath);
        Debug.Log(transform.name + ": LoadSkillSo", gameObject);
    }
    protected virtual void LoadCharCtrl()
    {
        if (this.charCtrl != null) return;
        this.charCtrl = GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<CharCtrl>();
        Debug.Log(transform.name + ": LoadCharCtrl", gameObject);
    }
    protected virtual void LoadSlashDespawn()
    {
        if (this.slashDespawn != null) return;
        this.slashDespawn = transform.GetComponentInChildren<SlashDespawn>();
        Debug.Log(transform.name + ": LoadSlashDespawn", gameObject);
    }
    protected virtual void LoadSlashDamageSender()
    {
        if (this.slashDamageSender != null) return;
        this.slashDamageSender = transform.GetComponentInChildren<SlashDamageSender>();
        Debug.Log(transform.name + ": LoadSlashDamageSender", gameObject);
    }
}
