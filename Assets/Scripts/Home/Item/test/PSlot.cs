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

    //�����I�u�W�F�N�g
    private GameObject draggingObj;

    //�������I�u�W�F�N�g
    [SerializeField]
    private GameObject itemImageObj;

    private Transform canvasTransform;
    private Hand hand;
    public int slotID;


    //null�A�C�e���̏ꍇ�A�ړ��ł��Ȃ�������
    public bool nullItem;

    //�ڍׂ��J�����ǂ���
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

        //������ -- �n���h�̐ݒ�
        canvasTransform = FindAnyObjectByType<Canvas>().transform;
        hand = FindAnyObjectByType<Hand>();

        //if (MyItem == null) itemImage.color = new Color(0, 0, 0, 0);

        SetItem(item);

    }
    public void OnPointerDown(PointerEventData eventData)
    {

        Debug.Log("�N���b�N���ꂽ��");
        Debug.Log(item.MyItemNo);
        Debug.Log(item.MyItemName);


    }

    /*
        public void OnBeginDrag(PointerEventData eventData)
        {
            Debug.Log("�h���b�O�J�n");

        }

        public void OnDrag(PointerEventData eventData)
        {
            Debug.Log("�h���b�O");
        }

        public void OnDrop(PointerEventData eventData)
        {
            Debug.Log("�h���b�v");


        }
        public void OnEndDrag(PointerEventData eventData)
        {
            Debug.Log("�h���b�O�I��");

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
            Debug.Log("null�������Ă�");
            nullItem = true;
            return;
        }
        nullItem = false;


        //�A�C�e���������Ă邩�m�F
        if (MyItem == null) return;
        Debug.Log("�h���b�O�J�n");

        //       DetailOpen = false;

        //�A�C�e���̃C���[�W�𕡐�
        draggingObj = Instantiate(itemImageObj, canvasTransform);

        //�������őO�ʂɔz�u
        draggingObj.transform.SetAsLastSibling();

        //�������̐F���Â�����
        itemImage.color = Color.gray;

        //����l�ɃA�C�e����n��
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
        Debug.Log("�h���b�O��");

        //       DetailOpen = false;

        //�}���`�^�b�v�ɑΉ������eventData���g��
        //�������|�C���^�[��Ǐ]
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

        //����l����A�C�e�����󂯎��
        Item gotItem = hand.GetGrabbingItem();

        //���Ƃ��Ǝ����Ă����A�C�e���𒇉�l�ɓn��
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

        //����l����A�C�e�����󂯎��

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
