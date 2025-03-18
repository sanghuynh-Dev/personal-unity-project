using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IObjEventObserver
{
    public abstract void StartEvent();
    public abstract void FinishEvent();
}
