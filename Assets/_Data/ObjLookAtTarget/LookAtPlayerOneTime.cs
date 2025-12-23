using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAtPlayerOneTime : MonoBehaviour
{
    [SerializeField] protected Vector3 targetPosition;

    protected virtual void OnEnable()
    {
        this.LoadTarget();
        this.LookAtTarget();
    }
    protected virtual void LoadTarget()
    {
        Transform prefab = PlayerHolder.Instance.GetObj();
        this.targetPosition = prefab.position;
    }
    protected virtual void LookAtTarget()
    {
        Vector3 diff = this.targetPosition - transform.position;
        diff.Normalize();
        float Roz_z = Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg;

        Quaternion targetEuler = Quaternion.Euler(0, 0, Roz_z);
        this.SetRotation(targetEuler);
    }

    protected virtual void SetRotation(Quaternion rot)
    {
        transform.parent.rotation = rot;
    }
}
