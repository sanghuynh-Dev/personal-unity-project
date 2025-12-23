using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMoveStraight : MonoBehaviourCtrl
{
    [SerializeField] protected Vector3 direction = Vector3.right;
    [SerializeField] protected float speed = 20f;
    
    protected virtual void FixedUpdate()
    {
        this.BulletFlyDirection();

    }
    protected virtual void BulletFlyDirection()
    {
        transform.parent.Translate(this.direction * this.speed * Time.fixedDeltaTime);
    }
   
}
