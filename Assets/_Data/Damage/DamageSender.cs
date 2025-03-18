using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageSender : MonoBehaviourCtrl
{
    [SerializeField] protected float damage = 1f;
    public virtual void Send(Transform obj)
    {
        DamageReceiver damageReceiver = obj.GetComponentInChildren<DamageReceiver>();
        DamageFlash damageFlash = obj.GetComponentInChildren<DamageFlash>();
        if (damageReceiver == null) return;
        if (damageFlash == null) return;
       
        this.Send(damageReceiver);
        this.DamagePopupSpawn(obj);
        Debug.Log("Spawned object: " + obj.name + ", DamageFlash: " + damageFlash.gameObject.name);

        damageFlash.CallDamageFlash();
    }

    protected virtual void Send(DamageReceiver damageReceiver)
    {
        damageReceiver.Deduct(this.damage);

    }

    protected virtual Transform DamagePopupSpawn(Transform obj)
    {
        string objName = DamagePopupSpawner.Instance.objName;
        Vector3 pos = obj.position;
        pos.x += 1;
        Transform damagePopup = DamagePopupSpawner.Instance.Spawn(objName, pos, Quaternion.identity);
        DamagePopupAppear damagePopupAppear = damagePopup.GetComponentInChildren<DamagePopupAppear>();
        damagePopupAppear.Setup(this.damage);
        damagePopup.gameObject.SetActive(true);
      
        return damagePopup;
    }

}
