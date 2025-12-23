using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillFollowPlayer : FollowTarget
{
    protected override void Follow()
    {
        Transform target = PlayerHolder.Instance.GetObj();
        Vector3 objPos = Vector3.MoveTowards(transform.position, target.position, this.speed);
        transform.position = objPos;
    }
    
}
