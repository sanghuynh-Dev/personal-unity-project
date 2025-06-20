using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletPiercingCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected DamageSender damageSender;
    public DamageSender DamageSender => damageSender;
    [SerializeField] protected BulletPiercingDespawn bulletPiercingDespawn;
    public BulletPiercingDespawn BulletPiercingDespawn => bulletPiercingDespawn;
    [SerializeField] protected CharCtrl charCtrl;
    public CharCtrl CharCtrl => charCtrl;

    protected override void OnEnable()
    {
        base.OnEnable();
        this.LoadCharCtrl();
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadDamageSender();
        this.LoadbulletPiercingDespawn();
        this.LoadCharCtrl();
    }
    protected virtual void LoadCharCtrl()
    {
        if (this.charCtrl != null) return;
        this.charCtrl = GameObject.FindGameObjectWithTag("Player").GetComponent<CharCtrl>();
        Debug.Log(transform.name + ": LoadCharCtrl", gameObject);
    }
    protected virtual void LoadbulletPiercingDespawn()
    {
        if (this.bulletPiercingDespawn != null) return;
        this.bulletPiercingDespawn = transform.GetComponentInChildren<BulletPiercingDespawn>();
        Debug.Log(transform.name + ": LoadbulletPiercingDespawn", gameObject);
    }
    protected virtual void LoadDamageSender()
    {
        if (this.damageSender != null) return;
        this.damageSender = transform.GetComponentInChildren<DamageSender>();
        Debug.Log(transform.name + ": LoadDamageSender", gameObject);
    }
}
