using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JadeStaffCtrl : SkillsCtrl
{
    [SerializeField] protected ControlLook controlLook;
    public ControlLook ControlLook => controlLook;
    [SerializeField] protected JadeStaffDespawn jadeStaffDespawn;
    public JadeStaffDespawn JadeStaffDespawn => jadeStaffDespawn;

    [SerializeField] protected JadeStaffDamageReceiver jadeStaffDamageReceiver;
    public JadeStaffDamageReceiver JadeStaffDamageReceiver => jadeStaffDamageReceiver;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadControlLook();
        this.LoadJadeStaffDamageReceiver();
        this.LoadJadeStaffDespawn();
    }
    protected virtual void LoadJadeStaffDespawn()
    {
        if (this.jadeStaffDespawn != null) return;
        this.jadeStaffDespawn = transform.GetComponentInChildren<JadeStaffDespawn>();
        Debug.Log(transform.name + ": LoadJadeStaffDespawn", gameObject);
    }
    protected virtual void LoadControlLook()
    {
        if (this.controlLook != null) return;
        this.controlLook = transform.GetComponentInChildren<ControlLook>();
        Debug.Log(transform.name + ": LoadControlLook", gameObject);
    }
    protected virtual void LoadJadeStaffDamageReceiver()
    {
        if (this.jadeStaffDamageReceiver != null) return;
        this.jadeStaffDamageReceiver = transform.GetComponentInChildren<JadeStaffDamageReceiver>();
        Debug.Log(transform.name + ": LoadJadeStaffDamageReceiver", gameObject);
    }
}
