using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDamageFlash : DamageFlash
{
    [SerializeField] protected EnemyCtrl enemyCtrl;
    public EnemyCtrl EnemyCtrl => enemyCtrl;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadEnemyCtrl();
    }

    protected virtual void LoadEnemyCtrl()
    {
        if (this.enemyCtrl != null) return;
        this.enemyCtrl = transform.parent.GetComponent<EnemyCtrl>();
        Debug.Log(transform.name + ": LoadEnemyCtrl", gameObject);
    }
   
    public override void LoadMaterial()
    {
        if (this.material != null) return;
        this.material = this.enemyCtrl.FlipEnemy.SpriteRenderer.material;
        //Debug.Log(transform.name + ": LoadMaterial", gameObject);
    }
}
