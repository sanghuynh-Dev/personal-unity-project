using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpdateManager : SingletonAndUpdate<UpdateManager>
{
    private readonly List<BaseBehaviour> updatable = new();

    protected virtual void Update()
    {
        for(int i = updatable.Count - 1; i >= 0; i--)
        {
            updatable[i].OnUpdate();
        }
    }

    public virtual void Register(BaseBehaviour obj)
    {
        if (!this.updatable.Contains(obj))
            this.updatable.Add(obj);
    }
    public virtual void UnRegister(BaseBehaviour obj)
    {
        if (this.updatable.Contains(obj))
            this.updatable.Remove(obj);
    }
}
