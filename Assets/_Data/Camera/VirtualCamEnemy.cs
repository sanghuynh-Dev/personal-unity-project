using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VirtualCamEnemy : VirtualCamAbstract
{
    public virtual void SetTarget(Transform enemy)
    {
        this.virtualCam.Follow = enemy;
        this.virtualCam.LookAt = enemy;
    }
}
