using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StonePillarImpact : MonoBehaviourCtrl
{
    [SerializeField] protected StonePillarCtrl stonePillarCtrl;
    public StonePillarCtrl StonePillarCtrl => stonePillarCtrl;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadStonePillarCtrl();
    }
    protected virtual void LoadStonePillarCtrl()
    {
        if (this.stonePillarCtrl != null) return;
        this.stonePillarCtrl = transform.parent.GetComponent<StonePillarCtrl>();
        Debug.Log(transform.name + ": LoadStonePillarCtrl", gameObject);
    }

    protected void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return; 
        this.stonePillarCtrl.StonePillarDamageSender.Send(collision.transform.parent);
    }
}
