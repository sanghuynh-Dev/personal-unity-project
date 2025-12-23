using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewUpgrade" , menuName = "SO/UpgradeData")]
public class ButtonUpgradeSo : ScriptableObject
{
    public float statLevelUp;
    public string upgradeName;
    public Sprite icon;
    public List<string> prices;
}
