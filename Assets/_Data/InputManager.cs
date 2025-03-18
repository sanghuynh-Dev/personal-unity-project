using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : MonoBehaviourCtrl
{
    protected static InputManager instance;
    public static InputManager Instance => instance;
    [SerializeField] protected Vector3 mouseWorldPoint;
    public Vector3 MouseWorldPoint => mouseWorldPoint;

    [SerializeField] protected Vector3 vector;
    public Vector3 Vector => vector;
    [SerializeField] protected float firing;
    public float Firing => firing;

    protected override void Awake()
    {
        base.Awake();
        if (InputManager.instance != null) Debug.Log("only one singleton");
        InputManager.instance = this;
    }
    protected virtual void Update()
    {
        this.GetHotKey();
        this.GetFiring();
        this.GetMouse();
    }
    protected virtual void GetHotKey()
    {
        this.vector.x = Input.GetAxisRaw("Horizontal");
        this.vector.y = Input.GetAxisRaw("Vertical");
    }

    protected virtual void GetFiring()
    {
        this.firing = Input.GetAxis("Fire1");
    }
    protected virtual void GetMouse()
    {
        this.mouseWorldPoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);
    }
}
