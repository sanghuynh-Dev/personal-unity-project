using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjLookAtMouse : ObjLookAtTarget
{
    protected override void FixedUpdate()
    {
        this.LoadTarget();
        base.FixedUpdate();
    }

    protected virtual void LoadTarget()
    {
        this.targetPosition = InputManager.Instance.MouseWorldPoint;
        this.targetPosition.z = 0;
    }

    protected override void SetRotation(Quaternion rot)
    {
        transform.rotation = rot;
    }
}
