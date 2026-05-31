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

    //�ڍ׊֘A
    public bool DetailOpen;
    private string ItemName;
    private Sprite ItemImage;

    //�p�[�g�i�[�֘A
    public GameObject Partner;
    public bool isPartner = false;


    public Item MyItem { get => item; protected set => item = value; }

    //�N���b�N����֘A
    Coroutine PressCorutine;
    bool isPressDown = false;
    bool isDoubleClick = false;
    float pressTime = 3f;


    protected virtual void Start()
    {
        DelSelect = false;
        slotGrid = transform.parent.gameObject;

        //�������@�[�[�n���h�̐ݒ�
        canvasTransform = FindAnyObjectByType<Canvas>().transform;
        hand = FindAnyObjectByType<Hand>();
        if (MyItem == null) itemImage.color = new Color(0, 0, 0, 0);
    }


    //�A�C�e���ڍ׊m�F
    public void DetailON()
    {
        Debug.Log(item.MyItemName);
        slotGrid.GetComponent<SlotGrid>().ItemDetailON(item);
    }

    public void DetailOFF()
    {
        slotGrid.GetComponent<SlotGrid>().ItemDetailOFF();
    }

    //�A�C�e���폜�m�F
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
        //���̃A�C�e�����m�F���ăZ�b�g���O���B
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
                Debug.Log("�_�u���N���b�N");
                isDoubleClick = false;

                PartnerSet();

            }
            isDoubleClick = true;
            Debug.Log("�Z���^�b�v");

        }
        Debug.Log("�N���b�N���O�ꂽ��");

    }
    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log("�N���b�N���ꂽ��");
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
        //�v���X�J�n
        isPressDown = true;
        //�ҋ@����
        yield return new WaitForSeconds(pressTime);


        //�����ꂽ�܂܂Ȃ璷����
        if (isPressDown)
        {
            isDoubleClick = false;
            Debug.Log("������");
            DetailON();
        }

        //�v���X�����I��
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


        //�A�C�e���������Ă邩�m�F
        if (MyItem == null) return;
        Debug.Log("�h���b�O�J�n");
        DetailOFF();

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
        Debug.Log("�h���b�O��");

        //       DetailOpen = false;

        //�}���`�^�b�v�ɑΉ������eventData���g��
        //�������|�C���^�[��Ǐ]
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

        if (slotGrid.GetComponent<SlotGrid>().ModeType)
        {
            return;
        }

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