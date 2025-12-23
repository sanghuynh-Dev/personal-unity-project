using System.Collections.Generic;
using UnityEngine;

public class ItemSpawner : SpawnerSingleton<ItemSpawner>
{
    [SerializeField] protected List<Transform> itemSoCtrl;
    public List<Transform> ItemSoCtrl => itemSoCtrl;

    public int gameDropRate = 1;

    public virtual List<ItemDropRate> Drop(List<ItemDropRate> DropList,Vector3 pos,Quaternion rot , int typeExp)
    {
        List<ItemDropRate> dropItems = new List<ItemDropRate>();

        if (DropList.Count < 1) return dropItems;

        dropItems = this.DropItems(DropList);
        foreach(ItemDropRate item in dropItems)
        {
            ItemCode itemCode = item.itemSo.itemCode;
            Debug.Log("name: " + itemCode.ToString());
            Transform itemDrop = Spawn(itemCode.ToString(), pos, rot);
            if (itemCode.ToString() == "ExperienceOrbs") this.SelectTypeExp(itemDrop, typeExp);
            if (itemDrop == null) continue;
            itemDrop.gameObject.SetActive(true);
        }
        return dropItems;
    }

    protected virtual void SelectTypeExp(Transform item,int typeExp)
    {
        ExperienceOrbsCtrl experienceOrbsCtrl = item.GetComponent<ExperienceOrbsCtrl>();
        experienceOrbsCtrl.ExperiencePoint.LoadTypeEXP(typeExp);
    }

    protected virtual List<ItemDropRate> DropItems(List<ItemDropRate> dropList)
    {
        List<ItemDropRate> droppedItems = new List<ItemDropRate>();

        float rate, itemRate;
        int itemDropMore;
        foreach(ItemDropRate item in dropList)
        {
            rate = Random.Range(0, 1f);
            itemRate = item.dropRate / 100000f * this.gameDropRate;
            itemDropMore = Mathf.FloorToInt(itemRate);
            if(itemDropMore > 0)
            {
                itemRate -= itemDropMore;
                for(int i = 0; i < itemDropMore; i++)
                {
                    droppedItems.Add(item);
                }
            }

            if (rate < itemRate)
            {
                Debug.Log("DROPPED");
                droppedItems.Add(item);
            }

            //bool isStartToShow = GameManager.Instance.IsShow;
            if (GameManager.Instance.CheckIsShowDetailedInfo())
            {
                Debug.Log("ItemRate: " + itemRate + "/" + "Rate: " + rate);
                Debug.Log("ItemName: " + item.itemSo.itemName);
            }
        }
        return droppedItems;
    }

    public virtual void AddItemSo(Transform item)
    {
        this.itemSoCtrl.Add(item);
    }
    public virtual void RemoveItemSo(Transform item)
    {
        this.itemSoCtrl.Remove(item);
    }
}
