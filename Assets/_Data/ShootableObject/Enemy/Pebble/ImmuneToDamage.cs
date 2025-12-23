using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ImmuneToDamage : MonoBehaviourCtrl
{
    [SerializeField] protected EnemyCtrl enemyCtrl;
    public EnemyCtrl EnemyCtrl => enemyCtrl;
    [SerializeField] protected float timeToImmume;
    protected override void OnEnable()
    {
        base.OnEnable();
        this.OnOffColider(false);
        StartCoroutine(this.EnableCollider());
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadEnemyCtrl();
    }

    protected virtual void LoadEnemyCtrl()
    {
        if (this.enemyCtrl != null) return;
        this.enemyCtrl = transform.GetComponent<EnemyCtrl>();
        Debug.Log(transform.name + ": LoadEnemyCtrl", gameObject);
    }

    protected virtual IEnumerator EnableCollider()
    {
        float timer = 0f;
        while(timer < this.timeToImmume)
        {
            timer += Time.deltaTime;
            yield return null;
        }
        this.OnOffColider(true);
    }
    protected virtual void OnOffColider(bool condition)
    {
        this.enemyCtrl.EnemyImpact.BoxCollider2D.enabled = condition;
        this.enemyCtrl.EnemyPhysicCollider.OnOffCollider(condition);
    }
}
