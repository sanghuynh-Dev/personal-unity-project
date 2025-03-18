using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ObjShooting : MonoBehaviourCtrl
{
    [SerializeField] protected float timeDelay = 1f;
    [SerializeField] protected float timer = 1f;
    protected bool isShooting = false;

    protected virtual void Update()
    {
        this.IsShooting();
    }
    protected virtual void FixedUpdate()
    {
        this.Shooting();
    }
    protected virtual void Shooting()
    {
        if (!this.IsShooting()) return;

        this.timer += Time.fixedDeltaTime;
        if (this.timer < this.timeDelay) return;
        this.timer = 0.8f;

        string nameBullet = BulletSpawner.Instance.bulletName;
        Vector3 pos = transform.position;
        Quaternion rot = transform.rotation;
        Transform bullet = BulletSpawner.Instance.Spawn(nameBullet, pos, rot);
        bullet.gameObject.SetActive(true);

    }

    protected abstract bool IsShooting();

}
