using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShockWaveCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected ShockWaveDamageSender shockWaveDamageSender;
    public ShockWaveDamageSender ShockWaveDamageSender => shockWaveDamageSender;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadShockWaveDamageSender();
    }
    protected virtual void LoadShockWaveDamageSender()
    {
        if (this.shockWaveDamageSender != null) return;
        this.shockWaveDamageSender = transform.GetComponentInChildren<ShockWaveDamageSender>();
        Debug.Log(transform.name + ": LoadShockWaveDamageSender", gameObject);
    }
}
