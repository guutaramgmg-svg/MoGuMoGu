using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class SaveManager : MonoBehaviour
{

    public static SaveManager instance;

    private void Awake()
    {
        instance = this;
        Load();
    }

    public enum QUEST
    {
        Q1_1,
        Q1_2,
        Q1_3,
        Q2_1,
        Q2_2,
        Q2_3,
        Q3_1,
        Q3_2,
        Q3_3,
        Max,
    };

    public QUEST quest;

    public enum OPTION
    {
        Name,
        Max
    }

    public OPTION option;


    public enum POINT
    {
        Gold,
        Max
    }

    public POINT point;


    const string SAVE_KEY = "SaveData";
    SaveData saveData;

    private void Start()
    {
        Load(); // 確認ログが出る
    }

    // saveDataをJson(文字列)化
    // PlayerPrefsで文字列を保存
    void Save()
    {
        string json = JsonUtility.ToJson(saveData);
        PlayerPrefs.SetString(SAVE_KEY, json);
    }

    // PlayerPrefsでjson文字列を取得
    // json文字列をクラスに変換
    void Load()
    {
        saveData = new SaveData();
        if (PlayerPrefs.HasKey(SAVE_KEY) == true)
        {
            string json = PlayerPrefs.GetString(SAVE_KEY);
            saveData = JsonUtility.FromJson<SaveData>(json);
        }
    }

    public void SetScores(int quest, int stage, int score)
    {
        int index = 0;

        switch (quest)
        {
            case 1:
                if (stage == 1) index = 0;
                if (stage == 2) index = 1;
                if (stage == 3) index = 2;
                break;

            case 2:
                if (stage == 1) index = 3;
                if (stage == 2) index = 4;
                if (stage == 3) index = 5;
                break;

            case 3:
                if (stage == 1) index = 6;
                if (stage == 2) index = 7;
                if (stage == 3) index = 8;
                break;
        }

        saveData.scores[index] = score;
        Save();
    }
    public int GetScores(int quest, int stage)
    {
        int sum = 0;

        switch (quest)
        {
            case 1:
                sum = saveData.scores[0] + saveData.scores[1] + saveData.scores[2];
                break;
            case 2:
                sum = saveData.scores[3] + saveData.scores[4] + saveData.scores[5];
                break;
            case 3:
                sum = saveData.scores[6] + saveData.scores[7] + saveData.scores[8];
                break;

        }
        Debug.Log("sum::" + sum);
        return sum;
    }

    public int GetScore(QUEST quest)
    {
        int index = (int)quest;
        return saveData.scores[index];
    }

    //ゴールドの設定
    public void SetGold(int point)
    {
        saveData.gold += point;
        Save();
        Debug.Log(saveData.gold);
    }

    public int GetGold()
    {
        Debug.Log(saveData.gold);
        return saveData.gold;
    }


    //アイテムボックスの設定
    public void SetItems(List<Item> items)
    {
        List<int> set_item_list = new List<int>();

        foreach (Item item in items)
        {
            Debug.Log("test" + item.MyItemNo);
            set_item_list.Add(item.MyItemNo);
        }
        saveData.item_list = set_item_list;

        //        saveData.items = items;      

        Save();
    }

    public List<Item> GetItems()
    {
        List<Item> get_item_list = new List<Item>();

        if (null != saveData.item_list)
        {
            foreach (int ItemID in saveData.item_list)
            {
                get_item_list.Add(Resources.Load<Item>("Items/Items" + ItemID));
            }
        }

        //return saveData.items;
        return get_item_list;
    }

    //スロットボックスの設定
/*
    public void SetSlots(List<Slot> slots)
    {
        saveData.slots = slots;
        Save();
    }

    public List<Slot> GetSlots()
    {
        return saveData.slots;

    }
*/

    public void SetPslotOne(Item item)
    {
        //saveData.pslotOne = item;

        saveData.pslot = item.MyItemNo;

        Save();
    }

    public Item GetPslotOne()
    {
        return Resources.Load<Item>("Items/Items" + saveData.pslot);
//        return saveData.pslotOne;
    }

    public void SetOptionName(string name)
    {
        Debug.Log("Name SET");
        Debug.Log(name);
        saveData.option[0] = name;
        Save();
    }

    public string GetOptionName()
    {
        Debug.Log("GETtttttttttttt");
        string name;
        name = saveData.option[0];
        return name;
    }
}

[Serializable]
public class SaveData
{
    public int[] scores = new int[(int)SaveManager.QUEST.Max];
    public string[] option = new string[(int)SaveManager.OPTION.Max];
    public int gold;
    //public List<Item> items;
    public List<int> item_list;
    public List<Slot> slots;
    public Item pslotOne;
    public int pslot;





    //    public int[] scores_2 = new int[(int)SaveManager.Quest.Max];
    //    public int[] scores_3 = new int[(int)SaveManager.Quest.Max];
}