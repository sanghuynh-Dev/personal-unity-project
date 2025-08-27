using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillCtrlAbstract : MonoBehaviourCtrl
{
    [SerializeField] protected CharCtrl charCtrl;
    public CharCtrl CharCtrl => charCtrl;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCharCtrl();
    }
    protected virtual void LoadCharCtrl()
    {
        if (this.charCtrl != null) return;
        this.charCtrl = GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<CharCtrl>();
        Debug.Log(transform.name + ": LoadCharCtrl", gameObject);
    }
}
