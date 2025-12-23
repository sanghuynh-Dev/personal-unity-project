using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UITest : MonoBehaviourCtrl
{
    [SerializeField] protected List<Transform> skills = new();

    protected override void Start()
    {
        base.Start();
        this.AddSkill();
    }
   
    protected virtual void AddSkill()
    {
        this.skills = UIButtonSkillSpawner.Instance.GetListObj();
    }
}
