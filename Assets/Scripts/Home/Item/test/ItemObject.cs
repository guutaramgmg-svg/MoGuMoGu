using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;


public class ItemObject : MonoBehaviour, IPointerClickHandler
{
    private Item Item { get; set; }
    
    /// <summary>
    /// itemをItemObjectへ設定
    /// </summary>
    /// <param name="item">オブジェクト化したいアイテム</param>
    public void OnMakeObject(Item item)
    {
        Item = item;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        TakeItem();
    }
    /// <summary>
    ///  AddItem(Item)がnullの場合、自身を破棄しtrueを返す。それ以外はfalseを返す
    /// </summary>
    public bool TakeItem()
    {
        if (SlotGrid.Instance.AddItem(Item))
        {
            Destroy(this.gameObject);
            return true;
        }
        return false;
    }
}
