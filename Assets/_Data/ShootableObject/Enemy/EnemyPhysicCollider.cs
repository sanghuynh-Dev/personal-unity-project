using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPhysicCollider : MonoBehaviourCtrl
{
    [SerializeField] protected CircleCollider2D circleCollider2D;
    public CircleCollider2D CircleCollider2D => circleCollider2D;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadBoxCollider2D();
    }
    protected virtual void LoadBoxCollider2D()
    {
        if (this.circleCollider2D != null) return;
        this.circleCollider2D = transform.GetComponent<CircleCollider2D>();
        Debug.Log(transform.name + ": LoadBoxCollider2D", gameObject);
    }

    public virtual void OnOffCollider(bool condition)
    {
        this.circleCollider2D.enabled = condition;
    } 
}
