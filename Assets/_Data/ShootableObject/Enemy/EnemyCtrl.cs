using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyCtrl : ShootableObjectCtrl
{
    [Header("EnemyCtrl")]
    [SerializeField] protected ControlDeathEffect controlDeathEffect;
    public ControlDeathEffect ControlDeathEffect => controlDeathEffect;
    [SerializeField] protected EnemyPhysicCollider enemyPhysicCollider;
    public EnemyPhysicCollider EnemyPhysicCollider => enemyPhysicCollider;
    [SerializeField] protected EnemyDamageReceiver enemyDamageReceiver;
    public EnemyDamageReceiver EnemyDamageReceiver => enemyDamageReceiver;
    [SerializeField] protected EnemyDamageSender enemyDamageSender;
    public EnemyDamageSender EnemyDamageSender => enemyDamageSender;
    [SerializeField] protected EnemyImpact enemyImpact;
    public EnemyImpact EnemyImpact => enemyImpact;
    [SerializeField] protected Rigidbody2D rb2D;
    public Rigidbody2D Rigidbody2D => rb2D;
    [SerializeField] protected FadeAway fadeAway;
    public FadeAway FadeAway => fadeAway;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadEnemyImpact();
        this.LoadEnemyDamageReceiver();
        this.LoadEnemyDamageSender();
        this.LoadControlDeathEffect();
        this.LoadEnemyPhysicCollider();
        this.LoadRigibody2D();
    }
    protected virtual void LoadEnemyPhysicCollider()
    {
        if (this.enemyPhysicCollider != null) return;
        this.enemyPhysicCollider = transform.GetComponentInChildren<EnemyPhysicCollider>();
        Debug.Log(transform.name + ": LoadEnemyPhysicCollider", gameObject);
    }
    protected virtual void LoadRigibody2D()
    {
        if (this.rb2D != null) return;
        this.rb2D = transform.GetComponent<Rigidbody2D>();
        Debug.Log(transform.name + ": LoadRigibody", gameObject);
    }
    protected virtual void LoadEnemyImpact()
    {
        if (this.enemyImpact != null) return;
        this.enemyImpact = transform.GetComponentInChildren<EnemyImpact>();
        //this.enemyImpact.enabled = true;
        Debug.Log(transform.name + ": LoadEnemyImpact", gameObject);
    }
    protected virtual void LoadEnemyDamageReceiver()
    {
        if (this.enemyDamageReceiver != null) return;
        this.enemyDamageReceiver = transform.GetComponentInChildren<EnemyDamageReceiver>();
        Debug.Log(transform.name + ": LoadEnemyDamageReceiver", gameObject);
    }
    protected virtual void LoadEnemyDamageSender()
    {
        if (this.enemyDamageSender != null) return;
        this.enemyDamageSender = transform.GetComponentInChildren<EnemyDamageSender>();
        Debug.Log(transform.name + ": LoadEnemyDamageSender", gameObject);
    }
    protected virtual void LoadControlDeathEffect()
    {
        if (this.controlDeathEffect != null) return;
        this.controlDeathEffect = transform.GetComponentInChildren<ControlDeathEffect>();
        Debug.Log(transform.name + ": LoadControlDeathEffect", gameObject);
    }

    public virtual void LoadFadeAway()
    {
        if (this.fadeAway != null) return;
        List<Transform> listObj = this.objDeathEffectCtrl.ListEffect;
        foreach(Transform child in listObj)
        {
            if (child.name == "FadeAway") this.fadeAway = child.GetComponent<FadeAway>();
        }
        //Debug.Log(transform.name + ": LoadFadeAway", gameObject);
    }

    protected override string GetObjectByString()
    {
        return TypeCode.Enemy.ToString();
    }
}
