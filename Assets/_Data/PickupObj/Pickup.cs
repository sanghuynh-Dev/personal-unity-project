using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class Pickup : MonoBehaviourCtrl
{
    [SerializeField] protected CircleCollider2D circleCollider2D;
    public CircleCollider2D CircleCollider2D => circleCollider2D;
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
        EventItemPickUp eventItem = collision.GetComponent<EventItemPickUp>();
        if (eventItem == null) return;
        this.FilterObj(collision.transform);
        eventItem.EventPickUp();
    }

    protected virtual void FilterObj(Transform obj)
    {
        MagicScrollCtrl magicScrollCtrl = obj.parent.GetComponent<MagicScrollCtrl>();
        if (magicScrollCtrl == null) return;
        UIScrollMagicCtrl.Instance.MagicSkillScrollPanel.PushToPanelScrollMagic.GetItemToDespawn(obj.parent);
    }
    public virtual void IncreasePickUpZone(float bonus)
    {
        this.circleCollider2D.radius += bonus;
    }

}
