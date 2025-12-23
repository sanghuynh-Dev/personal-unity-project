using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BmgManager : SingletonCtrl<BmgManager>
{
    [SerializeField] protected bool enableBmg = true;
    protected override void Awake()
    {
        base.Awake();
        if(this.enableBmg) DontDestroyOnLoad(gameObject);
    }

    public virtual void EnableBMG(bool condition)
    {
        this.enableBmg = condition;
    }
}
