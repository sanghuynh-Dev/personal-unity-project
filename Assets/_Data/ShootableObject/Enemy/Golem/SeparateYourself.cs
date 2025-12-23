using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SeparateYourself : MonoBehaviourCtrl
{
    [SerializeField] protected int count = 0;
    [SerializeField] protected int limit = 14;
    [SerializeField] protected string namePrefab = "Bat";
   
    public virtual void Spawner()
    {
        string name = this.namePrefab;

        for (int i = 0; i < this.limit; i++)
        {
            float randX = Random.Range(-1f, 1f);
            float randY = Random.Range(-1f, 1f);

            Vector3 spawnPos = transform.position + new Vector3(randX, randY, 0f);

            Transform prefabObj = EnemySpawner.Instance.Spawn(name, spawnPos, Quaternion.identity);
            prefabObj.gameObject.SetActive(true);
        }
    }
}
