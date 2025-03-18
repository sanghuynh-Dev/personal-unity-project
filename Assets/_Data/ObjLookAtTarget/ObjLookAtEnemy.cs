using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjLookAtEnemy : ObjLookAtTarget
{
   
    public Transform target;
    public LayerMask enemyLayerMask;
    Vector3 boxHalfExtents = new Vector3(16, 10, 0);

    protected virtual void Update()
    {
        this.FindNewTarget();
    }
    protected override void FixedUpdate()
    {
        this.LoadTarget();
        base.FixedUpdate();
    }
   
  
    protected virtual void LoadTarget()
    {
        if (this.target == null) return;
        this.targetPosition = target.position;
        this.targetPosition.z = 0;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, this.boxHalfExtents * 2);
    }
    protected virtual void FindNewTarget()
    {
        Collider[] enemies = Physics.OverlapBox(transform.position, boxHalfExtents, Quaternion.identity, enemyLayerMask);
        float shortestDistance = Mathf.Infinity;
        Transform nearestEnemy = null;

        foreach(Collider enemy in enemies)
        {
            float distance = Vector3.Distance(transform.position, enemy.transform.position);
            if(distance < shortestDistance)
            {
                shortestDistance = distance;
                nearestEnemy = enemy.transform;
            }
        }
        this.target = nearestEnemy;
    }

    protected override void SetRotation(Quaternion rot)
    {
        transform.parent.parent.rotation = rot;
    }
}
