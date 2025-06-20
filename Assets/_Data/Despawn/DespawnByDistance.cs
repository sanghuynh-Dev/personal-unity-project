using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DespawnByDistance : Despawn
{
    [SerializeField] protected Transform cam;

    [SerializeField] protected float distance = 0f;
    [SerializeField] protected float disLimit = 70f;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCam();
    }
    protected virtual void LoadCam()
    {
        if (this.cam != null) return;
        this.cam = Transform.FindObjectOfType<Camera>().transform;
        Debug.Log(transform.name + ": LoadCam", gameObject);
    }


    protected override bool CanDespawnObj()
    {
        this.distance = Vector3.Distance(transform.position, this.cam.position);
        if (this.distance > this.disLimit) return true;
        return false;
    }
}
