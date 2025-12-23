using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RuneStone : GearStatCtrl
{
    [SerializeField] protected float percentExp;
    protected override void Start()
    {
        base.Start();
        InvokeRepeating(nameof(this.AddExperiencePerSecond), 0f, 1f);
    }
    protected virtual void AddExperiencePerSecond()
    {
        float Exp = this.gearCtrl.GameManager.Level.ExperienceToLevelup;
        float expPerSecond = Exp * this.percentExp;
        this.gearCtrl.GameManager.Level.GainExperience(expPerSecond);
    }
    public override void SetIndex(SkillsStat skillsIndex)
    {
        base.SetIndex(skillsIndex);
        this.percentExp = skillsIndex.percentExp;
    }
}
