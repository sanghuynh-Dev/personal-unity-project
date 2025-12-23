using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class MasterAudio : SliderCtrl
{
    protected override void Start()
    {
        base.Start();
        if(PlayerPrefs.HasKey(transform.name + "Volume"))
        {
            this.LoadVolume();
        }
    }
    protected override void ChangeValue(float value)
    {
        float volume = this.slider.value;
        AudioManager.Instance.AudioMixer.SetFloat( transform.name, Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat(transform.name + "Volume", volume);
    }

    private void LoadVolume()
    {
        this.slider.value = PlayerPrefs.GetFloat(transform.name + "Volume");

        this.ChangeValue(0);
    }
}
