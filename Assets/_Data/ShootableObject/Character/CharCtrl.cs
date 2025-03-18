using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharCtrl : ShootableObjectCtrl
{
    protected static CharCtrl instance;
    public static CharCtrl Instance => instance;
    [Header("CharCtrl")]
    [SerializeField] protected CharMovement charMovement;
    public CharMovement CharMovement => charMovement;
    [SerializeField] protected Pickup pickup;
    public Pickup Pickup => pickup;
    [SerializeField] protected DamageCalculation damageCalculation;
    public DamageCalculation DamageCalculation => damageCalculation;
    protected override void Awake()
    {
        base.Awake();
        if (CharCtrl.instance != null) Debug.Log("only one singleton");
        CharCtrl.instance = this;
    }
    protected override void LoadComponent()
    {
        base.LoadComponent();
        this.LoadCharMovement();
        this.LoadPickup();
        this.LoadDamageCalculation();
    }
    protected virtual void LoadDamageCalculation()
    {
        if (this.damageCalculation != null) return;
        this.damageCalculation = transform.GetComponentInChildren<DamageCalculation>();
        Debug.Log(transform.name + "LoadDamageCalculation", gameObject);
    }
    protected virtual void LoadPickup()
    {
        if (this.pickup != null) return;
        this.pickup = transform.GetComponentInChildren<Pickup>();
        Debug.Log(transform.name + "LoadPickup", gameObject);
    }
    protected virtual void LoadCharMovement()
    {
        if (this.charMovement != null) return;
        this.charMovement = transform.GetComponentInChildren<CharMovement>();
        Debug.Log(transform.name + "LoadCharMovement", gameObject);
    }

    protected override string GetObjectByString()
    {
        return TypeCode.Character.ToString();
    }

    
}
