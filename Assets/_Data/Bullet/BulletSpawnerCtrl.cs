using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletSpawnerCtrl : MonoBehaviourCtrl
{
    [SerializeField] protected CharCtrl charCtrl;
    public CharCtrl CharCtrl => charCtrl;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadCharCtrl();
    }

    protected virtual void LoadCharCtrl()
    {
        if (this.charCtrl != null) return;
        this.charCtrl = GameObject.FindGameObjectWithTag("Player").GetComponent<CharCtrl>();
        Debug.Log(transform.name + ": LoadCharCtrl", gameObject);
    }
}
