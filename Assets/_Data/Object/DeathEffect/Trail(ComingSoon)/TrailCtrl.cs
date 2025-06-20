using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrailCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected SpriteRenderer sprite;
    public SpriteRenderer Sprite => sprite;
    [SerializeField] protected ObjLookAtPLayer objLookAtPLayer;
    public ObjLookAtPLayer ObjLookAtPLayer => objLookAtPLayer;


    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadModel();
        this.LoadObjLookAtPLayer();
    }
    protected virtual void LoadObjLookAtPLayer()
    {
        if (this.objLookAtPLayer != null) return;
        this.objLookAtPLayer = transform.GetComponentInChildren<ObjLookAtPLayer>();
        Debug.Log(transform.name + ": LoadObjLookAtPLayer", gameObject);
    }
    protected virtual void LoadModel()
    {
        if (this.sprite != null) return;
        this.sprite = transform.Find("Model").GetComponent<SpriteRenderer>();
        Debug.Log(transform.name + ": LoadModel", gameObject);
    }
}
