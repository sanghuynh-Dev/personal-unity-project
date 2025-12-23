using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjLookAtPlayer : ObjLookAtTarget
{
    protected override void FixedUpdate()
    {
        this.LoadTarget();
        base.FixedUpdate();
    }
    protected virtual void LoadTarget()
    {
        Transform prefab = PlayerHolder.Instance.GetObj();
        this.targetPosition = prefab.position;
    }
    protected override void SetRotation(Quaternion rot)
    {
        transform.parent.rotation = rot;
    }
}
