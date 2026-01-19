using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : SingletonAndUpdate<InputManager>
{
    [SerializeField] protected Vector3 mouseWorldPoint;
    public Vector3 MouseWorldPoint => mouseWorldPoint;

    [SerializeField] protected Vector2 vector;
    public Vector2 Vector => vector;
    [SerializeField] protected float firing;
    public float Firing => firing;
    public event Action EscapeEvent;
    //public event Action OnAttack;
    public override void OnUpdate()
    {
        this.GetHotKey();
        //this.GetFiring();
        this.GetMouse();
        this.GetButton();
        //this.GetAttacking();
    }
    protected virtual void GetHotKey()
    {
        this.vector.x = Input.GetAxisRaw("Horizontal");
        this.vector.y = Input.GetAxisRaw("Vertical");
    }

    protected virtual void GetButton()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            EscapeEvent?.Invoke();
    }
    //protected virtual void GetAttacking()
    //{
    //    if (Input.GetMouseButtonDown(0))
    //        OnAttack?.Invoke();
    //}
    protected virtual void GetFiring()
    {
        this.firing = Input.GetAxis("Fire1");
    }
    protected virtual void GetMouse()
    {
        this.mouseWorldPoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);
    }

   
}
