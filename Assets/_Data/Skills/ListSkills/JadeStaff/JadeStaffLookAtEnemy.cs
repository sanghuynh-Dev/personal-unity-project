using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JadeStaffLookAtEnemy : ObjLookAtEnemy
{
    protected override void SetRotation(Quaternion rot)
    {
        transform.parent.parent.rotation = rot;
    }
}
