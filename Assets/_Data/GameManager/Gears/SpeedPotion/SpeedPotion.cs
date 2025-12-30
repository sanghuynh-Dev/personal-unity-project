using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpeedPotion : GearStatCtrl
{
    [SerializeField] protected float timeSpeedBoost = 3f;
    [SerializeField] protected float speedBoostValue;
    public bool isSpeedBoosting = false;
    public float timeCurrent;

    protected virtual void Update()
    {
        this.TimeCountDown();
    }
    protected virtual void TimeCountDown()
    {
        

        if (!isSpeedBoosting)
        {
            this.timer += Time.deltaTime;
            if (this.timer >= this.countDownSkill) StartSpeedBoost();
        }

        if (isSpeedBoosting)
        {
            this.timeCurrent -= Time.deltaTime;
            if (this.timeCurrent <= 0f)
            {
                StopSpeedBoost();
            }
        }
    }

    protected virtual void StartSpeedBoost()
    {
        this.SetBoostValueByLevel();
        CharCtrl charCtrl = PlayerHolder.Instance.GetObj().GetComponent<CharCtrl>();
        charCtrl.CharMovement.IncreaseSpeed(this.speedBoostValue);
        this.SpawnIcon();
        this.isSpeedBoosting = true;
        this.timeCurrent = this.timeSpeedBoost;
        this.timer = 0f;
    }
    protected virtual void StopSpeedBoost()
    {
        CharCtrl charCtrl = PlayerHolder.Instance.GetObj().GetComponent<CharCtrl>();
        charCtrl.CharMovement.ReduceSpeed(this.speedBoostValue);

        this.isSpeedBoosting = false;
    }

    protected virtual void SetBoostValueByLevel()
    {
        CharCtrl charCtrl = PlayerHolder.Instance.GetObj().GetComponent<CharCtrl>();
        float speedValue = (this.levelCurrent / 10f) * charCtrl.CharacterDataSO.moveSpeed;
        this.speedBoostValue = speedValue;
    }

    protected virtual void SpawnIcon()
    {
        Transform prefab = IconSpawner.Instance.Spawn(transform.name, Vector3.zero, Quaternion.identity);
        prefab.gameObject.SetActive(true);
    }
}
