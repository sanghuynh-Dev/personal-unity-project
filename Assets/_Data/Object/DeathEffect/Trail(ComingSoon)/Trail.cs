using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trail : AbstractDeathEffectCtrl
{
    [SerializeField] protected float elapsedTime = 0f;
    [SerializeField] protected float timeGap = 1f;
    [SerializeField] protected float duration = 0.05f;
    [SerializeField] protected float Instance = 2f;

    protected virtual void Update()
    {
        this.TimeToSpawn();
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        this.elapsedTime = 0f;
    }
    protected virtual void TimeToSpawn()
    {
        //this.elapsedTime += this.duration;
        this.elapsedTime += Time.deltaTime;
        if (this.elapsedTime < this.Instance) return;
        this.elapsedTime = 0f;
        this.SpawnObj();

    }
    protected virtual void SpawnObj()
    {
        string name = this.GetName();
        Vector3 pos = transform.position;
        Quaternion rot = transform.rotation;
        Transform newPrefab = TrailSpawner.Instance.Spawn(name, pos, rot);
        newPrefab.gameObject.SetActive(true);
    }


    protected virtual string GetName()
    {
        return TrailSpawner.Instance.objName;
    }
}

