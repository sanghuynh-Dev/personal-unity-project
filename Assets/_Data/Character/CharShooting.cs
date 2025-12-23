using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharShooting : MonoBehaviourCtrl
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
            yield return StartCoroutine(this.ShooterAttack());
        }
    }

    protected virtual float SetCountDownSkill()
    {
        this.countDownSkill = GameManager.Instance.SkillCtrl.BasicAttack.countDownSkill;
        return this.countDownSkill;
    }
    protected virtual IEnumerator ShooterAttack()
    {
        this.LockDirectionFire(true);
        string namePrefabs = this.GetNamePrefabs();
       
        for (int i = 0; i < 4; i++)
        {
            Vector3 pos = transform.position;
            Quaternion rot = transform.rotation;
            Transform prefab = BulletSpawner.Instance.Spawn(namePrefabs, pos, rot);
            prefab.gameObject.SetActive(true);
            yield return new WaitForSeconds(0.05f);
        }
        this.LockDirectionFire(false);
    }

    protected virtual void LockDirectionFire(bool condition)
    {
        ObjLookAtMouse objLookAtMouse = transform.parent.GetComponent<ObjLookAtMouse>();
        objLookAtMouse.enabled = !condition;
    }
    protected virtual string GetNamePrefabs()
    {
        string name = PlayerHolder.Instance.nameChar;
        return name;
    }
}
