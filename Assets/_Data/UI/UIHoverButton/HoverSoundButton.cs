using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class HoverSoundButton : HoverButton 
{
    [SerializeField] protected AudioSource hoverSound;
    protected override void OnHover()
    {
        if (this.hoverSound != null)
            hoverSound.Play();
    }
}
