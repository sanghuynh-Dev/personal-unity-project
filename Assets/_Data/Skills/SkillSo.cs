using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SkillSo",menuName ="SO/SkillSo")]
public class SkillSo : ScriptableObject
{
    public Sprite image;
    public int levelMax = 5;
    public List<SkillsIndex> listUpgrade;
}
