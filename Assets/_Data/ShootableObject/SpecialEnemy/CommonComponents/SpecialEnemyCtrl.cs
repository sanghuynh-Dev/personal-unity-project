using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpecialEnemyCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected LookAtPlayerOneTime lookAtPlayerOneTime;
    public LookAtPlayerOneTime LookAtPlayerOneTime => lookAtPlayerOneTime;
  
    [SerializeField] protected Transform holder;
    public Transform Holder => holder;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadLookAtPlayerOneTime();
        this.LoadHolder();
    }
    protected virtual void LoadLookAtPlayerOneTime()
    {
        if (this.lookAtPlayerOneTime != null) return;
        this.lookAtPlayerOneTime = transform.GetComponentInChildren<LookAtPlayerOneTime>();
        Debug.Log(transform.name + ": LoadLookAtPlayerOneTime", gameObject);
    }
    protected virtual void LoadHolder()
    {
        if (this.holder != null) return;
        this.holder = transform.Find("Holder");
        //Debug.Log(transform.name + ": LoadHolder", gameObject);
    }
}
