using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JadeStaff : Skill_IndexCtrl
{
    [SerializeField] protected float speedPerShoot = 0.5f;
    [SerializeField] protected float timePasses;
    [SerializeField] protected int jadeStaffNumber;
    [SerializeField] protected int countJadeStaff;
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
        if (Input.GetKeyDown(KeyCode.Space))
        {
            this.SpawnArrow();
        }
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        //this.LoadEndPoint();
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
        this.countJadeStaff++;
        prefab.gameObject.SetActive(true);
        //ControlLook controlLook = prefab.GetComponentInChildren<ControlLook>();
        //controlLook.Disable();

    }
    //protected virtual void LoadEndPoint()
    //{
    //    foreach(Transform child in transform)
    //    {
    //        this.endPoint = child.transform; 
    //    }
    //}
    public override string GetNameRes()
    {
        return transform.name;
    }

    protected virtual bool CheckIsReady()
    {
        if (this.countJadeStaff < this.jadeStaffNumber) return this.isReady = true;
        return this.isReady = false;
    }
    protected virtual void ResetArrow()
    {
        if (this.countJadeStaff >= this.jadeStaffNumber) this.countJadeStaff = 0;
    }
    public override void SetIndex(SkillsIndex skillsIndex)
    {
        this.jadeStaffNumber = skillsIndex.objNumber;
        this.countDownSkill = skillsIndex.speedlimit;
        this.damage = skillsIndex.damage;
    }
}
