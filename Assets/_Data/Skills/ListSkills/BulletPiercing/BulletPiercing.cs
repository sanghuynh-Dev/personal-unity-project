using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletPiercing : Skill_IndexCtrl
{
    [Header("BulletPiercing")]
    [SerializeField] protected float radius = 1f;
    [SerializeField] protected float bullet;

    protected override void Start()
    {
        base.Start();
        gameObject.SetActive(false);
    }
    protected virtual void Update()
    {
        this.TimeCountDown();
    }

    public override void SetIndex(SkillsIndex skillsIndex)
    {
        this.bullet = skillsIndex.objNumber;
        this.damage = skillsIndex.damage;
        this.countDownSkill = skillsIndex.speedlimit;
    }
    protected virtual void TimeCountDown()
    {
        this.timer += Time.deltaTime;
        if (this.timer < this.countDownSkill) return;
        this.ShootBullet();
        this.timer = 0f;
    }

    protected virtual void ShootBullet()
    {
        float angleStep = (2*Mathf.PI) / this.bullet;
        float angle = 0f;
        //var bulletSpawner = SkillSpawner.Instance;
        string namePrefab = this.GetNameRes();

        for (int i = 0;i < this.bullet; i++)
        {
            Vector3 position = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * radius;
            Transform prefab = SkillSpawner.Instance.Spawn(namePrefab, transform.position + position, Quaternion.identity); 
            prefab.up = position.normalized;
            prefab.gameObject.SetActive(true);

            angle += angleStep;
        }
    }

   
    public virtual bool CheckIsMax()
    {
        this.levelMax = this.skillSo.levelMax;
        return this.levelCurrent >= this.levelMax;
    }
    public override string GetNameRes()
    {
        return transform.name;
    }

}
