using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName ="ShootableObject",menuName ="SO/ShootableObject")]
public class ShootableObjectSO : ScriptableObject
{
    public Sprite avatar;
    public string nameObj = "ShootableObject";
    public TypeCode typeCode;
    public float maxHp = 4f;
    public float damage = 4f;
    public float moveSpeed = 4f;
    public int typeOfEXP;
    public List<ItemDropRate> dropList;
}



