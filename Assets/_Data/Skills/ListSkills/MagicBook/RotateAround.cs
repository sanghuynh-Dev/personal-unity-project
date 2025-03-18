using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateAround : MonoBehaviourCtrl
{
    [SerializeField] protected Transform objToRotate;
    [SerializeField] protected Transform centerObj;
    [SerializeField] protected float radius = 5f;       
    [SerializeField] protected float rotationSpeed = 30f; 

    private float angle = 0f; 

    protected virtual void Update()
    {
        this.RotateBookAroundCenter();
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
}
