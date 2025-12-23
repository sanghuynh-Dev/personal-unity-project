using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseBehaviour : MonoBehaviourCtrl
{
    protected override void OnEnable()
    {
        UpdateManager.Instance.Register(this);
    }
    protected override void OnDisable()
    {
        UpdateManager.Instance.UnRegister(this);
    }
    public virtual void OnUpdate() { }
    
}
