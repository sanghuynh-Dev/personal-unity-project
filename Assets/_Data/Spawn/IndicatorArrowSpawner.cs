using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IndicatorArrowSpawner : Spawner
{
    protected static IndicatorArrowSpawner instance;
    public static IndicatorArrowSpawner Instance => instance;

    public string nameObj = "IndicatorArrow";
    protected override void Awake()
    {
        base.Awake();
        if (IndicatorArrowSpawner.instance != null) Debug.Log("only one singleton");
        IndicatorArrowSpawner.instance = this;
    }


}
