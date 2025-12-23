using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHolder : MonoBehaviourCtrl
{
    protected static PlayerHolder instance;
    public static PlayerHolder Instance => instance;

    public string nameChar;
    protected override void Awake()
    {
        base.Awake();
        if (PlayerHolder.instance != null) Debug.Log("only one singleton");
        PlayerHolder.instance = this;
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.GetNameChar();
    }
    protected virtual void GetNameChar()
    {
        foreach (Transform child in transform)
        {
            this.nameChar = child.name;
        }
    }
    public virtual Transform GetObj()
    {
        foreach (Transform child in transform)
        {
            return child;
        }
        return null;
    }
    public virtual Vector3 GetRandomPointAroundPlayer(int rangeSpawnX, int rangeSpawnY)
    {
        Transform player = this.GetObj();
        float randX = Random.Range(-rangeSpawnX, rangeSpawnX);
        float randY = Random.Range(-rangeSpawnY, rangeSpawnY);

        Vector3 spawnPos = player.position + new Vector3(randX, randY, 0f);
        return spawnPos;
    }
}
