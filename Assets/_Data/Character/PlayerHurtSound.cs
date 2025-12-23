using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHurtSound : SoundCtrl
{
    public override void PlaySound()
    {
        this.audioSource.Play();
    }
}
