using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hand : MonoBehaviour
{

    private Item grabbingItem;
    private int SlotIDStart;
    private int SlotIDEnd;

    /// <summary>
    /// grabbingItemをoldItemへ設定、grabbingItemをnullにする
    /// </summary>
    /// <returns>oldItemの値を返す</returns>
    public Item GetGrabbingItem()
    {
        Item oldItem = grabbingItem;
            grabbingItem = null;
        return oldItem;
    }

    public void SetGrabbingItemStart(Item item, int slotID)
    {
        grabbingItem = item;
        SlotIDStart = slotID;
    }

    public void SetGrabbingItemEnd(Item item, int slotID)
    {
        grabbingItem = item;
        SlotIDEnd = slotID;
        Debug.Log("Start:" + SlotIDStart + "End:"+ SlotIDEnd);

        //        slotGrid.test();

        //ボックス内でのみチェンジする

        if (SlotIDStart == 901)
        {
            Debug.Log("最初にプレイヤーを掴んでる");
            SlotGrid.Instance.ChangePSlot(SlotIDEnd);
            return;
        }
        if (SlotIDEnd == 901)
        {
            Debug.Log("最後にプレイヤーを掴んでる");
            SlotGrid.Instance.ChangePSlot(SlotIDStart);
            return;
        }        
        SlotGrid.Instance.ChangeSlot(SlotIDStart, SlotIDEnd);  
    }


    public bool IsHavingItem()
    {
        return grabbingItem != null;
    }

}
