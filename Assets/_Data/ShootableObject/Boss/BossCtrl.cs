using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossCtrl : EnemyCtrl
{
    [Header("Boss Ctrl")]
    [SerializeField] protected AnimationManger animatonManger;
    public AnimationManger AnimatonManger => animatonManger;
    [SerializeField] protected GolemSkillManager golemSkillManager;
    public GolemSkillManager GolemSkillManager => golemSkillManager;
    protected override void OnEnable()
    {
        base.OnEnable();
        this.SetTargetVirtualCam();
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadAnimatonManger();
        this.LoadGolemSkillManager();
    }
    protected virtual void LoadGolemSkillManager()
    {
        if (this.golemSkillManager != null) return;
        this.golemSkillManager = transform.GetComponentInChildren<GolemSkillManager>();
        Debug.Log(transform.name + ": LoadGolemSkillManager", gameObject);
    }
    protected virtual void LoadAnimatonManger()
    {
        if (this.animatonManger != null) return;
        this.animatonManger = transform.GetComponentInChildren<AnimationManger>();
        Debug.Log(transform.name + ": LoadAnimatonManger", gameObject);
    }
    protected virtual void SetTargetVirtualCam()
    {
        CameraSwitcher.Instance.VirtualCamEnemy.SetTarget(transform);
        CameraSwitcher.Instance.CoroutineFocusOnEnemy();
    }
    protected override string GetObjectByString()
    {
        return TypeCode.Boss.ToString();
    }
}
