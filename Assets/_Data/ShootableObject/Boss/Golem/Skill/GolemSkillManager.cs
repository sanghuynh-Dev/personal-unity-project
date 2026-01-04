using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GolemSkillManager : BossGolemSkillCtrl
{
    [SerializeField] protected List<Transform> skills;
    [SerializeField] protected List<Transform> skillsUsed;
    //[SerializeField] private float duration = 30f;
    [SerializeField] private float cooldown = 15f;
    [SerializeField] private bool isCooldown = false;
    [SerializeField] protected float timer;
    public int phaseCurrent = 1;
    private Coroutine eventCall;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadListSkills();
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        this.eventCall = StartCoroutine(this.OnOffSkill());
        //if (this.eventCall != null) StopAllCoroutines(this.eventCall);
    }

    protected virtual IEnumerator OnOffSkill()
    {
        while (true)
        {
            if (!this.isCooldown)
            {
                yield return this.WaitFor(this.cooldown);

                this.StartSkill(this.OnSkill());
            }

            yield return null;
        }
    }

    protected virtual IEnumerator WaitFor(float time)
    {
        this.timer = time;
        while (timer > 0f)
        {
            timer -= Time.deltaTime;
            yield return null;
        }
    }

    protected virtual Transform OnSkill()
    {
        if (this.IsFullSkillInListUsed() == null) this.skillsUsed.Clear();
        return this.GetSkill();
    }
    protected virtual Transform GetSkill()
    {
        foreach (Transform skill in skills)
        {
            if (!this.IsSkillAtPhase2(skill)) continue;
            if (this.CheckSkillUsed(skill)) continue;
            this.skillsUsed.Add(skill);
            return skill;
        }
        return null;
    }
    protected virtual Transform IsFullSkillInListUsed()
    {
        foreach (Transform skill in skills)
        {
            if (!this.IsSkillAtPhase2(skill)) continue;
            if (this.CheckSkillUsed(skill)) continue;
            return skill;
        }
        return null;
    }
    protected virtual bool IsSkillAtPhase2(Transform obj)
    {
        GolemSkillManagerAbstract golemSkillManagerAbstract = obj.GetComponent<GolemSkillManagerAbstract>();
        if (golemSkillManagerAbstract.phase == this.phaseCurrent) return true;
        return false;
    }
    protected virtual void LoadListSkills()
    {
        if (this.skills.Count > 0) return;
        foreach (Transform skill in transform)
        {
            this.skills.Add(skill);
            skill.gameObject.SetActive(false);
        }
    }
    
    protected virtual bool CheckSkillUsed(Transform obj)
    {
        foreach (Transform skill in skillsUsed)
        {
            if (skill.name == obj.name) return true;
        }
        return false;
    }
    protected virtual void StartSkill(Transform skill)
    {
        this.isCooldown = true;
        skill.gameObject.SetActive(true);
        this.LoadComponents();
    }

    public virtual void EndSkill()
    {
        foreach (Transform skill in skillsUsed)
        {
            if (!skill.gameObject.activeSelf) continue;
            this.bossCtrl.AnimatonManger.Animator.speed = 1f;
            skill.gameObject.SetActive(false);
        }
        if (this.skills.Count <= 0) this.LoadListSkills();
        this.isCooldown = false;
    }
}
