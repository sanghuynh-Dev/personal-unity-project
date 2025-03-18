using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillSpawner : Spawner
{
    protected static SkillSpawner instance;
    public static SkillSpawner Instance => instance;

    public string magicBook = "MagicBook";
    public string bulletPiercing = "BulletPiercing";
    public string ArrowOfJudgement = "ArrowOfJudgement";
    protected override void Awake()
    {
        base.Awake();
        if (SkillSpawner.instance != null) Debug.Log("only one singleton");
        SkillSpawner.instance = this;
    }


}
