using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;

[Serializable] 
public class ShopUpgradeData
{
    public List<StatData> stats = new List<StatData>()
    {
        new StatData() { name = "HP", level = 0 },
        new StatData() { name = "ATK", level = 0 },
        new StatData() { name = "Speed", level = 0 },
        new StatData() { name = "PickupRange", level = 0 },
        new StatData() { name = "Haste", level = 0 },
    };
    public int coins;
}
