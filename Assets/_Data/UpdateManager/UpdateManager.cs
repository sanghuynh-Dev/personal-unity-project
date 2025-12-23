using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpdateManager : SingletonAndUpdate<UpdateManager>
{
    private readonly List<BaseBehaviour> updatable = new();

    protected virtual void Update()
    {
        foreach (BaseBehaviour obj in this.updatable)
        {
            obj.OnUpdate();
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
