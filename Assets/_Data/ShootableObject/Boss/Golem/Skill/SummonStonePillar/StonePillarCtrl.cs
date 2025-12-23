using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StonePillarCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected StonePillarDamageSender stonePillarDamageSender;
    public StonePillarDamageSender StonePillarDamageSender => stonePillarDamageSender;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadStonePillarDamageSender();
    }
    protected virtual void LoadStonePillarDamageSender()
    {
        if (this.stonePillarDamageSender != null) return;
        this.stonePillarDamageSender = transform.GetComponentInChildren<StonePillarDamageSender>();
        Debug.Log(transform.name + ": LoadStonePillarDamageSender", gameObject);
    }
}
