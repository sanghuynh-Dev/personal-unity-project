using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationManger : MonoBehaviourCtrl
{
    [SerializeField] protected Animator animator;
    public Animator Animator => animator;
    [SerializeField] protected BossCtrl bossCtrl;
    public BossCtrl BossCtrl => bossCtrl;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadBossCtrl();
        this.LoadAnimator();
    }

    protected virtual void LoadBossCtrl()
    {
        if (this.bossCtrl != null) return;
        this.bossCtrl = transform.parent.parent.GetComponent<BossCtrl>();
        Debug.Log(transform.name + ": LoadBossCtrl", gameObject);
    }
    protected virtual void LoadAnimator()
    {
        if (this.animator != null) return;
        this.animator = transform.GetComponent<Animator>();
        Debug.Log(transform.name + ": LoadAnimator", gameObject);
    }

    public virtual void CallAnimation(string name)
    {
        animator.SetTrigger(name);
    }

    protected virtual void CallAttack1()
    {
        this.bossCtrl.GolemSkillManager.SkillSummonMonster.UseSkill();
        this.bossCtrl.EnemyFollowPlayer.enabled = false;
        this.bossCtrl.EnemyPhysicCollider.OnOffCollider(false);
        this.animator.speed = 0f;
    }
    protected virtual void CallAttackGolemArmor1()
    {
        this.bossCtrl.GolemSkillManager.SummonStonePillar.UseSkill();
        this.OffComponent();
        this.animator.speed = 0f;
    }
    protected virtual void CallAttackGolemArmor2()
    {
        this.bossCtrl.GolemSkillManager.FireBullet.UseSkill();
        this.animator.speed = 0f;
    }
    protected virtual void CallAttack2()
    {
        this.bossCtrl.GolemSkillManager.SkillShockWave.Spawner();
    }

    protected virtual void CallUpgradeArmor()
    {
        this.CallAnimation("Upgrade");
    }

    protected virtual void ChangeAnimator()
    {
        string path = "Animations/EnemyController/" + transform.parent.parent.name + "ArmorAnimator";
        RuntimeAnimatorController controller = Resources.Load<RuntimeAnimatorController>(path);
        if (controller == null) return;
        this.animator.runtimeAnimatorController = controller;
        this.CallUpgradeArmor();
        this.bossCtrl.DamageReceiver.ReBorn();
    }
    protected virtual void OffComponent()
    {
        this.bossCtrl.EnemyFollowPlayer.enabled = false;
        this.bossCtrl.EnemyPhysicCollider.OnOffCollider(false);
    }
    protected virtual void OnComponent()
    {
        this.bossCtrl.EnemyFollowPlayer.enabled = true;
        this.bossCtrl.EnemyPhysicCollider.OnOffCollider(true);
        CameraSwitcher.Instance.ChangeTarget(20, 10);
    }

    protected virtual void CallCoolDownSkill()
    {
        this.bossCtrl.GolemSkillManager.EndSkill();
    }
    
    protected virtual void Phase2()
    {
        if (this.bossCtrl.GolemSkillManager.phaseCurrent >= 2) return;
        this.bossCtrl.GolemSkillManager.phaseCurrent++;
    }
}
