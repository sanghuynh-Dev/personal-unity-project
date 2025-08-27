using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "CharacterDataSO", menuName = "Characters/CharacterDataSO")]
public class CharacterDataSO : ScriptableObject
{
    public string characterName;
    public Sprite icon;
    public GameObject prefab;
    public bool isUnlocked;
    public int maxHp;
    public int damage;
    public float moveSpeed;
}
