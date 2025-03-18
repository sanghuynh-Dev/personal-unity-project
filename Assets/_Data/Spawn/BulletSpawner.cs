using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletSpawner : Spawner
{
    protected static BulletSpawner instance;
    public static BulletSpawner Instance => instance;

    public string bulletName = "Bullet_1";
    public string bulletName1 = "BulletPiercing";
    protected override void Awake()
    {
        base.Awake();
        if (BulletSpawner.instance != null) Debug.Log("only one singleton");
        BulletSpawner.instance = this;
    }


}
