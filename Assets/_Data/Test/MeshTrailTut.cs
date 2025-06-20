using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeshTrailTut : MonoBehaviourCtrl
{
    [SerializeField] protected float activeTime = 2f;

    [SerializeField] protected float meshRefreshRate = 0.1f;
    [SerializeField] protected float rate = 0.1f;
    [SerializeField] protected float valueColor = 1f;
    [SerializeField] protected float goal = 0f;
    [SerializeField] protected bool isTrailActive;
    [SerializeField] protected SpriteRenderer spriteRenderer;
    [SerializeField] protected Transform holder;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !this.isTrailActive)
        {
            this.isTrailActive = true;
            StartCoroutine(ActivateTrail(activeTime));
        }
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadHolder();
    }

    protected virtual void LoadHolder()
    {
        if (this.holder != null) return;
        this.holder = DamagePopupSpawner.Instance.Holder;
        Debug.Log(transform.name + ": LoadHolder", gameObject);
    }
    protected virtual IEnumerator ActivateTrail(float activeTime)
    {
        while(activeTime > 0)
        {
            activeTime -= this.meshRefreshRate;

            if (this.spriteRenderer == null)
                this.spriteRenderer = transform.GetComponentInChildren<SpriteRenderer>();
            this.CreateTrail();
            yield return new WaitForSeconds(this.meshRefreshRate);
        }

        yield return this.isTrailActive = false;
    } 

    protected virtual void CreateTrail()
    {
        GameObject obj = new GameObject();
        obj.transform.SetPositionAndRotation(transform.position, transform.rotation);
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();

        sr.sprite = this.spriteRenderer.sprite;
        Color color = sr.color;
        color.a = 0.5f;
        sr.color = color;

        this.Fade(sr);
        Destroy(obj, 3f);
        obj.transform.parent = this.holder;
    }

    protected virtual IEnumerator Fade(SpriteRenderer objComponent)
    {
        float value = 1f;
        while(value > goal)
        {
            value -= this.rate;
            Color color = objComponent.color;
            color.a = Mathf.Lerp(1f, 0f, value / this.goal);
            objComponent.color = color;
            yield return new WaitForSeconds(0.05f);
        }
    }

}
