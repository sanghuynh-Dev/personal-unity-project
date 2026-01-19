using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagicBook : Skill_IndexCtrl
{
    [Header("Magic Book")]
    [SerializeField] protected float radius = 5f;

    protected override void Start()
    {
        base.Start();
        gameObject.SetActive(false);
        this.isReady = true;
    }
    protected virtual void Update()
    {
        this.TimeDuration();
    }
    protected virtual void TimeDuration()
    {
        if (this.isReady != true) return;
        this.timer += Time.deltaTime;
        if (this.timer < this.countDownSkill) return;
        this.SpawnBook();
        this.timer = 0f;
        this.isReady = false;
    }
    protected virtual void SpawnBook()
    {
        float angleStep = 360f / this.objNumber;
        float angle = 0f;
        var skillSpawner = SkillSpawner.Instance;
        string namePrefab = this.GetNameRes();

        for (int i = 0; i < this.objNumber; i++)
        {
            float radian = angle * Mathf.Deg2Rad;
            Vector3 spawnPos = transform.position + new Vector3(Mathf.Cos(radian), Mathf.Sin(radian), 0) * radius;

            Transform prefab = skillSpawner.Spawn(namePrefab, spawnPos, Quaternion.identity);
            RotateAround rotateAround = prefab.GetComponentInChildren<RotateAround>();
            rotateAround.SetAngle(angle);

            prefab.gameObject.SetActive(true);


            angle += angleStep;
        }
    }
 
    //protected override string GetNameRes()
    //{
    //    return transform.name;
    //}

    public virtual void SetConditionMagicBook(bool magicBookCondition)
    {
        this.isReady = magicBookCondition;
    }
}
