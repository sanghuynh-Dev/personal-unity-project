using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JadeStaffFlyDirection : MonoBehaviourCtrl
{
    [SerializeField] protected JadeStaffCtrl jadeStaffCtrl;
    public JadeStaffCtrl JadeStaffCtrl => jadeStaffCtrl;

    [SerializeField] protected Vector3 direction = Vector3.right;
    [SerializeField] protected float speed = 30f;
    [SerializeField] protected Transform player;
    public AnimationCurve curvePhase1;
    public AnimationCurve curvePhase2;
    public float duration = 2f;
    public float speedRotateLimit = 0.1f;

    public float elapsedTimePhase1;
    public float elapsedTimePhase2;
    public bool conditionMove;

    protected override void OnEnable()
    {
        base.OnEnable();
        this.conditionMove = true;
        this.speed = 30f;
        this.elapsedTimePhase1 = 0f;
        this.elapsedTimePhase2 = 0f;
    }

    protected virtual void Update()
    {
        this.MovingPhase1();
        this.MovingPhase2();
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadJadeStaffCtrl();
        this.LoadPlayer();
    }
    protected virtual void LoadJadeStaffCtrl()
    {
        if (this.jadeStaffCtrl != null) return;
        this.jadeStaffCtrl = transform.parent.GetComponent<JadeStaffCtrl>();
        Debug.Log(transform.name + ": LoadJadeStaffCtrl", gameObject);
    }
    protected virtual void LoadPlayer()
    {
        if (this.player != null) return;
        this.player = GameObject.FindGameObjectWithTag("Player").transform;
        Debug.Log(transform.name + ": LoadPlayer", gameObject);
    }
    protected virtual void MovingPhase1()
    {
        if (this.conditionMove == true)
        {
            this.elapsedTimePhase1 += Time.deltaTime;
            float t = this.elapsedTimePhase1 / duration;
            float c = this.curvePhase1.Evaluate(t);

            this.Moving(c);
            if (this.elapsedTimePhase1 >= this.speedRotateLimit) this.ControlRotate();
            if (this.elapsedTimePhase1 >= duration) this.SetDuration();
        }
       
    }

    protected virtual void MovingPhase2()
    {
        if (conditionMove == false)
        {
            this.elapsedTimePhase2 += Time.deltaTime;
            if (this.elapsedTimePhase2 >= this.duration) this.speed = 20f;
            float t = this.elapsedTimePhase2 / this.duration;
            float c = this.curvePhase2.Evaluate(t);

            this.Moving(c);
            if (this.elapsedTimePhase2 >= this.speedRotateLimit) this.ControlRotate();
        }

    }

    protected virtual void ControlRotate()
    {
        this.jadeStaffCtrl.ControlLook.Disable();
    }
    protected virtual void Moving(float ControlSpeed)
    {
        transform.parent.Translate(this.direction * speed * ControlSpeed * Time.deltaTime);
    }
    protected virtual void SetDuration()
    {
        this.conditionMove = false;
        this.jadeStaffCtrl.ControlLook.SwitchLook();
    }
    //protected virtual bool CheckDistance()
    //{
    //    float distance = Vector3.Distance(transform.position, this.player.position);
    //    if (distance >= this.distanceLimit) return true;
    //    return false;
    //}
}
