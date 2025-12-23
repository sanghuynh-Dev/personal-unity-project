using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class Pickup : MonoBehaviourCtrl
{
    [SerializeField] protected CircleCollider2D circleCollider2D;
    public CircleCollider2D CircleCollider2D => circleCollider2D;
    [SerializeField] private float radius;
    protected override void Awake()
    {
        base.Awake();
        this.PlusRadiusWithLevelShop();
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSphereCollider();
    }
    protected virtual void LoadSphereCollider()
    {
        if (this.circleCollider2D != null) return;
        this.circleCollider2D = transform.GetComponent<CircleCollider2D>();
        Debug.Log(transform.name + "LoadSphereCollider", gameObject);
    }
    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Touch");
    }
    protected virtual void PlusRadiusWithLevelShop()
    {
        int level = ShopUpgradeManagerInRun.Instance.GetLevel("PickupRange");
        float defaultRadius = this.circleCollider2D.radius;
        this.circleCollider2D.radius = Mathf.Round((defaultRadius + (level * 0.2f)) * 10f) / 10f;
    }
    public virtual void IncreasePickUpZone(float bonus)
    {
        this.circleCollider2D.radius += bonus;
    }

}
