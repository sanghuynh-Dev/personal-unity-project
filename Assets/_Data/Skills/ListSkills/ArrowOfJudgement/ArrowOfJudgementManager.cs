using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowOfJudgementManager : MonoBehaviourCtrl
{
    [SerializeField] protected Transform abibitiesSightAndMove;
    [SerializeField] protected Transform abibityFly;
    protected override void OnEnable()
    {
        base.OnEnable();
        this.OnStart();
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadAbibitiesSightAndMove();
        this.LoadAbibityFly();
    }
    protected virtual void LoadAbibitiesSightAndMove()
    {
        if (this.abibitiesSightAndMove != null) return;
        this.abibitiesSightAndMove = transform.Find("AbibitiesSightAndMove");
        Debug.Log(transform.name + ": LoadAbibitiesSightAndMove", gameObject);
    }
    protected virtual void LoadAbibityFly()
    {
        if (this.abibityFly != null) return;
        this.abibityFly = transform.Find("AbibityFly");
        Debug.Log(transform.name + ": LoadAbibityFly", gameObject);
    }

    public virtual void OnStart()
    {
        foreach (Transform child in this.abibitiesSightAndMove)
        {
            child.gameObject.SetActive(true);
        }
        foreach (Transform child in this.abibityFly)
        {
            child.gameObject.SetActive(false);
        }
    }
    public virtual void OnFinish()
    {
        foreach (Transform child in this.abibitiesSightAndMove)
        {
            child.gameObject.SetActive(false);
        }
        foreach (Transform child in this.abibityFly)
        {
            child.gameObject.SetActive(true);
        }
    }
}
