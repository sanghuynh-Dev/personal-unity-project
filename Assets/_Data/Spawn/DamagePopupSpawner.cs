using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamagePopupSpawner : Spawner
{
    protected static DamagePopupSpawner instance;
    public static DamagePopupSpawner Instance => instance;

    public string objName = "DamagePopup";
    protected override void Awake()
    {
        base.Awake();
        if (DamagePopupSpawner.instance != null) Debug.Log("only one singleton");
        DamagePopupSpawner.instance = this;
    }
}
