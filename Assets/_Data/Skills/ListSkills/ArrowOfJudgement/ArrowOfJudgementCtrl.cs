using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowOfJudgementCtrl : SkillCtrlAbstract
{
    [SerializeField] protected ObjLookAtEnemy objLookAtEnemy;
    public ObjLookAtEnemy ObjLookAtEnemy => objLookAtEnemy;

    [SerializeField] protected ArrowOfJudgementManager arrowOfJudgementManager;
    public ArrowOfJudgementManager ArrowOfJudgementManager => arrowOfJudgementManager;

    [SerializeField] protected ArrowOfJudgementDamageSender arrowOfJudgementDamageSender;
    public ArrowOfJudgementDamageSender ArrowOfJudgementDamageSender => arrowOfJudgementDamageSender;


    [SerializeField] protected Transform endPoint;
    public Transform EndPoint => endPoint;

    protected override void OnEnable()
    {
        base.OnEnable();
        this.LoadEndPoint();
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadObjLookAtEnemy();
        this.LoadArrowOfJudgementManager();
        this.LoadArrowOfJudgementDamageSender();
    }
    protected virtual void LoadArrowOfJudgementDamageSender()
    {
        if (this.arrowOfJudgementDamageSender != null) return;
        this.arrowOfJudgementDamageSender = transform.GetComponentInChildren<ArrowOfJudgementDamageSender>();
        Debug.Log(transform.name + ": LoadArrowOfJudgementDamageSender", gameObject);
    }
    protected virtual void LoadArrowOfJudgementManager()
    {
        if (this.arrowOfJudgementManager != null) return;
        this.arrowOfJudgementManager = transform.GetComponent<ArrowOfJudgementManager>();
        Debug.Log(transform.name + ": LoadArrowOfJudgementManager", gameObject);
    }
    protected virtual void LoadObjLookAtEnemy()
    {
        if (this.objLookAtEnemy != null) return;
        this.objLookAtEnemy = transform.GetComponentInChildren<ObjLookAtEnemy>();
        Debug.Log(transform.name + ": LoadObjLookAtEnemy", gameObject);
    }

    protected virtual void LoadEndPoint()
    {
        this.endPoint = GameManager.Instance.SkillCtrl.ArrowOfJudgement.EndPoint;
    }
}
