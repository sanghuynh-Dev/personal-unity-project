using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonoBehaviourCtrl : MonoBehaviour
{
    protected virtual void Awake()
    {
        this.LoadComponents();
    }
    protected virtual void Reset()
    {
        this.LoadComponents();
    }
    protected virtual void LoadComponents()
    {

    }
    protected virtual void AddOnClickEvent()
    {

    }
    protected virtual void Start()
    {
        this.LoadComponents();
    }
    protected virtual void OnEnable()
    {
       
    }
    protected virtual void OnDisable()
    {

    }
}
