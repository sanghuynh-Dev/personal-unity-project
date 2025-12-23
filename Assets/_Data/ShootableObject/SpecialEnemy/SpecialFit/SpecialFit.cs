using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpecialFit : SpecialEnemy
{
    [SerializeField] private float ySpacing = 2f;

    protected override void Start()
    {
        base.Start();
        this.Spawner();
    }
    //protected override void OnEnable()
    //{
    //    base.OnEnable();
    //    this.Spawner();
    //}
    public override void Spawner()
    {
        //if (this.count >= this.limit) return;
        string name = this.namePrefab;
        int half = limit / 2;
        for (int i = -half; i <= half; i++)
        {
            Vector3 spawnPos = transform.position + new Vector3(0f, i * ySpacing, 0f);
            Transform prefabObj = EnemySpawner.Instance.Spawn(name, spawnPos, Quaternion.identity);
            StartCoroutine(this.HandleComponent(prefabObj, spawnPos));
        }
    }
   
}
