using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisableSetting : MonoBehaviourCtrl
{
    protected override void Start()
    {
        base.Start();
        transform.gameObject.SetActive(false);
        transform.parent.gameObject.SetActive(false);
    }
}
