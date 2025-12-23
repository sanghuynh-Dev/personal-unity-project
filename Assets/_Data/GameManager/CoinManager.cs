using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    [SerializeField] protected int coin = 0;
    public int Coin => coin;

    public virtual void AddCoins(int add)
    {
        this.coin += add;
    }
}
