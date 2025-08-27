using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JadeStaffImpact : MonoBehaviourCtrl
{
    [SerializeField] protected JadeStaffCtrl jadeStaffCtrl;
    public JadeStaffCtrl JadeStaffCtrl => jadeStaffCtrl;
    [SerializeField] protected CircleCollider2D circleCollider2D;
    public CircleCollider2D CircleCollider2D => circleCollider2D;
    [SerializeField] protected Rigidbody2D rb;
    public Rigidbody2D Rb => rb;


    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCapsuleCollider();
        this.LoadRigidbody2D();
        this.LoadJadeStaffCtrl();
    }
    protected virtual void LoadJadeStaffCtrl()
    {
        if (this.jadeStaffCtrl != null) return;
        this.jadeStaffCtrl = transform.parent.GetComponent<JadeStaffCtrl>();
        Debug.Log(transform.name + ": LoadJadeStaffCtrl", gameObject);
    }
    protected virtual void LoadCapsuleCollider()
    {
        if (this.circleCollider2D != null) return;
        this.circleCollider2D = transform.GetComponent<CircleCollider2D>();
        this.circleCollider2D.isTrigger = true;
        Debug.Log(transform.name + ": LoadCapsuleCollider", gameObject);
    }
    protected virtual void LoadRigidbody2D()
    {
        if (this.rb != null) return;
        this.rb = transform.parent.GetComponent<Rigidbody2D>();
        Debug.Log(transform.name + ": LoadRigidbody2D", gameObject);
    }


    protected void OnTriggerEnter2D(Collider2D collision)
    {
        JadeStaffCtrl jadeStaffCtrl = collision.GetComponentInParent<JadeStaffCtrl>();
        if (jadeStaffCtrl != null) return;
        this.jadeStaffCtrl.JadeSatffDamageSender.Send(collision.transform.parent);
    }


}
