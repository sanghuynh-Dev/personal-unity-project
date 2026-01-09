using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class BGMManager : SingletonCtrl<BGMManager>
{
    [SerializeField] protected AudioSource audioSource;
    private string currentAddress;
    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadAudioSource();
    }
    protected virtual void LoadAudioSource()
    {
        if (this.audioSource != null) return;
        this.audioSource = transform.GetComponent<AudioSource>();
        Debug.Log(transform.name + ": LoadAudioSource", gameObject);
    }
    public void Play(string address)
    {
        if (this.currentAddress == address) return;
        this.currentAddress = address;
        Addressables.LoadAssetAsync<AudioClip>(address).Completed += handle =>
        {
            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                this.audioSource.clip = handle.Result;
                this.audioSource.Play();
            }
        };
    }
    public virtual void Stop()
    {
        this.audioSource.Stop();
        this.currentAddress = null;
    }
}
