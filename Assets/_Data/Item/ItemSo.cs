using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="Item" , menuName ="SO/ItemSo")]
public class ItemSo : ScriptableObject
{
    public ItemCode itemCode;
    public string itemName = "item";
    public float ExperienceNumber = 15f;
}
