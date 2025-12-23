using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeepModelUpright : MonoBehaviourCtrl
{
    //protected override void OnEnable()
    //{
    //    transform.rotation = Quaternion.identity;
    //}
    void LateUpdate()
    {
        transform.rotation = Quaternion.identity;
    }
}
