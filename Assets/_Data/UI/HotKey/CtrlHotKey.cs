using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CtrlHotKey : MonoBehaviourCtrl, IObjEventObserver
{
    [SerializeField] protected UIPanelBackGroundCtrl uIPanelBackGroundCtrl;
    public UIPanelBackGroundCtrl UIPanelBackGroundCtrl => uIPanelBackGroundCtrl;

    [SerializeField] protected SkillRandom skillRandom;
    public SkillRandom SkillRandom => skillRandom;

    [SerializeField] protected GridCtrl gridCtrl;
    public GridCtrl GridCtrl => gridCtrl;
    

    protected override void Start()
    {
        base.Start();
        this.uIPanelBackGroundCtrl.SetActiveBackGround(false);
        this.RegisterOnOffPanelEvent();
        this.DisableChild();
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.DisableChild();
        this.LoadUIPanelBackGroundCtrl();
        this.LoadSkillRandom();
    }
    protected virtual void LoadUIPanelBackGroundCtrl()
    {
        if (this.uIPanelBackGroundCtrl != null) return;
        this.uIPanelBackGroundCtrl = transform.parent.GetComponent<UIPanelBackGroundCtrl>();
        Debug.Log(transform.name + "LoadUIPanelBackGroundCtrl", gameObject);
    }
    protected virtual void LoadSkillRandom()
    {
        if (this.skillRandom != null) return;
        this.skillRandom = transform.GetComponentInChildren<SkillRandom>();
        Debug.Log(transform.name + "LoadSkillRandom", gameObject);
    }
    protected virtual void OnableChild()
    {
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(true);
        }
    }

    protected virtual void DisableChild()
    {
        foreach (Transform child in transform)
        {
            if ("ButtonSkillSpawner" == child.name) continue;
            child.gameObject.SetActive(false);
        }
    }
    protected virtual void RegisterOnOffPanelEvent()
    {
        GameManager.Instance.Level.ObserverAdd(this);
    }
    public void FinishEvent()
    {
        this.uIPanelBackGroundCtrl.SetActiveBackGround(false);
        this.DisableChild();
        PauseManager.Instance.UnPauseGame();
    }

    public void StartEvent()
    {
        this.uIPanelBackGroundCtrl.SetActiveBackGround(true);
        this.OnableChild();
        PauseManager.Instance.PauseGame();
        Debug.LogWarning("unActive");
    }
}
