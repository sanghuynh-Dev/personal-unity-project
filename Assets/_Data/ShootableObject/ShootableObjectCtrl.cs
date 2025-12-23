using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ShootableObjectCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected FlipEnemy flipEnemy;
    public FlipEnemy FlipEnemy => flipEnemy;
    [SerializeField] protected EnemyDespawn enemyDespawn;
    public EnemyDespawn EnemyDespawn => enemyDespawn;
    [SerializeField] protected EnemyFollowPlayer enemyFollowPlayer;
    public EnemyFollowPlayer EnemyFollowPlayer => enemyFollowPlayer;
    [SerializeField] protected AnglePlayer anglePlayer;
    public AnglePlayer AnglePlayer => anglePlayer;

    [SerializeField] protected DamageReceiver damageReceiver;
    public DamageReceiver DamageReceiver => damageReceiver;
    [SerializeField] protected ShootableObjectSO shootableObjectSO;
    public ShootableObjectSO ShootableObjectSO => shootableObjectSO;

    [SerializeField] protected DamageFlash damageFlash;
    public DamageFlash DamageFlash => damageFlash;

    [SerializeField] protected ObjDeathEffectCtrl objDeathEffectCtrl;
    public ObjDeathEffectCtrl ObjDeathEffectCtrl => objDeathEffectCtrl;
    [SerializeField] protected SpriteRenderer spriteRenderer;
    public SpriteRenderer SpriteRenderer => spriteRenderer;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadFlipEnemy();
        this.LoadObjLookAtPLayer();
        this.LoadDamageReceiver();
        this.LoadShootableObjectSO();
        this.LoadDamageFlash();
        this.LoadObjDeathEffectCtrl();
        this.LoadEnemyFollowPlayer();
        this.LoadEnemyDespawn();
        this.LoadSpriteRenderer();

    }
    protected virtual void LoadEnemyDespawn()
    {
        if (this.enemyDespawn != null) return;
        this.enemyDespawn = transform.GetComponentInChildren<EnemyDespawn>();
        Debug.Log(transform.name + ": LoadEnemyDespawn", gameObject);
    }
    protected virtual void LoadEnemyFollowPlayer()
    {
        if (this.enemyFollowPlayer != null) return;
        this.enemyFollowPlayer = transform.GetComponentInChildren<EnemyFollowPlayer>();
        Debug.Log(transform.name + ": LoadEnemyFollowPlayer", gameObject);
    }
    protected virtual void LoadSpriteRenderer()
    {
        if (this.spriteRenderer != null) return;
        this.spriteRenderer = transform.GetComponentInChildren<SpriteRenderer>();
        Debug.Log(transform.name + ": LoadSpriteRenderer", gameObject);
    }
    protected virtual void LoadObjDeathEffectCtrl()
    {
        if (this.objDeathEffectCtrl != null) return;
        this.objDeathEffectCtrl = transform.GetComponentInChildren<ObjDeathEffectCtrl>();
        Debug.Log(transform.name + ": LoadObjDeathEffectCtrl", gameObject);
    }
    protected virtual void LoadDamageFlash()
    {
        if (this.damageFlash != null) return;
        this.damageFlash = transform.GetComponentInChildren<DamageFlash>();
        Debug.Log(transform.name + ": LoadDamageFlash", gameObject);
    }
  
    protected virtual void LoadShootableObjectSO()
    {
        if (this.shootableObjectSO != null) return;
        string resPath = "ShootableObject/" + this.GetObjectByString() + "/" + transform.name;
        this.shootableObjectSO = Resources.Load<ShootableObjectSO>(resPath);
        Debug.Log(transform.name + ": LoadShootableObjectSO", gameObject);
    }
    protected virtual void LoadDamageReceiver()
    {
        if (this.damageReceiver != null) return;
        this.damageReceiver = transform.GetComponentInChildren<DamageReceiver>();
        Debug.Log(transform.name + ": LoadDamageReceiver", gameObject);
    }
    protected virtual void LoadObjLookAtPLayer()
    {
        if (this.anglePlayer != null) return;
        this.anglePlayer = transform.GetComponentInChildren<AnglePlayer>();
        Debug.Log(transform.name + ": LoadObjLookAtPLayer", gameObject);
    }
    protected virtual void LoadFlipEnemy()
    {
        if (this.flipEnemy != null) return;
        this.flipEnemy = transform.GetComponentInChildren<FlipEnemy>();
        Debug.Log(transform.name + ": LoadFlipEnemy", gameObject);
    }
    protected abstract string GetObjectByString();
}
