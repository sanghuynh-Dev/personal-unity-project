using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnAround : MonoBehaviour
{
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            this.SpawnArrow();
        }
    }

    protected virtual void SpawnArrow()
    {
        string namePrefab = this.GetNameRes();
        Vector3 pos = transform.position;
        Quaternion rot = transform.rotation;
        Transform prefab = SkillSpawner.Instance.Spawn(namePrefab, pos, rot);
        prefab.gameObject.SetActive(true);
        //ControlLook controlLook = prefab.GetComponentInChildren<ControlLook>();
        //controlLook.Disable();

    }
    public virtual string GetNameRes()
    {
        return transform.name;
    }
}
