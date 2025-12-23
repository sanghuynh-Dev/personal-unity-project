using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AvatarChar : MonoBehaviourCtrl
{
    [SerializeField] protected Animator animator;
    [SerializeField] protected bool condition = false;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadAnimator();
    }

    protected virtual void LoadAnimator()
    {
        if (this.animator != null) return;
        this.animator = transform.GetComponent<Animator>();
    }

    public virtual void ChangeAvatar(CharacterDataSO characterDataSO)
    {
        string path = "Animations/" + characterDataSO.characterName + "/SelectChar/" + characterDataSO.characterName +"_Animator_SelectChar";
        RuntimeAnimatorController controller = Resources.Load<RuntimeAnimatorController>(path);
        if (controller == null) return;
        this.animator.runtimeAnimatorController = controller;
        CancelInvoke(nameof(this.SetTimeAnimation));
        InvokeRepeating(nameof(this.SetTimeAnimation), 0.1f, 3f);
    }

    protected virtual void SetTimeAnimation()
    {
        if (!this.condition)
        {
            this.animator.SetFloat("isRunning", 1f);
            this.condition = !this.condition;
        }
        else
        {
            this.animator.SetFloat("isRunning", 0f);
            this.condition = !this.condition;
        }
    }
}
