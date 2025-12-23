using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSpawner : MonoBehaviourCtrl
{
    [SerializeField] protected Transform playerHolder;
    protected override void Awake()
    {
        base.Awake();
        this.SpawnPlayer();
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadPlayerHolder();
    }
    protected virtual void LoadPlayerHolder()
    {
        if (this.playerHolder != null) return;
        this.playerHolder = GameObject.Find("PlayerHolder").transform;
    }
    
    protected virtual void SpawnPlayer()
    {

        string selectName = PlayerPrefs.GetString("SelectedCharacter");

        var characters = Resources.LoadAll<CharacterDataSO>("ShootableObject/CharacterData");

        foreach (var SO in characters)
        {
            if (SO.name == selectName)
            {
                GameObject prefab = Instantiate(SO.prefab, Vector2.zero, Quaternion.identity);
                prefab.name = SO.characterName;
                prefab.transform.SetParent(this.playerHolder);
                break;
            }
        }
    }
}
