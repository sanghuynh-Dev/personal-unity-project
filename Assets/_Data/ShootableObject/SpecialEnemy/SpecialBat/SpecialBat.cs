using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpecialBat : SpecialEnemy
{
  
    protected override void OnEnable()
    {
        base.OnEnable();
        this.Spawner();
    }
    public override void Spawner()
    {
        string name = this.namePrefab;
        
        for (int i = 0; i < this.limit; i++)
        {
            float randX = Random.Range(-2f, 2f);
            float randY = Random.Range(-2f, 2f);

            Vector3 spawnPos = transform.position + new Vector3(randX, randY, 0f);

            Transform prefabObj = EnemySpawner.Instance.Spawn(name, spawnPos, Quaternion.identity);
            StartCoroutine(this.HandleComponent(prefabObj, spawnPos));
        }
    }
   
}
