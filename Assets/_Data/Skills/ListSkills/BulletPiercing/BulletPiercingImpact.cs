using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletPiercingImpact : MonoBehaviourCtrl
{
    [SerializeField] protected BulletPiercingCtrl bulletPiercingCtrl;
    public BulletPiercingCtrl BulletPiercingCtrl => bulletPiercingCtrl;
    [SerializeField] protected CircleCollider2D circleCollider2D;
    public CircleCollider2D CircleCollider2D => circleCollider2D;
    [SerializeField] protected Rigidbody2D rb;
    public Rigidbody2D Rb => rb;


    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSphereCollider();
        this.LoadRigidbody2D();
        this.LoadBulletPiercingCtrl();
    }
    protected virtual void LoadBulletPiercingCtrl()
    {
        if (this.bulletPiercingCtrl != null) return;
        this.bulletPiercingCtrl = transform.parent.GetComponent<BulletPiercingCtrl>();
        Debug.Log(transform.name + ": LoadBulletPiercingCtrl", gameObject);
    }
    protected virtual void LoadSphereCollider()
    {
        if (this.circleCollider2D != null) return;
        this.circleCollider2D = transform.GetComponent<CircleCollider2D>();
        this.circleCollider2D.isTrigger = true;
        Debug.Log(transform.name + ": LoadSphereCollider", gameObject);
    }
    protected virtual void LoadRigidbody2D()
    {
        if (this.rb != null) return;
        this.rb = transform.parent.GetComponent<Rigidbody2D>();
        Debug.Log(transform.name + ": LoadRigidbody2D", gameObject);
    }


    protected void OnTriggerEnter2D(Collider2D collision)
    {
        this.bulletPiercingCtrl.DamageSender.Send(collision.transform.parent);
    }
}
