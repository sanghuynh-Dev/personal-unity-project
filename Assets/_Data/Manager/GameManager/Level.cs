using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviourCtrl , IObjEventObserver
{
    [SerializeField] protected List<IObjEventObserver> observers = new();
    [SerializeField] protected int levelCurrent = 1;
    public int LevelCurrent => levelCurrent;
    [SerializeField] protected float experienceCurrent = 0;
    public float ExperienceCurrent => experienceCurrent;
    [SerializeField] protected float experienceToLevelup = 100;
    public float ExperienceToLevelup => experienceToLevelup;

    protected virtual void CheckLevelUp()
    {
        if (this.experienceCurrent >= this.experienceToLevelup)
        {
            this.Levelup();
            this.StartEvent();
        }
    }
    protected virtual void Levelup()
    {
        this.levelCurrent++;
        this.experienceCurrent -= this.experienceToLevelup;
        this.experienceToLevelup *= 1.23f;
        Debug.Log("Levelup!");
    }
    public virtual void GainExperience(float EXP)
    {
        float result = Mathf.Floor(EXP * 1000f) / 1000f;
        this.experienceCurrent += result;
        this.CheckLevelUp();
    }


    public virtual void ObserverAdd(IObjEventObserver observer)
    {
        this.observers.Add(observer);
    }
    public void StartEvent()
    {
        foreach (IObjEventObserver child in this.observers)
        {
            child.StartEvent();
        }
    }

    public void FinishEvent()
    {
        foreach (IObjEventObserver child in this.observers)
        {
            child.FinishEvent();
        }
    }
}
