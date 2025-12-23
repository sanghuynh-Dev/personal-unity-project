using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScaleModel : MonoBehaviourCtrl
{
    [SerializeField] protected float speed = 5f;
    [SerializeField] protected float limitScale = 20f;
    protected override void OnEnable()
    {
        base.OnEnable();
        transform.parent.localScale = new Vector3(0, 0, 0);
        StartCoroutine(this.ScaleUp());
    }

    protected virtual IEnumerator ScaleUp()
    {
        while (true)
        {
            if(transform.parent.localScale.x <= this.limitScale)
            {
                float delta = speed * Time.deltaTime;
                transform.parent.localScale += new Vector3(delta, delta, 0);
            }
            if (transform.parent.localScale.x >= this.limitScale) SkillSpawner.Instance.Despawn(transform.parent);
            yield return null;
        }
      
    }
}
