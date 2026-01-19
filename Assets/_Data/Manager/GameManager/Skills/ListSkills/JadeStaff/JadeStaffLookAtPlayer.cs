using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JadeStaffLookAtPlayer : ObjLookAtTarget
{
    [SerializeField] protected Transform player;

    protected virtual void Update()
    {
        this.LoadTarget();
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadPlayer();
    }
    protected virtual void LoadPlayer()
    {
        if (this.player != null) return;
        this.player = GameObject.FindGameObjectWithTag("Player").transform;
        Debug.Log(transform.name + ": LoadPlayer", gameObject);
    }

    protected virtual void LoadTarget()
    {
        this.targetPosition = this.player.position;
        this.targetPosition.z = 0;
    }
    protected override void SetRotation(Quaternion rot)
    {
        transform.parent.parent.rotation = rot;
    }
}
