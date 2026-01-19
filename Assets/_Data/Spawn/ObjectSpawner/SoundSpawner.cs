using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundSpawner : SpawnerSingleton<SoundSpawner>
{
    [SerializeField] protected float spawnSoundCooldown = 0.1f;
    private Dictionary<string, float> lastSpawnTime = new();

    // kiểm soát tiếng SFX khi spawn cùng lúc.
    public override Transform Spawn(string namePrefab, Vector3 pos, Quaternion Rot)
    {
        if (this.lastSpawnTime.TryGetValue(namePrefab, out float lastTime))
        {
            if (Time.time - lastTime < this.spawnSoundCooldown)
                return null; // chặn spawn
        }

        this.lastSpawnTime[namePrefab] = Time.time;

        Transform prefabSound = base.Spawn(namePrefab, pos, Rot);
        if(prefabSound != null)
        {
            AudioSource audio = prefabSound.GetComponentInChildren<AudioSource>();
            if(audio != null)
            {
                audio.volume = Mathf.Min(audio.volume, 0.7f); // clamp nhỏ lại
                audio.pitch = Random.Range(0.95f, 1.05f); // optional đỡ nhàm
            }
        }

        return prefabSound;
    }
}
