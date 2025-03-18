using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ObjLookAtTarget : MonoBehaviourCtrl
{
    [SerializeField] protected Vector3 targetPosition;

    protected virtual void FixedUpdate()
    {
        this.LookAtTarget();
    }

    protected virtual void LookAtTarget()
    {
        Vector3 diff = this.targetPosition - transform.position;
        diff.Normalize();
        float Roz_z = Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg;

        Quaternion targetEuler = Quaternion.Euler(0, 0, Roz_z);
        Quaternion currentEuler = Quaternion.Lerp(transform.rotation, targetEuler,1f);
        this.SetRotation(currentEuler);
    }

    protected abstract void SetRotation(Quaternion rot);
}
