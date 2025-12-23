using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VirtualCamAbstract : MonoBehaviourCtrl
{
    [SerializeField] protected CinemachineVirtualCamera virtualCam;
    public CinemachineVirtualCamera VirtualCam => virtualCam;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadVirtualCam();
    }

    protected virtual void LoadVirtualCam()
    {
        if (this.virtualCam != null) return;
        this.virtualCam = transform.GetComponent<CinemachineVirtualCamera>();
        Debug.Log(transform.name + ": LoadVirtualCam", gameObject);
    }
}
