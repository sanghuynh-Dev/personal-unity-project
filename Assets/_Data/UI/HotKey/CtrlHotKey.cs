using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CtrlHotKey : MonoBehaviourCtrl, IObjEventObserver
{
    //protected static CtrlHotKey instance;
    //public static CtrlHotKey Instance => instance;
    [SerializeField] protected SkillRandom skillRandom;
    public SkillRandom SkillRandom => skillRandom;
    [SerializeField] protected GridCtrl gridCtrl;
    public GridCtrl GridCtrl => gridCtrl;
    //protected override void Awake()
    //{
    //    base.Awake();
    //    if (CtrlHotKey.instance != null) Debug.Log("only one singleton");
    //    CtrlHotKey.instance = this;
    //}
    protected override void Start()
    {
        base.Start();
        this.RegisterOnOffPanelEvent();
        this.DisableChild();
    }
    protected override void LoadComponent()
    {
        base.LoadComponent();
        this.LoadSkillRandom();
        this.LoadGridCtrl();
        this.DisableChild();
    }
    protected virtual void LoadGridCtrl()
    {
        if (this.gridCtrl != null) return;
        this.gridCtrl = transform.GetComponentInChildren<GridCtrl>();
        Debug.Log(transform.name + "LoadGridCtrl", gameObject);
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
        this.LoadGridCtrl();

    }

    protected virtual void DisableChild()
    {
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(false);
        }
    }
    protected virtual void RegisterOnOffPanelEvent()
    {
        GameManager.Instance.Level.ObserverAdd(this);
    }
    public void FinishEvent()
    {
        this.DisableChild();
        Time.timeScale = 1;
    }

    public void StartEvent()
    {
        this.OnableChild();
        Time.timeScale = 0;
    }
}
