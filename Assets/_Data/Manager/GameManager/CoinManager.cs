using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    [SerializeField] protected int coin = 0;
    public int Coin => coin;
    public int coinLootBetl;

    public virtual void AddCoins(int add)
    {
        this.coin += add;
    }
    public virtual void AddCoinsLootBetl(int add)
    {
        this.coinLootBetl += add;
    }

    public virtual int TotalCoins()
    {
        int total = this.coin + this.coinLootBetl;
        return total;
    }
}
