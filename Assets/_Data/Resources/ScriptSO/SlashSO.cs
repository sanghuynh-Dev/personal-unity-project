using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "SwordsMan_SlashFX", menuName = "Slash/SwordsMan_SlashFX")]
public class SlashSO : ScriptableObject
{
    public int damage = 10;
    public List<SkillsIndex> listUpgrades;
}
