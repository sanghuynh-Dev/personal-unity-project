using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class EnemyImpact : EnemyAbstractCtrl
{
    [SerializeField] protected BoxCollider2D boxCollider2D;
    public BoxCollider2D BoxCollider2D => boxCollider2D;

   
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadBoxCollider2D();
    }

   
    protected virtual void LoadBoxCollider2D()
    {
        if (this.boxCollider2D != null) return;
        this.boxCollider2D = transform.GetComponent<BoxCollider2D>();
        this.boxCollider2D.isTrigger = true;
        Debug.Log(transform.name + ": LoadBoxCollider2D", gameObject);
    }

    
    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy")) return;

        if (collision.name != "CharImpact") return;

        //if (!this.CheckNameCollider(collision.transform)) return;
        Debug.LogWarning("Impact obj:::::");
        this.PlayHurtSound(collision.transform.parent);
        this.enemyCtrl.EnemyDamageSender.Send(collision.transform.parent);
    }

    protected virtual void PlayHurtSound(Transform obj)
    {
        CharCtrl charCtrl = obj.GetComponent<CharCtrl>();
        charCtrl.PlayerHurtSound.PlaySound();
    }
    
    protected virtual bool CheckNameCollider(Transform obj)
    {
        CharImpact charImpact = obj.GetComponentInChildren<CharImpact>();
        if (charImpact == null) return false;
        
        return true;
    }
}
