using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BreadMoveModel : MonoBehaviourCtrl
{
    [SerializeField] protected float posY;
    [SerializeField] protected Vector3 posNext = Vector3.zero;
    [SerializeField] protected Vector3 posStart;
    [SerializeField] protected AnimationCurve curve;
    public float duration = 1f;
    public float speed;
    protected override void OnEnable()
    {
        base.OnEnable();
        transform.localPosition = Vector3.zero;
        this.SetPosY();
        StartCoroutine(this.MoveY());
        
    }
    protected virtual IEnumerator MoveY()
    {
        this.speed = 0f;
        this.posStart = transform.localPosition;
        yield return new WaitForSeconds(0.1f);
        while (this.speed < this.duration)
        {
            this.speed += Time.deltaTime;
            float currentTime = Mathf.Clamp01(this.speed / this.duration);
            float curveValue = this.curve.Evaluate(currentTime);
            transform.localPosition = Vector3.Lerp(this.posStart, this.posNext, curveValue);
            yield return null;
        }
        transform.localPosition = this.posNext;
    }
    protected virtual void SetPosY()
    {
        Vector3 pos = transform.localPosition;
        pos.y = this.posY;
        transform.localPosition = pos;
    }
}
