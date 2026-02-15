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
            SlotGrid[] instances = null;
            if (instance == null)
            {
                instances = FindObjectsOfType<SlotGrid>();
                if (instances.Length == 0)
                {
                    Debug.LogError("SlotGridのインスタンスが存在しません");
                    return null;
                }
                else if (instances.Length > 1)
                {
                    Debug.LogError("SlotGridのインスタンスが複数存在します");
                    return null;
                }
                else
                {
                    instance = instances[0];
                }
            }
            return instance;
        }

    }

    #endregion Singleton

    [SerializeField]
    private GameObject slotPrefab;

    //スロットの数
    private int slotNumber = 50;

    [SerializeField]
    private List<Item> allItems;

    [SerializeField]
    private Item nullItem;

    [SerializeField]
    private List<Slot> allSlots;

    //savemanager関連
    SaveManager saveManager;

    //削除モード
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

        //開始と同時にスロットを作成
        for (int i = 0; i < slotNumber; i++)
        {
            //空スロットの作成
            GameObject slotObj = Instantiate(slotPrefab, this.transform);
            Slot slot = slotObj.GetComponent<Slot>();
            slot.slotID = i;

            allSlots.Add(slot);

        }

        foreach (var item in allItems)
        {
            AddItem(item);

        }

        //アイテムがスロットより少ない場合
        if (allSlots.Count > allItems.Count)
        {
            int addItem = allSlots.Count - allItems.Count;

            Debug.Log("スロットのが多い:" + addItem);

            for (int i = 0; i < addItem; i++)
            {

                Debug.Log("追加する");

                PreAddItem(nullItem);
                AddItem(nullItem);

            }
        }




        //削除モード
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

    //アイテム配列がスロット配列より少ない場合、アイテム配列にnullを追加する。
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



    //サンプル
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
            Debug.Log("これ以上アイテムを取得できません");
        }
        saveManager.SetItems(allItems);

    }



    //選択削除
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
        Debug.Log("詳細表示");
        ItemDetails.SetActive(true);

        //        DetailsName.GetComponent<Text>.text = name.ToString(); 
        DetailsName.text = item.MyItemName;
        DetailsImage.sprite = item.MyItemImage;



    }
    public void ItemDetailOFF()
    {
        Debug.Log("詳細非表示");
        ItemDetails.SetActive(false);
    }


    //スロットをチェンジする
    public void ChangeSlot(int Start, int End)
    {
        Item tmpItem = allItems[Start];
        
        //スタートにエンドを入れる
        allItems[Start] = allItems[End];
        allSlots[Start].SetItem(allItems[Start]);

        //一時ファイル（スタート）にエンドに入れるを入れる
        allItems[End] = tmpItem;
        allSlots[End].SetItem(allItems[End]);

        Debug.Log("testtest");

        //データを更新
        saveManager.SetItems(allItems);
    }
    //途中
    //プレイヤーとチェンジする
    public void ChangePSlot(int Slot)
    {
        Item tmpItem = allItems[Slot];

        Debug.Log(PSlot.GetComponent<PSlot>().MyItem.MyItemName);

        //プレイヤーのアイテムをスロットに入れる
        allItems[Slot] = PSlot.GetComponent<PSlot>().MyItem;
        allSlots[Slot].SetItem(allItems[Slot]);
        
        //プレイヤーをアイテムを更新する
        PSlot.GetComponent<PSlot>().SetItem(tmpItem);
        saveManager.SetPslotOne(tmpItem);

        //データを更新

        saveManager.SetItems(allItems);

    }





}
