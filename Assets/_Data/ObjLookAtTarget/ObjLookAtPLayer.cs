using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjLookAtPLayer : MonoBehaviourCtrl
{
    [SerializeField] protected float angleNumber;
    public float AngleNumber => angleNumber;

    protected virtual void FixedUpdate()
    {
        this.LookAtTarget();
    }
    protected virtual void LookAtTarget()
    {
        Transform target = PlayerPos.Instance.Target;
        Vector3 diff = target.position - transform.position;
        this.angleNumber = Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg;
    }
}
