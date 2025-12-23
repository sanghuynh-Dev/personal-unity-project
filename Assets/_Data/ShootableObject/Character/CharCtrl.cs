using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CharCtrl : SingletonCtrl<CharCtrl>
{
    [SerializeField] protected CharacterDataSO characterDataSO;
    public CharacterDataSO CharacterDataSO => characterDataSO;
    [SerializeField] protected DamageReceiver damageReceiver;
    public DamageReceiver DamageReceiver => damageReceiver;
    [SerializeField] protected CharMovement charMovement;
    public CharMovement CharMovement => charMovement;
    [SerializeField] protected CharFlip charFlip;
    public CharFlip CharFlip => charFlip;
    [SerializeField] protected Pickup pickup;
    public Pickup Pickup => pickup;
    [SerializeField] protected CalculateDamage calculateDamage;
    public CalculateDamage CalculateDamage => calculateDamage;
    [SerializeField] protected PlayerHurtSound playerHurtSound;
    public PlayerHurtSound PlayerHurtSound => playerHurtSound;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCharMovement();
        this.LoadPickup();
        this.LoadCharacterDataSO();
        this.LoadCharFlip();
        this.LoadDamageReceiver();
        this.LoadPlayerHurtSound();
        this.LoadDamageCalculation();
    }
    protected virtual void LoadCharacterDataSO()
    {
        if (this.characterDataSO != null) return;
        //var allCharacters = Resources.LoadAll<CharacterDataSO>("ShootableObject/Character").Where(c => c.TypeCode == "Character" && c.isUnlocked).ToList();
        string resPath = "ShootableObject/CharacterData" + "/" + transform.name;
        this.characterDataSO = Resources.Load<CharacterDataSO>(resPath);
        Debug.Log(transform.name + ": LoadCharacterDataSO", gameObject);
    }
    protected virtual void LoadPlayerHurtSound()
    {
        if (this.playerHurtSound != null) return;
        this.playerHurtSound = transform.GetComponentInChildren<PlayerHurtSound>();
        Debug.Log(transform.name + ": LoadPlayerHurtSound", gameObject);
    }
    protected virtual void LoadCharFlip()
    {
        if (this.charFlip != null) return;
        this.charFlip = transform.GetComponentInChildren<CharFlip>();
        Debug.Log(transform.name + ": LoadCharFlip", gameObject);
    }
    protected virtual void LoadDamageReceiver()
    {
        if (this.damageReceiver != null) return;
        this.damageReceiver = transform.GetComponentInChildren<DamageReceiver>();
        Debug.Log(transform.name + ": LoadDamageReceiver", gameObject);
    }
    protected virtual void LoadDamageCalculation()
    {
        if (this.calculateDamage != null) return;
        this.calculateDamage = transform.GetComponentInChildren<CalculateDamage>();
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

    public virtual Transform GetObj()
    {
        return this.transform;
    }
    //protected override string GetObjectByString()
    //{
    //    return TypeCode.Character.ToString();
    //}

    
}
