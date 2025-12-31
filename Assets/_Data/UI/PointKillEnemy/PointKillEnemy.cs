using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PointKillEnemy : MonoBehaviour
{
    [SerializeField] protected int kills = 0;
    public int Kills => kills;

    public virtual void AddKills(int add)
    {
        this.kills += add;
    }
}
