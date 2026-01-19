using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FpsManager : SingletonCtrl<FpsManager>
{
    [SerializeField] protected int fpsLimit = 60;

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = this.fpsLimit;
    }

  
}
