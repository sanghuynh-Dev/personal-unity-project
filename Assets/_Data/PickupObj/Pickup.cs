using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(SphereCollider))]
[RequireComponent(typeof(Rigidbody))]
public class Pickup : MonoBehaviourCtrl
{
    [SerializeField] protected SphereCollider sphereCollider;
    public SphereCollider SphereCollider => sphereCollider;
    protected override void LoadComponent()
    {
        base.LoadComponent();
        this.LoadSphereCollider();
    }
    protected virtual void LoadSphereCollider()
    {
        if (this.sphereCollider != null) return;
        this.sphereCollider = transform.GetComponent<SphereCollider>();
        Debug.Log(transform.name + "LoadSphereCollider", gameObject);
    }
    protected void OnTriggerEnter(Collider other)
    {
        Debug.Log("Touch");
        EventItemPickUp eventItem = other.GetComponent<EventItemPickUp>();
        if (eventItem == null) return;
        eventItem.EventPickUp();
    }

    public virtual void IncreasePickUpZone(float bonus)
    {
        this.sphereCollider.radius += bonus;
    }

}
