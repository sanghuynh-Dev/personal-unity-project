using System.Collections.Generic;
using UnityEngine;

public class ItemSpawner : Spawner
{
    protected static ItemSpawner instance;
    public static ItemSpawner Instance => instance;

    [SerializeField] protected List<Transform> itemSoCtrl;
    public List<Transform> ItemSoCtrl => itemSoCtrl;

    public int gameDropRate = 1;
    protected override void Awake()
    {
        base.Awake();
        if (ItemSpawner.instance != null) Debug.Log("only one singleton");
        ItemSpawner.instance = this;
    }

    public virtual List<ItemDropRate> Drop(List<ItemDropRate> DropList,Vector3 pos,Quaternion rot )
    {
        List<ItemDropRate> dropItems = new List<ItemDropRate>();

        if (DropList.Count < 1) return dropItems;

        dropItems = this.DropItems(DropList);
        foreach(ItemDropRate item in dropItems)
        {
            ItemCode itemCode = item.itemSo.itemCode;
            Debug.Log("name: " + itemCode.ToString());
            Transform itemDrop = Spawn(itemCode.ToString(), pos, rot);
            if (itemDrop == null) continue;
            itemDrop.gameObject.SetActive(true);
        }
        return dropItems;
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
