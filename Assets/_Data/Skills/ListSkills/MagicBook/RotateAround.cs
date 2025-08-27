using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateAround : MagicBookAbstract
{
    [SerializeField] protected Transform objToRotate;
    [SerializeField] protected Transform centerObj;
    [SerializeField] protected float radius = 5f;       
    [SerializeField] protected float rotationSpeed = 500f; 

    private float angle = 0f; 

    protected virtual void Update()
    {
        this.RotateBookAroundCenter();
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadObjToRotate();
        this.LoadCenterObj();
    }
    protected virtual void LoadObjToRotate()
    {
        this.objToRotate = this.transform.parent;
    }
    protected virtual void LoadCenterObj()
    {
        this.centerObj = this.magicBookCtrl.CharCtrl.GetObj();
    }
    protected virtual void RotateBookAroundCenter()
    {
        angle += rotationSpeed * Time.deltaTime;
        float angleInRadians = angle * Mathf.Deg2Rad;

        float x = centerObj.position.x + Mathf.Cos(angleInRadians) * radius;
        float y = centerObj.position.y + Mathf.Sin(angleInRadians) * radius;


        objToRotate.position = new Vector2(x, y);
    }
    public virtual void SetAngle(float angle)
    {
        this.angle = angle;
    }
    //protected virtual void SetSpeedWithLevelCurrent()
    //{
    //    int levelCurrent = GameManager.Instance.SkillCtrl.MagicBook.LevelCurrent;
    //    this.rotationSpeed = GameManager.Instance.SkillCtrl.MagicBook.SkillSo.listUpgrade[levelCurrent - 1].speedlimit;
    //}
}
