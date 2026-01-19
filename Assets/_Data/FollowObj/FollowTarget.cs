using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class FollowTarget : MonoBehaviourCtrl
{
    [SerializeField] protected float speed = 5f;

    protected virtual void FixedUpdate()
    {
        this.Follow();
    }
  
    protected abstract void Follow();
   
}
