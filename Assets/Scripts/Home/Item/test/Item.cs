using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Items",menuName = "Items/item")]

public class Item : ScriptableObject
{
    [SerializeField]
    private int itemNo;

    [SerializeField]
    private string itemName;

    [SerializeField]
    private Sprite itemImage;

    //[SerializeField]
    //private ItemObject itemObj;
    public int MyItemNo { get => itemNo; }
    public string MyItemName { get => itemName; }
    public Sprite MyItemImage { get => itemImage; }


    //public GameObject GetItemObj()
    //{
    //    GameObject go = Instantiate(itemObj.gameObject);
    //    go.GetComponent<ItemObject>().OnMakeObject(this);
    //    return go;
    //}

}
