using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollowPlayer : FollowTarget
{
    protected override void Follow()
    {
        Transform target = PlayerPos.Instance.Target;
        Vector3 objPos = Vector3.MoveTowards(transform.position, target.position, this.speed);
        transform.position = objPos;
    }
}
