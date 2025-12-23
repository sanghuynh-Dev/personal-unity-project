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
    //protected virtual Transform GetPlayer()
    //{
    //    Transform holder = GameObject.Find("PlayerHolder").transform;
    //    foreach (Transform child in holder)
    //    {
    //        Transform player = child.transform;
    //        return player;
    //    }
    //    return null;
    //}
    protected abstract void Follow();
   
}
