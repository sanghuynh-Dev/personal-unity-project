using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Spawner : MonoBehaviourCtrl
{
    [SerializeField] protected int limitPrefab;
    public int LimitPrefab => limitPrefab;

    [SerializeField] protected List<Transform> poolObjs;
    [SerializeField] protected List<Transform> prefabs;
    public List<Transform> Prefabs => prefabs;
    [SerializeField] protected Transform holder;
    public Transform  Holder =>holder;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadPrefabs();
        this.LoadHolder();
    }

    protected virtual void LoadHolder()
    {
        if (this.holder != null) return;
        this.holder = transform.Find("Holder");
        //Debug.Log(transform.name + ": LoadHolder", gameObject);
    }
    public virtual Transform Spawn(string namePrefab, Vector3 pos, Quaternion Rot)
    {
        Transform prefab = this.GetPrefabByName(namePrefab);
        if(prefab == null)
        {
            Debug.Log("not found prefab");
            return null;
        }

        return this.Spawn(prefab, pos, Rot);
    }

    public virtual Transform Spawn(Transform prefab, Vector3 pos, Quaternion Rot)
    {
        Transform prefabObj = this.GetPrefabByFool(prefab);
        prefabObj.SetPositionAndRotation(pos, Rot);

        prefabObj.SetParent(this.holder,false);
        this.limitPrefab++;
        return prefabObj;
    }

    protected virtual Transform GetPrefabByFool(Transform prefabObj)
    {
        foreach(Transform prefab in this.poolObjs)
        {
            if(prefab.name == prefabObj.name)
            {
                this.poolObjs.Remove(prefab);
                return prefab;
            }
        }

        Transform newPrefab = Instantiate(prefabObj);
        newPrefab.name = prefabObj.name;
        return newPrefab;
    }
    protected virtual Transform GetPrefabByName(string namePrefab)
    {
        foreach(Transform prefab in this.prefabs)
        {
            if(prefab.name == namePrefab)
            {
                return prefab;
            }
        }

        return null;
    }

    public virtual void Despawn(Transform prefab)
    {
        this.poolObjs.Add(prefab);
        prefab.gameObject.SetActive(false);
        this.limitPrefab--;
    }
    protected virtual void LoadPrefabs()
    {
        if (this.prefabs.Count > 0) return;
        Transform prefab = transform.Find("Prefabs");
        foreach (Transform obj in prefab)
        {
            this.prefabs.Add(obj);
        }

        this.HidePrefabs();
    }

    protected virtual void HidePrefabs()
    { 
        foreach (Transform obj in this.prefabs)
        {
            obj.gameObject.SetActive(false);
        }
    }
    public virtual List<Transform> GetListPrefabs()
    {
        return this.prefabs;
    }
    public virtual List<Transform> GetListObj()
    {
        List<Transform> names = new();
        foreach (Transform obj in this.prefabs)
        {
            names.Add(obj);
        }
        return names;
    }

    public virtual void NewDespawn(Transform prefab)
    {
        if(!this.CheckName(prefab))
        {
            this.Despawn(prefab);
        }

        if (this.poolObjs.Count > 0) return;
        this.Despawn(prefab);
    }
    protected virtual bool CheckName(Transform prefab)
    {
        for (int i = 0; i < this.poolObjs.Count; i++)
        {
            Transform prefabPool = this.poolObjs[i];
            if (prefabPool.name != prefab.name) continue;
            return true;
        }
        return false;
    }
}
