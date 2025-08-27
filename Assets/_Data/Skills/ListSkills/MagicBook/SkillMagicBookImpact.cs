using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(CircleCollider2D))]
public class SkillMagicBookImpact : MagicBookAbstract
{
    [SerializeField] protected CircleCollider2D circleCollider2D;
    public CircleCollider2D CircleCollider2D => circleCollider2D;
    private HashSet<Transform> damagedEnemis = new();
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCircleCollider2D();
    }
    protected virtual void LoadCircleCollider2D()
    {
        if (this.circleCollider2D != null) return;
        this.circleCollider2D = transform.GetComponent<CircleCollider2D>();
        this.circleCollider2D.isTrigger = true;
        Debug.Log(transform.name + ": LoadCircleCollider2D", gameObject);
    }
    protected void OnTriggerEnter2D(Collider2D collision)
    {
        //if (collision.CompareTag("Enemy")) return;
        //Debug.LogWarning("name: " + collision.name);
        //var enemy = collision.transform.parent;
        //if (this.damagedEnemis.Contains(enemy)) return;
        //this.damagedEnemis.Add(enemy);
        //this.magicBookCtrl.DamageSender.Send(enemy);
        this.magicBookCtrl.DamageSender.Send(collision.transform.parent);
    }
}


