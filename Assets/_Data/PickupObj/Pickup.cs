using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class Pickup : MonoBehaviourCtrl
{
    [SerializeField] protected SphereCollider sphereCollider;
    public SphereCollider SphereCollider => sphereCollider;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSphereCollider();
    }
    protected virtual void LoadSphereCollider()
    {
        if (this.sphereCollider != null) return;
        this.sphereCollider = transform.GetComponent<SphereCollider>();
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
        this.sphereCollider.radius += bonus;
    }

}
