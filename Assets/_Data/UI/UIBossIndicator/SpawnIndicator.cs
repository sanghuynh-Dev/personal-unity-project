using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnIndicator : IndicatorArrowCtrlAbstract
{
    [SerializeField] protected int arrowNumber;
    [SerializeField] public int ArrowNumber => arrowNumber;
    protected virtual void Update()
    {
        this.SpawnIndicatorArrow();
    }

    protected virtual void SpawnIndicatorArrow()
    {
        List<Transform> _itemSoCtrl = ItemSpawner.Instance.ItemSoCtrl;
        foreach (Transform child in _itemSoCtrl)
        {
            if (!this.IsOutsideCamera(child)) return;
            if (this.IsCountEnough()) return;
            RectTransform prefab = (RectTransform)IndicatorArrowSpawner.Instance.Spawn("IndicatorArrow", Vector3.zero, Quaternion.identity);
            BossIndicator itemIndicator = prefab.GetComponent<BossIndicator>();
            itemIndicator.GetItemPos(child);
            this.arrowNumber++;
            prefab.gameObject.SetActive(true);
        }
        
    }
    public virtual bool IsOutsideCamera(Transform obj)
    {
        Camera mainCamera = this.indicatorArrowCtrl.mainCamera;
        Transform bossTransform = obj;
        Vector3 bossScreenPos = mainCamera.WorldToViewportPoint(bossTransform.position);
        bool isOffScreen = bossScreenPos.x < 0 || bossScreenPos.x > 1 || bossScreenPos.y < 0 || bossScreenPos.y > 1;
        return isOffScreen;
    }

    protected virtual bool IsCountEnough()
    {
        List<Transform> _itemSoCtrl = ItemSpawner.Instance.ItemSoCtrl;
        if (this.arrowNumber >= _itemSoCtrl.Count) return true;
        return false;
    }
    protected virtual string GetNamePrefab()
    {
        string name = IndicatorArrowSpawner.Instance.name;
        return name;
    }
    public virtual void DeductArrowNumber(int number)
    {
        this.arrowNumber -= number;
    }
}
