using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnSlash : MonoBehaviourCtrl
{
    [SerializeField] protected float countDownSkill = 3f;

    protected override void Start()
    {
        base.Start();
        StartCoroutine(this.TimeCountDown());
    }

    protected virtual IEnumerator TimeCountDown()
    {
        while (true)
        {
            yield return new WaitForSeconds(this.SetCountDownSkill());
            this.MeleeAttack();
        }
    }

    protected virtual float SetCountDownSkill()
    {
        this.countDownSkill = GameManager.Instance.SkillCtrl.BasicAttack.countDownSkill;
        return this.countDownSkill;
    }
    protected virtual void MeleeAttack()
    {
        string namePrefabs = this.GetNamePrefabs();
        Vector3 pos = transform.position;
        Quaternion rot = transform.rotation;
        Transform prefab = SlashSpawner.Instance.Spawn(namePrefabs, pos, rot);
        prefab.gameObject.SetActive(true);
    }

    protected virtual string GetNamePrefabs()
    {
        string name = PlayerHolder.Instance.nameChar;
        return name;
    }
}
