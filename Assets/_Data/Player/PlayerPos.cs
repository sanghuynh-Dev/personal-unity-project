using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPos : MonoBehaviourCtrl
{
    protected static PlayerPos instance;
    public static PlayerPos Instance => instance;

    [SerializeField] protected Transform target;
     public Transform Target => target;

    protected override void Awake()
    {
        base.Awake();
        if (PlayerPos.instance != null) Debug.Log("only one singleton");
        PlayerPos.instance = this;
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadTarget();
    }
    protected virtual void LoadTarget()
    {
        if (this.target != null) return;
        Transform holder = GameObject.Find("PlayerHolder")?.transform;
        this.target = holder?.Find("SwordsMan");
        Debug.Log(transform.name + ": LoadTarget", gameObject);
    }
}
