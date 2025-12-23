using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnglePlayer : MonoBehaviourCtrl
{
    [SerializeField] protected float angleNumber;
    public float AngleNumber => angleNumber;

    protected virtual void FixedUpdate()
    {
        this.SetAngle();
    }

    protected virtual void SetAngle()
    {
        Transform target = PlayerHolder.Instance.GetObj();
        Vector3 diff = target.position - transform.position;
        this.angleNumber = Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg;
    }

}
