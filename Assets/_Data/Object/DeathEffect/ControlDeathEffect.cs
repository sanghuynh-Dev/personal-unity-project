using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlDeathEffect : EnemyAbstractCtrl, IObjEventObserver
{
    [SerializeField] protected List<IObjEventObserver> observers = new();

    public virtual void ObserverAdd(IObjEventObserver observer)
    {
        this.observers.Add(observer);
    }

    public void FinishEvent()
    {
        foreach (IObjEventObserver observer in this.observers)
        {
            observer.FinishEvent();
        }
    }

    public void StartEvent()
    {
        foreach (IObjEventObserver observer in this.observers)
        {
            observer.StartEvent();
        }
    }
}
