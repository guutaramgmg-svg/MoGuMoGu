using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SlotGrid : MonoBehaviour
{

    #region Singleton 

    private static SlotGrid instance;

    public static SlotGrid Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<SlotGrid>();

                if (instance == null)
                {
                    Debug.LogError("SlotGrid instance not found.");
                }
            }

        return instance;
       }
    }
    #endregion Singleton

    [SerializeField]
    private GameObject slotPrefab;

    //�X���b�g�̐�
    private int slotNumber = 50;

    [SerializeField]
    private List<Item> allItems;

    [SerializeField]
    private Item nullItem;

    [SerializeField]
    private List<Slot> allSlots;

    //savemanager�֘A
    SaveManager saveManager;

    //�폜���[�h
    [SerializeField]
    private GameObject DelModePanel;

    [SerializeField]
    private GameObject NomalModeButton;

    [SerializeField]
    private GameObject DelModeButton;

    [SerializeField]
    private GameObject DelDoneButton;

    [SerializeField]
    private GameObject PSlot;


    public bool ModeType;

    [SerializeField]
    private Transform _parentTransform;

    [SerializeField]
    public GameObject ItemDetails;
    [SerializeField]

    public Text DetailsName;
    [SerializeField]
    public Image DetailsImage;




    // Start is called before the first frame update
    void Start()
    {

        saveManager = SaveManager.instance;
        allSlots = new List<Slot>();




        GetItems();
        GetPslotOne();

        //�J�n�Ɠ����ɃX���b�g���쐬
        for (int i = 0; i < slotNumber; i++)
        {
            //��X���b�g�̍쐬
            GameObject slotObj = Instantiate(slotPrefab, this.transform);
            Slot slot = slotObj.GetComponent<Slot>();
            slot.slotID = i;

            allSlots.Add(slot);

        }

        foreach (var item in allItems)
        {
            AddItem(item);

        }

        //�A�C�e�����X���b�g��菭�Ȃ��ꍇ
        if (allSlots.Count > allItems.Count)
        {
            int addItem = allSlots.Count - allItems.Count;

            Debug.Log("�X���b�g�̂�����:" + addItem);

            for (int i = 0; i < addItem; i++)
            {

                Debug.Log("�ǉ�����");

                PreAddItem(nullItem);
                AddItem(nullItem);

            }
        }




        //�폜���[�h
        NormalMode();

    }
    public void GetPslotOne()
    {
        if(saveManager.GetPslotOne() != null)
        {
            PSlot.GetComponent<PSlot>().SetItem(saveManager.GetPslotOne());
        }
        return;
    }


    public void GetItems()
    {
        if (saveManager.GetItems() != null)
        {
            allItems = saveManager.GetItems();
        }
        return;

    }

    public void SetItems(List<Item> items)
    {
        saveManager.SetItems(items);
        return;

    }

    //�A�C�e���z�񂪃X���b�g�z���菭�Ȃ��ꍇ�A�A�C�e���z���null��ǉ�����B
    public void PreAddItem(Item item)
    {

        allItems.Add(item);
    }


    public bool AddItem(Item item)
    {
        foreach (var slot in allSlots)
        {
            if (slot.MyItem == null)
            {
                slot.SetItem(item);
                return true;
            }
        }
        return false;
    }



    //�T���v��
    public void OntestButton()
    {
        int cardID = 1;

        int num = allItems.IndexOf(nullItem);
        Debug.Log(num);

        if (num >= 0)
        {
            Item itemEntity = Resources.Load<Item>("Items/Items" + cardID);
            allItems[num] = itemEntity;
            allSlots[num].SetItem(itemEntity);
        }
        saveManager.SetItems(allItems);

    }

    public void GetGatyaItem(int ItemsID)
    {
        int num = allItems.IndexOf(nullItem);

        if(num >= 0)
        {
            Item itemEntity = Resources.Load<Item>("Items/Items" + ItemsID);
            allItems[num] = itemEntity;
            allSlots[num].SetItem(itemEntity);

        }
        else
        {
            Debug.Log("����ȏ�A�C�e�����擾�ł��܂���");
        }
        saveManager.SetItems(allItems);

    }



    //�I���폜
    public void DelDone()
    {

        for (int i = 0; i < slotNumber ; i++)
        {
            GameObject child = transform.GetChild(i).gameObject;
            Debug.Log(child.GetComponent<Slot>().DelSelect);

            if (child.GetComponent<Slot>().DelSelect)
            {
                Item itemEntity = Resources.Load<Item>("Items/Items" + 0);
                allItems[i] = itemEntity;
                allSlots[i].SetItem(itemEntity);

                child.GetComponent<Slot>().DelSelectON();

            }

        }
        saveManager.SetItems(allItems);

    }


    public void DelMode()
    {
        DelModePanel.SetActive(true);
        NomalModeButton.SetActive(true);
        DelModeButton.SetActive(false);
        DelDoneButton.SetActive(true);
        ModeType = true;
    }


    public void NormalMode()
    {
        DelModePanel.SetActive(false);
        NomalModeButton.SetActive(false);
        DelModeButton.SetActive(true);
        DelDoneButton.SetActive(false);

        ModeType = false;

        //for (int i = 0; i < slotNumber; i++)
        //{
        //    GameObject child = transform.GetChild(i).gameObject;
        //    child.GetComponent<Slot>().DelSelectON();
        //}

    }


    public void ItemDetailON(Item item)
    {

        //        ItemName = item.MyItemName;
        //        ItemImage = item.MyItemImage;
        if (item == nullItem) return;

        //        nullItem
        ItemDetails.SetActive(true);

        //        DetailsName.GetComponent<Text>.text = name.ToString(); 
        DetailsName.text = item.MyItemName;
        DetailsImage.sprite = item.MyItemImage;



    }
    public void ItemDetailOFF()
    {
        ItemDetails.SetActive(false);
    }


    //�X���b�g���`�F���W����
    public void ChangeSlot(int Start, int End)
    {
        Item tmpItem = allItems[Start];
        
        //�X�^�[�g�ɃG���h������
        allItems[Start] = allItems[End];
        allSlots[Start].SetItem(allItems[Start]);

        //�ꎞ�t�@�C���i�X�^�[�g�j�ɃG���h�ɓ���������
        allItems[End] = tmpItem;
        allSlots[End].SetItem(allItems[End]);

        Debug.Log("testtest");

        //�f�[�^���X�V
        saveManager.SetItems(allItems);
    }
    //�r��
    //�v���C���[�ƃ`�F���W����
    public void ChangePSlot(int Slot)
    {
        Item tmpItem = allItems[Slot];

        Debug.Log(PSlot.GetComponent<PSlot>().MyItem.MyItemName);

        //�v���C���[�̃A�C�e�����X���b�g�ɓ����
        allItems[Slot] = PSlot.GetComponent<PSlot>().MyItem;
        allSlots[Slot].SetItem(allItems[Slot]);
        
        //�v���C���[���A�C�e�����X�V����
        PSlot.GetComponent<PSlot>().SetItem(tmpItem);
        saveManager.SetPslotOne(tmpItem);

        //�f�[�^���X�V

        saveManager.SetItems(allItems);

    }





}
