using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreasureMap : GearStatCtrl
{
    [Header("Treasure Map Stat")]
    [SerializeField] protected float distancePerCoin = 30f;

    [SerializeField] protected Vector3 lastPosition;
    [SerializeField] protected float traveledDistance;

    protected override void Start()
    {
        this.lastPosition = transform.position;
    }

    protected virtual void Update()
    {
        this.CalculateDistance();
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        this.gearCtrl.LoadTreasureMap();
    }
    protected virtual void CalculateDistance()
    {
        float distanceThisFrame = Vector3.Distance(transform.position, this.lastPosition);
        this.traveledDistance += distanceThisFrame;
        this.lastPosition = transform.position;

        while (this.traveledDistance >= this.distancePerCoin)
        {
            this.traveledDistance -= this.distancePerCoin;
            this.gearCtrl.GameManager.CoinManager.AddCoins(this.levelCurrent);
        }
    }
    public override void SetIndex(SkillsStat skillsIndex)
    {
        base.SetIndex(skillsIndex);
        this.distancePerCoin = skillsIndex.distance;
    }
}
