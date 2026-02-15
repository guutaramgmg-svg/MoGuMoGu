using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Slot : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IBeginDragHandler, IDragHandler, IDropHandler, IEndDragHandler
//IPointerClickHandler
{

    public GameObject slotGrid;
    public GameObject Del;

    public bool DelSelect;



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

    //詳細関連
    public bool DetailOpen;
    private string ItemName;
    private Sprite ItemImage;

    //パートナー関連
    public GameObject Partner;
    public bool isPartner = false;


    public Item MyItem { get => item; protected set => item = value; }

    //クリック操作関連
    Coroutine PressCorutine;
    bool isPressDown = false;
    bool isDoubleClick = false;
    float pressTime = 3f;


    protected virtual void Start()
    {
        DelSelect = false;
        slotGrid = transform.parent.gameObject;

        //初期化　ーーハンドの設定
        canvasTransform = FindObjectOfType<Canvas>().transform;
        hand = FindObjectOfType<Hand>();
        if (MyItem == null) itemImage.color = new Color(0, 0, 0, 0);
    }


    //アイテム詳細確認
    public void DetailON()
    {
        Debug.Log(item.MyItemName);
        slotGrid.GetComponent<SlotGrid>().ItemDetailON(item);
    }

    public void DetailOFF()
    {
        slotGrid.GetComponent<SlotGrid>().ItemDetailOFF();
    }

    //アイテム削除確認
    public void DelSelectON()
    {
        Del.SetActive(false);
        DelSelect = false;
    }

    public void DelSelectOFF()
    {
        Del.SetActive(true);
        DelSelect = true;
    }

    public void PartnerSet()
    {
        isPartner = true;
        //他のアイテムを確認してセットを外す。
        Partner.SetActive(true);
    }

    public void PartnerReset()
    {
        isPartner = false;

        Partner.SetActive(false);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (isPressDown)
        {
            isPressDown = false;

            if (isDoubleClick)
            {
                Debug.Log("ダブルクリック");
                isDoubleClick = false;

                PartnerSet();

            }
            isDoubleClick = true;
            Debug.Log("短いタップ");

        }
        Debug.Log("クリックが外れたよ");

    }
    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log("クリックされたよ");
        if (slotGrid.GetComponent<SlotGrid>().ModeType)
        {
            if (item.MyItemNo == 0)
            {
                return;
            }
            if (DelSelect)
            {
                DelSelectON();

            }
            else
            {
                DelSelectOFF();
            }
        }
        else
        {

            if (PressCorutine != null)
            {
                StopCoroutine(PressCorutine);
            }

            PressCorutine = StartCoroutine(TimeForPointerDown());

        }

    }


    IEnumerator TimeForPointerDown()
    {
        //プレス開始
        isPressDown = true;
        //待機時間
        yield return new WaitForSeconds(pressTime);


        //押されたままなら長押し
        if (isPressDown)
        {
            isDoubleClick = false;
            Debug.Log("長押し");
            DetailON();
        }

        //プレス処理終了
        isPressDown = false;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        isPressDown = false;

        if (slotGrid.GetComponent<SlotGrid>().ModeType)
        {
            return;
        }


        if (item.MyItemNo == 0)
        {
            nullItem = true;
            return;
        }
        nullItem = false;


        //アイテムが入ってるか確認
        if (MyItem == null) return;
        Debug.Log("ドラッグ開始");
        DetailOFF();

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
        isPressDown = false;
        //        DetailOFF();

        if (slotGrid.GetComponent<SlotGrid>().ModeType)
        {
            return;
        }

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
        //isPressDown = false;
        //        DetailOFF();

        if (slotGrid.GetComponent<SlotGrid>().ModeType)
        {
            return;
        }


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

        if (slotGrid.GetComponent<SlotGrid>().ModeType)
        {
            return;
        }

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
        }
        else
        {
            itemImage.color = new Color(0, 0, 0, 0);
        }
    }

    //public void onpointerclick(pointereventdata eventdata)
    //{
    //    //if (item == null) return;

    //    //gameobject itemobj = item.getitemobj();
    //    //itemobj.transform.setparent(gameobject.find("canvas").transform, false);

    //    //item = null;
    //    //setitem(null);

    //}


}