using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemFollowPlayer : MonoBehaviourCtrl
{
    [SerializeField] protected Transform player;
    [SerializeField] protected AnimationCurve speedCurve;
    [SerializeField] protected float speed = 15f;
    [SerializeField] protected float duration = 1f;
    [SerializeField] protected float timePasses = 0f;
    [SerializeField] protected float radius = 0.5f;
   
    protected bool alreadyAdded = false;
    protected override void OnEnable()
    {
        base.OnEnable();
        //StartCoroutine(this.FollowPlayer());
        this.timePasses = 0f;
        this.alreadyAdded = false;
    }
    protected virtual void Update()
    {
        this.FollowPlayer();
    }
    protected virtual void FollowPlayer()
    {
        this.player = PlayerHolder.Instance.GetObj();
        timePasses += Time.deltaTime;
        float curveValue = speedCurve.Evaluate(timePasses / this.duration);
        float currentSpeed = this.speed * curveValue;
        transform.parent.position = Vector2.MoveTowards(transform.parent.position, this.player.position, currentSpeed * Time.deltaTime);
        this.CanPickUpItem();
    }

    protected virtual void CanPickUpItem()
    {
        if (!this.alreadyAdded)
        {
            float dist = Vector2.Distance(transform.parent.position, this.player.position);
            if (dist <= this.radius)
            {
                this.PlaySoundSFX();
                this.Event();
                this.alreadyAdded = true;
            }
        }
    }
    
    protected virtual void PlaySoundSFX()
    {
        Transform sound = SoundSpawner.Instance.Spawn(transform.parent.name, Vector3.zero, Quaternion.identity);

        if (sound != null)
        {
            sound.gameObject.SetActive(true);
        }
    }

    protected virtual void Event() { }
   
}
