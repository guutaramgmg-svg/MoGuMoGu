using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;


public class PSlot : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IDragHandler, IDropHandler, IEndDragHandler
//,IPointerUpHandler
{

    public GameObject slotGrid;
    public GameObject Del;

    public bool DelSelect;


    [SerializeField]
    private Item item;

    [SerializeField]
    protected Image itemImage;

    //複製オブジェクト
    private GameObject draggingObj;

    //複製元オブジェクト
    [SerializeField]
    private GameObject itemImageObj;

    private Transform canvasTransform;
    private Hand hand;
    public int slotID;


    //nullアイテムの場合、移動できなくさせた
    public bool nullItem;

    //詳細を開くかどうか
    public bool DetailOpen;
    private string ItemName;
    private Sprite ItemImage;

    public Item MyItem { get => item; protected set => item = value; }


    Coroutine PressCorutine;
    bool isPressDown = false;

    //---------------------
    public Text Pname;


    // Start is called before the first frame update
    void Start()
    {        
        DelSelect = false;

        //初期化 -- ハンドの設定
        canvasTransform = FindObjectOfType<Canvas>().transform;
        hand = FindObjectOfType<Hand>();

        //if (MyItem == null) itemImage.color = new Color(0, 0, 0, 0);

        SetItem(item);

    }
    public void OnPointerDown(PointerEventData eventData)
    {

        Debug.Log("クリックされたよ");
        Debug.Log(item.MyItemNo);
        Debug.Log(item.MyItemName);


    }

    /*
        public void OnBeginDrag(PointerEventData eventData)
        {
            Debug.Log("ドラッグ開始");

        }

        public void OnDrag(PointerEventData eventData)
        {
            Debug.Log("ドラッグ");
        }

        public void OnDrop(PointerEventData eventData)
        {
            Debug.Log("ドロップ");


        }
        public void OnEndDrag(PointerEventData eventData)
        {
            Debug.Log("ドラッグ終了");

        }

        */

    public void OnBeginDrag(PointerEventData eventData)
    {
        isPressDown = false;

//        if (slotGrid.GetComponent<SlotGrid>().ModeType)
//        {
//            return;
//        }


        if (item.MyItemNo == 0)
        {
            Debug.Log("nullが入ってる");
            nullItem = true;
            return;
        }
        nullItem = false;


        //アイテムが入ってるか確認
        if (MyItem == null) return;
        Debug.Log("ドラッグ開始");

        //       DetailOpen = false;

        //アイテムのイメージを複製
        draggingObj = Instantiate(itemImageObj, canvasTransform);

        //複製を最前面に配置
        draggingObj.transform.SetAsLastSibling();

        //複製元の色を暗くする
        itemImage.color = Color.gray;

        //仲介人にアイテムを渡す
        hand.SetGrabbingItemStart(MyItem, slotID);

    }

    public void OnDrag(PointerEventData eventData)
    {
        if (item.MyItemNo == 0)
        {
            nullItem = true;

            return;
        }
        nullItem = false;


        if (MyItem == null) return;
        Debug.Log("ドラッグ中");

        //       DetailOpen = false;

        //マルチタップに対応する為eventDataを使う
        //複製をポインターを追従
        draggingObj.transform.position
            = eventData.position + new Vector2(20, 20);

    }

    public void OnDrop(PointerEventData eventData)
    {
        //if (slotGrid.GetComponent<SlotGrid>().ModeType)
        //{
        //    return;
        //}


        if (!hand.IsHavingItem()) return;

        //仲介人からアイテムを受け取る
        Item gotItem = hand.GetGrabbingItem();

        //もともと持っていたアイテムを仲介人に渡す
        hand.SetGrabbingItemEnd(MyItem, slotID);
        SetItem(gotItem);

    }
    public void OnEndDrag(PointerEventData eventData)
    {
        if (isPressDown)
        {
            return;
        }

        //        isPressDown = false;
        //        DetailOFF();

        //if (slotGrid.GetComponent<SlotGrid>().ModeType)
        //{
        //    return;
        //}

        if (nullItem)
        {
            return;
        }

        Destroy(draggingObj);

        //仲介人からアイテムを受け取る

        Item gotItem = hand.GetGrabbingItem();
        SetItem(gotItem);


    }


    public virtual void SetItem(Item item)
    {
        MyItem = item;
        if (item != null)
        {
            itemImage.color = new Color(1, 1, 1, 1);
            itemImage.sprite = item.MyItemImage;
            Pname.text = item.MyItemName;
        }
        else
        {
            itemImage.color = new Color(0, 0, 0, 0);
        }
    }


}
