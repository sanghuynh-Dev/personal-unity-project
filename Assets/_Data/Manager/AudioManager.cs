using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : SingletonCtrl<AudioManager>
{
    [SerializeField] protected AudioMixer audioMixer;
    public AudioMixer AudioMixer => audioMixer;
    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
    }

    protected override void Start()
    {
        base.Start();
        this.LoadVolume();
    }
    protected virtual void LoadVolume()
    {
        AudioMixerGroup[] groups = audioMixer.FindMatchingGroups("");
        foreach(var group in groups)
        {
            string nameGroup = group.name;
            if (nameGroup == null) continue;
            this.ChangeValue(nameGroup);
        }
    }
    protected virtual void ChangeValue(string name)
    {
        float volume = PlayerPrefs.GetFloat(name + "Volume");
        this.audioMixer.SetFloat(name, Mathf.Log10(volume) * 20);
    }
}
