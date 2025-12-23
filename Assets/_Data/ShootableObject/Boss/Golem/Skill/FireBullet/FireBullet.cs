using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireBullet : CoolDownSummon
{
    [Header("FireBullet")]
    [SerializeField] protected int limit = 20;
    [SerializeField] protected float radius = 1f;
    protected override void OnEnable()
    {
        base.OnEnable();
        this.golemSkillManager.BossCtrl.AnimatonManger.CallAnimation("Attack2");
        StartCoroutine(this.CoolDown());
    }
    protected override void OnDisable()
    {
        this.skillIsReady = false;
    }
    protected override void Spawner()
    {
        StartCoroutine(this.CoroutineFerBullet());
    }

    protected virtual IEnumerator CoroutineFerBullet()
    {
        while (true)
        {
            float angleStep = (2 * Mathf.PI) / this.limit;
            float angle = 0f;
            string namePrefab = transform.name;

            for (int i = 0; i < this.limit; i++)
            {
                Vector3 position = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * radius;
                Transform prefab = SkillSpawner.Instance.Spawn(namePrefab, transform.position + position, Quaternion.identity);
                prefab.up = position.normalized;
                prefab.gameObject.SetActive(true);

                angle += angleStep;

                yield return new WaitForSeconds(this.timePerWaveSpawn);
            }
            yield return null;
        }
       
    }
}
