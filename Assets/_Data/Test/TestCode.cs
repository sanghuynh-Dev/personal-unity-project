using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestCode : MonoBehaviourCtrl
{
    [SerializeField] protected bool isTrailActive;
    [SerializeField] protected float elapsedTime = 0f;
    [SerializeField] protected float timeGap = 1f;
    [SerializeField] protected float duration = 0.05f;
    [SerializeField] protected float Instance = 0.3f;

    

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !this.isTrailActive)
        {
            this.isTrailActive = true;
            this.TimeToSpawn();
        }
    }

    protected virtual void TimeToSpawn()
    {
        this.elapsedTime += this.duration;
        if (this.elapsedTime > this.Instance) return;
        this.SpawnObj();

    }
    protected virtual void SpawnObj()
    {
        string name = this.GetName();
        Vector3 pos = transform.position;
        Quaternion rot = transform.rotation;
        Transform newPrefab =  TrailSpawner.Instance.Spawn(name, pos, rot);
        newPrefab.gameObject.SetActive(true);
        this.elapsedTime = 0f;
        this.isTrailActive = false;
    }

    protected virtual string GetName()
    {
        return TrailSpawner.Instance.objName;
    }

}
