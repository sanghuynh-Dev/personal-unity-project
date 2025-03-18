using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonoBehaviourCtrl : MonoBehaviour
{
   protected virtual void Awake()
    {
        this.LoadComponent();
    }
   protected virtual void Reset()
    {
        this.LoadComponent();
    }
   protected virtual void LoadComponent()
    {

    }
    protected virtual void Start()
    {

    }
    protected virtual void OnEnable()
    {
       
    }
}
