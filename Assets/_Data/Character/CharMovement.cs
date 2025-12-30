using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharMovement : MonoBehaviourCtrl
{
    [SerializeField] protected CharCtrl charCtrl;
    [SerializeField] protected Rigidbody2D rb;
    [SerializeField] protected float speed = 4f;

    protected override void Start()
    {
        base.Start();
        this.SetSpeedWhenStart();
    }
    protected virtual void FixedUpdate()
    {
        this.SetVector();
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCharCtrl();
    }
    protected virtual void LoadCharCtrl()
    {
        if (this.charCtrl != null) return;
        this.charCtrl = transform.parent.GetComponent<CharCtrl>();
        Debug.Log(transform.name + ": LoadCharCtrl", gameObject);
    }

    protected virtual void SetVector()
    {
        Vector2 vector = InputManager.Instance.Vector;
        if (vector != Vector2.zero) this.CharMove(vector);
        else rb.velocity = Vector3.zero;
    }
    protected virtual void SetSpeedWhenStart()
    {
        this.speed = charCtrl.CharacterDataSO.moveSpeed;
        int level = ShopUpgradeManagerInRun.Instance.GetLevel("Speed");
        float bonus = Mathf.Round((this.speed + (level * 0.1f)) * 10f) / 10f;
        this.speed = bonus;
    }
    protected virtual void CharMove(Vector2 vector)
    {
        rb.velocity = vector.normalized * speed;
    }

    public virtual void IncreaseSpeed(float bonusSpeed)
    {
        this.speed += bonusSpeed;
    }
    public virtual void ReduceSpeed(float bonusSpeed)
    {
        this.speed -= bonusSpeed;
    }
}
