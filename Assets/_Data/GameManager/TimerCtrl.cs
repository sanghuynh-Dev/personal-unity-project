using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimerCtrl : MonoBehaviourCtrl
{
    public float timer;

    protected virtual void Update()
    {
        this.timer += Time.deltaTime;
    }

    public virtual float GetTime()
    {
        return this.timer;
    }
}
