using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JadeStaffDamageReceiver : DamageReceiver
{
    [SerializeField] protected JadeStaffCtrl jadeStaffCtrl;
    public JadeStaffCtrl JadeStaffCtrl => jadeStaffCtrl;
    public float controlHp;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadJadeStaffCtrl();
    }
    protected virtual void LoadJadeStaffCtrl()
    {
        if (this.jadeStaffCtrl != null) return;
        this.jadeStaffCtrl = transform.parent.GetComponent<JadeStaffCtrl>();
        Debug.Log(transform.name + ": LoadJadeStaffCtrl", gameObject);
    }

    protected virtual IEnumerator CreateVFX()
    {
        Vector3 pos = transform.position;
        string namePrefab = this.GetName();
        Transform prefab = VFXSpawner.Instance.Spawn(namePrefab, pos, Quaternion.identity);
        prefab.gameObject.SetActive(true);
        yield return 0;
    }
    protected virtual string GetName()
    {
        string namePrefab = VFXSpawner.Instance.SelectNamePrefab(transform.parent.name);
        return namePrefab;
    }

    protected override void ReBorn()
    {
        this.hp = this.controlHp;
    }
    protected override IEnumerator OnDeadStartCoroutine()
    {
        yield return StartCoroutine(this.CreateVFX());
        this.Despawn();
    }
    protected virtual void Despawn()
    {
        SkillSpawner.Instance.Despawn(transform.parent);
        this.isDead = false;
    }
}
