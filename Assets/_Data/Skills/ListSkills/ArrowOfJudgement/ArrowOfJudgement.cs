using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowOfJudgement : Skill_IndexCtrl
{
    [SerializeField] protected Transform endPoint;
    public Transform EndPoint => endPoint;
    [SerializeField] protected float speedPerShoot = 0.5f;
    [SerializeField] protected float timePasses;
    [SerializeField] protected int arrowNumber;
    [SerializeField] protected int countArrow;
    protected override void Start()
    {
        base.Start();
        gameObject.SetActive(false);
    }
    protected virtual void Update()
    {
        this.CheckIsReady();
        this.TimeDuration();
        this.SpawnDelayBetweenEachArrow();
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadEndPoint();
    }
    protected virtual void TimeDuration()
    {
        if (this.isReady == true) return;
        this.timer += Time.deltaTime;
        if (this.timer < this.countDownSkill) return;
        this.ResetArrow();
        this.isReady = true;
        this.timer = 0f;
    }

    protected virtual void SpawnDelayBetweenEachArrow()
    {
        if (this.isReady == false) return;
        this.timePasses += Time.deltaTime;
        if (this.timePasses < this.speedPerShoot) return;
        this.SpawnArrow();
        this.timePasses = 0f;
    }
    protected virtual void SpawnArrow()
    {
        string namePrefab = this.GetNameRes();
        Vector3 pos = transform.position;
        Quaternion rot = transform.rotation;
        Transform prefab = SkillSpawner.Instance.Spawn(namePrefab, pos, rot);
        this.countArrow++;
        prefab.gameObject.SetActive(true);


    }
    protected virtual void LoadEndPoint()
    {
        foreach(Transform child in transform)
        {
            this.endPoint = child.transform; 
        }
    }
    public override string GetNameRes()
    {
        return transform.name;
    }

    protected virtual bool CheckIsReady()
    {
        if (this.countArrow < this.arrowNumber) return this.isReady = true;
        return this.isReady = false;
    }
    protected virtual void ResetArrow()
    {
        if (this.countArrow >= this.arrowNumber) this.countArrow = 0;
    }
    public override void SetIndex(SkillsIndex skillsIndex)
    {
        this.arrowNumber = skillsIndex.objNumber;
        this.countDownSkill = skillsIndex.speedlimit;
        this.damage = skillsIndex.damage;
    }
}
