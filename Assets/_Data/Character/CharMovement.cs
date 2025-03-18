using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharMovement : MonoBehaviourCtrl
{

    [SerializeField] protected float speed = 4f;

    protected virtual void FixedUpdate()
    {
        this.SetVector();
    }

    protected virtual void SetVector()
    {
        Vector3 vector = InputManager.Instance.Vector;
        if (vector.x != 0 || vector.y != 0) this.CharMove(vector);
    }
    protected virtual void CharMove(Vector3 vector)
    {
        Vector3 currentPos = new Vector3(vector.x, vector.y,0).normalized * this.speed * Time.fixedDeltaTime;
        transform.parent.position += currentPos;
    }

    public virtual void IncreaseSpeed(float bonusSpeed)
    {
        this.speed += bonusSpeed;
    }
}
