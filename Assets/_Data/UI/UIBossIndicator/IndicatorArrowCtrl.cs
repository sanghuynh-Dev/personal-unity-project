using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IndicatorArrowCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected SpawnIndicator spawnIndicator;
    public SpawnIndicator SpawnIndicator => spawnIndicator;
    public Transform bossTransform;
    public Transform playerTransform;
    public Camera mainCamera;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadPlayerTransform();
        this.LoadMainCamera();
        this.LoadSpawnIndicator();
    }
    protected virtual void LoadSpawnIndicator()
    {
        if (this.spawnIndicator != null) return;
        this.spawnIndicator = transform.GetComponent<SpawnIndicator>();
        Debug.Log(transform.name + ": LoadSpawnIndicator", gameObject);
    }
    protected virtual void LoadPlayerTransform()
    {
        if (this.playerTransform != null) return;
        Transform holder = GameObject.Find("PlayerHolder")?.transform;
        this.playerTransform = holder?.Find("SwordsMan");
        Debug.Log(transform.name + ": LoadPlayerTransform", gameObject);
    }
    protected virtual void LoadMainCamera()
    {
        if (this.mainCamera != null) return;
        this.mainCamera = Camera.main;
        Debug.Log(transform.name + ": LoadMainCamera", gameObject);
    }
}
