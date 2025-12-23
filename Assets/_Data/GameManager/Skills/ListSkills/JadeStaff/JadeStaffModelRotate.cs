using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JadeStaffModelRotate : MonoBehaviourCtrl
{
    [SerializeField] protected float speed = 1200f;
    protected virtual void Update()
    {
        transform.Rotate(0, 0, this.speed * Time.deltaTime);
    }
}
