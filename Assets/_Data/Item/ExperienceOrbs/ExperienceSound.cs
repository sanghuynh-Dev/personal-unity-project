using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExperienceSound : SoundCtrl
{
    protected override void OnEnable()
    {
        base.OnEnable();
        this.PlaySound();
    }

    public override void PlaySound()
    {
        if (this.audioSource == null) return;
        this.audioSource.Play();
    }

}
