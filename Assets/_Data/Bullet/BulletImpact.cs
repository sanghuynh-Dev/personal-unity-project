using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class BulletImpact : BulletAbstractCtrl
{
    [SerializeField] protected CircleCollider2D circleCollider2D;
    public CircleCollider2D CircleCollider2D => circleCollider2D;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCircleCollider2D();
    }
   
    protected virtual void LoadCircleCollider2D()
    {
        if (this.circleCollider2D != null) return;
        this.circleCollider2D = transform.GetComponent<CircleCollider2D>();
        this.circleCollider2D.radius = 0.2079448f;
        this.circleCollider2D.isTrigger = true;
        Debug.Log(transform.name + ": LoadCircleCollider2D", gameObject);
    }
   
    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Debug.LogWarning("name: " + collision.name);
            this.bulletCtrl.DamageSender.Send(collision.transform.parent);
        }
      
    }
}
