using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VirtualCamPlayer : VirtualCamAbstract
{
    protected override void Start()
    {
        base.Start();
        this.virtualCam.Follow = PlayerHolder.Instance.GetObj();
        this.virtualCam.LookAt = PlayerHolder.Instance.GetObj();
    }
}
