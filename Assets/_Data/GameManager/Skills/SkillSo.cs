using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SkillSo",menuName ="SO/SkillSo")]
public class SkillSo : ScriptableObject
{
    public Sprite image;
    public SkillCode skillCode;
    public int levelMax = 7;
    public List<SkillsStat> listUpgrade;
}
