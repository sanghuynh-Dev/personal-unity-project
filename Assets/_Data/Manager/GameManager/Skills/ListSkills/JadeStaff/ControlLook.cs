using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlLook : MonoBehaviourCtrl
{
    protected override void OnEnable()
    {
        base.OnEnable();
        this.ModeLookWhenStart();
    }
    protected virtual void ModeLookWhenStart()
    {
        foreach (Transform child in transform)
        {
            if (child.name == "LookAtTarget")
            {
                child.gameObject.SetActive(true);
                continue;
            }
            child.gameObject.SetActive(false);
        }
    }
    public virtual void SwitchLook()
    {
        foreach(Transform child in transform)
        {
            if (child.name == "LookAtTarget")
            {
                child.gameObject.SetActive(false);
                continue;
            }
            child.gameObject.SetActive(true);
        }
    }

    public virtual void Disable()
    {
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(false);
        }
    }
}
